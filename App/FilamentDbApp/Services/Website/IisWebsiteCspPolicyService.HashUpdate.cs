using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace FilamentDbApp.Services.Website;

public static partial class IisWebsiteCspPolicyService
{
    public static string? GetEffectivePolicy(string webConfigXml, string remotePagePath = "/index.html")
    {
        webConfigXml = webConfigXml.TrimStart('\uFEFF');
        RequireAllows(webConfigXml, string.Empty, remotePagePath);
        using var reader = XmlReader.Create(new System.IO.StringReader(webConfigXml), new XmlReaderSettings
        { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        return EffectivePolicy(XDocument.Load(reader), remotePagePath).Policy;
    }

    public sealed record HashUpdateResult(byte[] OriginalBytes, byte[] UpdatedBytes,
        int AddedScriptHashes, int AddedStyleHashes, string? Policy)
    {
        public bool Changed => !OriginalBytes.AsSpan().SequenceEqual(UpdatedBytes);
    }

    /// <summary>
    /// Append exact inline-body hashes and, for the approved Production tag only, fixed Analytics sources.
    /// Does not write files, activate policy, or infer the policy of a different route.
    /// Retains old permissions/hashes for predecessor compatibility and rollback.
    /// </summary>
    public static HashUpdateResult PrepareHashUpdate(byte[] originalUtf8, string generatedHtml,
        string remotePagePath = "/index.html")
    {
        try
        {
            var encoding = new UTF8Encoding(false, true);
            var hasBom = originalUtf8.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf });
            var text = encoding.GetString(originalUtf8.AsSpan(hasBom ? 3 : 0));
            using var reader = XmlReader.Create(new System.IO.StringReader(text), new XmlReaderSettings
            { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
            if (document.Declaration?.Encoding is { } declared &&
                !declared.Equals("utf-8", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            var (policy, owner) = EffectivePolicy(document, remotePagePath);
            if (policy is null)
            {
                RequireAllows(text, generatedHtml, remotePagePath);
                return new(originalUtf8.ToArray(), originalUtf8.ToArray(), 0, 0, null);
            }
            var directives = ParseDirectives(policy);
            if (directives.TryGetValue("sandbox", out var sandbox) && !sandbox.Contains("allow-scripts", StringComparer.OrdinalIgnoreCase) ||
                directives.ContainsKey("require-trusted-types-for")) throw new InvalidOperationException();
            var updated = policy;
            var scripts = AddHashes(ref updated, directives, generatedHtml, "script", "script-src-elem", "script-src");
            var styles = AddHashes(ref updated, directives, generatedHtml, "style", "style-src-elem", "style-src");
            if (WebsiteAnalytics.RequiresGoogleSources(generatedHtml, remotePagePath))
            {
                // Adding the inline hash can create script-src-elem when only default-src existed.
                var effective = ParseDirectives(updated);
                foreach (var (name, sources, missing) in MissingAnalyticsSources(effective))
                    AppendSources(ref updated, effective, name, sources, missing);
            }
            if (updated == policy)
            {
                RequireAllows(text, generatedHtml, remotePagePath);
                return new(originalUtf8.ToArray(), originalUtf8.ToArray(), 0, 0, policy);
            }
            var attribute = owner?.Attribute("value") ?? throw new InvalidOperationException();
            var line = (IXmlLineInfo)attribute;
            if (!line.HasLineInfo()) throw new InvalidOperationException();
            var offset = 0;
            for (var number = 1; number < line.LineNumber; number++)
            {
                offset = text.IndexOf('\n', offset);
                if (offset < 0) throw new InvalidOperationException();
                offset++;
            }
            offset += line.LinePosition - 1;
            var source = Regex.Match(text[offset..], "\\Avalue\\s*=\\s*(?:\"(?<body>[^\"]*)\"|'(?<body>[^']*)')");
            if (!source.Success) throw new InvalidOperationException();
            var body = source.Groups["body"];
            var patched = text.Remove(offset + body.Index, body.Length)
                .Insert(offset + body.Index, SecurityElement.Escape(updated));
            using var afterReader = XmlReader.Create(new System.IO.StringReader(patched), new XmlReaderSettings
            { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var after = XDocument.Load(afterReader, LoadOptions.PreserveWhitespace);
            var (actualPolicy, actualOwner) = EffectivePolicy(after, remotePagePath);
            if (actualPolicy != updated || actualOwner is null) throw new InvalidOperationException();
            actualOwner.SetAttributeValue("value", policy);
            if (!XNode.DeepEquals(document, after)) throw new InvalidOperationException();
            RequireAllows(patched, generatedHtml, remotePagePath);
            var bytes = encoding.GetBytes((hasBom ? "\uFEFF" : "") + patched);
            return new(originalUtf8.ToArray(), bytes, scripts, styles, updated);
        }
        catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException)
        {
            throw new InvalidOperationException("Website publication blocked before activation. The IIS policy could not be updated with the required hashes and approved sources. Existing policy and website are preserved.", ex);
        }
    }

    private static int AddHashes(ref string policy, IReadOnlyDictionary<string, string[]> directives,
        string html, string tag, string elementDirective, string fallbackDirective)
    {
        var name = elementDirective;
        if (!directives.TryGetValue(name, out var sources))
        {
            name = fallbackDirective;
            if (!directives.TryGetValue(name, out sources))
            {
                if (!directives.TryGetValue("default-src", out sources)) return 0;
                // Do not add hashes to default-src: they must grant only the requested element kind.
                name = elementDirective;
            }
        }
        var missing = InlineBodies(html, tag).Select(body => Encoding.UTF8.GetBytes(body.Replace("\r\n", "\n").Replace('\r', '\n')))
            .Where(bytes => !new[] { "'sha256-" + Convert.ToBase64String(SHA256.HashData(bytes)) + "'",
                "'sha384-" + Convert.ToBase64String(SHA384.HashData(bytes)) + "'",
                "'sha512-" + Convert.ToBase64String(SHA512.HashData(bytes)) + "'" }.Any(sources.Contains))
            .Select(bytes => "'sha256-" + Convert.ToBase64String(SHA256.HashData(bytes)) + "'")
            .Distinct(StringComparer.Ordinal).ToArray();
        if (missing.Length == 0) return 0;
        AppendSources(ref policy, directives, name, sources, missing);
        return missing.Length;
    }

    // No host is taken from HTML. Keep ads, arbitrary inline scripts, and eval out of this grant.
    private static IEnumerable<(string Name, string[] Sources, string[] Missing)> MissingAnalyticsSources(
        IReadOnlyDictionary<string, string[]> directives)
    {
        const string tagManager = "https://www.googletagmanager.com";
        const string analytics = "https://*.google-analytics.com";
        var script = directives.ContainsKey("script-src-elem") || !directives.ContainsKey("script-src")
            ? "script-src-elem" : "script-src";
        (string Name, string[] Required)[] requirements =
        [
            (script, [tagManager]),
            ("img-src", [tagManager, analytics]),
            ("connect-src", [tagManager, analytics, "https://www.google.com", "https://*.analytics.google.com"])
        ];
        foreach (var (name, required) in requirements)
        {
            if (!directives.TryGetValue(name, out var sources) && !directives.TryGetValue("default-src", out sources))
                continue;
            if (name == script && sources.Contains("'strict-dynamic'", StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("The static container script requires a compatible script source policy.");
            var missing = required.Except(sources, StringComparer.OrdinalIgnoreCase).ToArray();
            if (missing.Length != 0) yield return (name, sources, missing);
        }
    }

    private static void AppendSources(ref string policy, IReadOnlyDictionary<string, string[]> directives,
        string name, string[] sources, string[] missing)
    {
        if (!directives.ContainsKey(name))
        {
            policy += (policy.TrimEnd().EndsWith(';') ? " " : "; ") + name + " " +
                string.Join(" ", sources.Where(source => !source.Equals("'none'", StringComparison.OrdinalIgnoreCase)).Concat(missing));
            return;
        }
        var matches = Regex.Matches(policy, @"(?:^|;)\s*" + Regex.Escape(name) + @"(?=\s|;|$)[^;]*", RegexOptions.IgnoreCase);
        if (matches.Count != 1) throw new InvalidOperationException();
        var match = matches[0];
        policy = policy.Insert(match.Index + match.Length, " " + string.Join(" ", missing));
    }

    public static bool VerifyHashUpdate()
    {
        const string oldHtml = "<script>const DATA={v:1};</script><style>body{color:red}</style>";
        const string fresh = "<script>const DATA={v:2};</script><style>body{color:blue}</style>";
        const string unrelated = "<location path='documents'><system.webServer><httpProtocol><customHeaders><add name='Content-Security-Policy' value=\"sandbox; default-src 'none'\"/></customHeaders></httpProtocol></system.webServer></location>";
        const string root = "<configuration><!-- preserve --><system.webServer><httpProtocol><customHeaders><add name='X-Content-Type-Options' value='nosniff'/><add name='Content-Security-Policy' value=\"default-src 'none'; script-src 'self'; style-src 'self'; object-src 'none'\"/></customHeaders></httpProtocol></system.webServer>";
        byte[] Bytes(string value) => Encoding.UTF8.GetBytes(value);
        string Text(byte[] value) => Encoding.UTF8.GetString(value).TrimStart('\uFEFF');
        bool Rejects(string config, string route = "/index.html")
        {
            try { PrepareHashUpdate(Bytes(config), fresh, route); return false; }
            catch (InvalidOperationException) { return true; }
        }
        var initial = PrepareHashUpdate(Bytes(root + unrelated + "</configuration>"), oldHtml);
        var next = PrepareHashUpdate(initial.UpdatedBytes, fresh);
        RequireAllows(Text(next.UpdatedBytes), oldHtml);
        RequireAllows(Text(next.UpdatedBytes), fresh);
        var preview = root + "<location path='preview'><system.webServer><httpProtocol><customHeaders><remove name='Content-Security-Policy'/><add name='Content-Security-Policy' value=\"default-src 'none'\"/></customHeaders></httpProtocol></system.webServer></location>" + unrelated + "</configuration>";
        var previewResult = PrepareHashUpdate(Bytes(preview), fresh, "/preview/index-test.html");
        RequireAllows(Text(previewResult.UpdatedBytes), fresh, "/preview/index-test.html");
        var nextText = Text(next.UpdatedBytes);
        var noPolicy = Bytes("<configuration/>");
        var bomInput = Bytes("\uFEFF" + root.Replace(">", ">\r\n", StringComparison.Ordinal) + unrelated + "</configuration>");
        var bomResult = PrepareHashUpdate(bomInput, fresh);
        RequireAllows(Text(bomResult.UpdatedBytes), fresh);
        var singleQuoted = root.Replace("value=\"default-src 'none'; script-src 'self'; style-src 'self'; object-src 'none'\"",
            "value='default-src &apos;none&apos;; script-src &apos;self&apos;; style-src &apos;self&apos;; object-src &apos;none&apos;'", StringComparison.Ordinal) + "</configuration>";
        var singleResult = PrepareHashUpdate(Bytes(singleQuoted), fresh);
        RequireAllows(Text(singleResult.UpdatedBytes), fresh);
        return initial.AddedScriptHashes == 1 && initial.AddedStyleHashes == 1 &&
            next.AddedScriptHashes == 1 && next.AddedStyleHashes == 1 &&
            !PrepareHashUpdate(next.UpdatedBytes, fresh).Changed && nextText.Contains(unrelated, StringComparison.Ordinal) &&
            Text(previewResult.UpdatedBytes).StartsWith(root, StringComparison.Ordinal) &&
            bomResult.UpdatedBytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) &&
            Text(singleResult.UpdatedBytes).Contains("value='default-src &apos;none&apos;", StringComparison.Ordinal) &&
            !PrepareHashUpdate(noPolicy, fresh).Changed &&
            Rejects(root.Replace("script-src 'self'", "script-src 'self'; script-src 'none'", StringComparison.Ordinal) + "</configuration>") &&
            Rejects(root.Replace("object-src 'none'", "sandbox", StringComparison.Ordinal) + "</configuration>") &&
            Rejects(root.Replace("<system.webServer>", "<system.webServer configSource='external.config'>", StringComparison.Ordinal) + "</configuration>") &&
            Rejects("<!DOCTYPE configuration [<!ENTITY x 'test'>]><configuration/>") &&
            Rejects(preview, "/preview/../index.html");
    }
}
