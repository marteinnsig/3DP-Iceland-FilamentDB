using System.Security;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FilamentDbApp.Services.Website;

/// <summary>
/// Derives an explicitly owned Preview-only override from the current parent policy.
/// Never returns root configuration bytes and never imports permissions from a stale override.
/// </summary>
public static class WebsitePreviewCspPolicyService
{
    public const string RemoteConfigurationPath = "/preview/web.config";
    public const string RemotePagePath = "/preview/index-test.html";
    public const string ManagedMarker = "3DP-MANAGED-PREVIEW-CSP-v1";
    private const string Header = "Content-Security-Policy";

    public sealed record PreviewPolicyUpdate(byte[] Bytes, int AddedScriptHashes, int AddedStyleHashes,
        string? Policy, bool Changed);

    public static PreviewPolicyUpdate? Prepare(byte[]? rootConfiguration, byte[]? existingScopedConfiguration,
        string generatedHtml, string? previousHtml = null)
    {
        try
        {
            if (existingScopedConfiguration is not null) RequireManaged(existingScopedConfiguration);
            var rootText = rootConfiguration is null ? "<configuration/>" : Decode(rootConfiguration);
            RequireUnlockedScope(rootText);
            var parentPolicy = IisWebsiteCspPolicyService.GetEffectivePolicy(rootText, RemotePagePath);
            if (parentPolicy is null && existingScopedConfiguration is null) return null;

            // Rebase on today's inherited policy on every publication. Copying the old override
            // would silently retain permissions that the administrator removed from the parent.
            var bytes = Build(parentPolicy);
            var scripts = 0;
            var styles = 0;
            if (parentPolicy is not null)
            {
                foreach (var page in previousHtml is null ? new[] { generatedHtml } : new[] { previousHtml, generatedHtml })
                {
                    var update = IisWebsiteCspPolicyService.PrepareHashUpdate(bytes, page, RemotePagePath);
                    bytes = update.UpdatedBytes;
                    scripts += update.AddedScriptHashes;
                    styles += update.AddedStyleHashes;
                }
            }
            RequireManaged(bytes);
            var policy = IisWebsiteCspPolicyService.GetEffectivePolicy(Decode(bytes), RemotePagePath);
            IisWebsiteCspPolicyService.RequireAllows(Decode(bytes), generatedHtml, RemotePagePath);
            if (previousHtml is not null)
                IisWebsiteCspPolicyService.RequireAllows(Decode(bytes), previousHtml, RemotePagePath);
            return new(bytes, scripts, styles, policy,
                existingScopedConfiguration is null || !bytes.AsSpan().SequenceEqual(existingScopedConfiguration));
        }
        catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException or DecoderFallbackException)
        {
            throw new InvalidOperationException("Website Test publication blocked before remote changes: Preview security configuration is not safely managed or its inherited policy cannot be preserved. Production configuration is unchanged.", ex);
        }
    }

    private static string Decode(byte[] value) => new UTF8Encoding(false, true).GetString(value).TrimStart('\uFEFF');

    private static XDocument Parse(string text)
    {
        using var reader = XmlReader.Create(new System.IO.StringReader(text), new XmlReaderSettings
        { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var document = XDocument.Load(reader);
        if (document.Declaration?.Encoding is { } encoding && !encoding.Equals("utf-8", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException();
        return document;
    }

    private static byte[] Build(string? policy)
    {
        var headers = policy is null ? string.Empty :
            "<system.webServer><httpProtocol><customHeaders><remove name=\"" + Header + "\"/>" +
            "<add name=\"" + Header + "\" value=\"" + SecurityElement.Escape(policy) + "\"/>" +
            "</customHeaders></httpProtocol></system.webServer>";
        return Encoding.UTF8.GetBytes("<?xml version=\"1.0\" encoding=\"utf-8\"?><configuration><!--" +
            ManagedMarker + "-->" + headers + "</configuration>");
    }

    private static void RequireManaged(byte[] bytes)
    {
        var document = Parse(Decode(bytes));
        var root = document.Root;
        if (root?.Name != "configuration" || root.HasAttributes) throw new InvalidOperationException();
        var comments = document.DescendantNodes().OfType<XComment>().ToArray();
        if (comments.Length != 1 || comments[0].Parent != root || comments[0].Value != ManagedMarker)
            throw new InvalidOperationException();
        var policy = root.Element("system.webServer")?.Element("httpProtocol")?.Element("customHeaders")?
            .Elements("add").Where(element => (string?)element.Attribute("name") == Header)
            .Select(element => (string?)element.Attribute("value")).SingleOrDefault();
        // Exact generated shape: no extra headers, rewrite rules, locations, processing
        // instructions, attributes, comments or configuration-owned behavior is replaceable.
        if (!XNode.DeepEquals(document, Parse(Decode(Build(policy))))) throw new InvalidOperationException();
    }

    private static void RequireUnlockedScope(string rootText)
    {
        var document = Parse(rootText);
        var root = document.Root ?? throw new InvalidOperationException();
        var scopes = new List<XElement> { root };
        foreach (var location in root.Elements("location"))
        {
            var scope = ((string?)location.Attribute("path") ?? "").Trim().Replace('\\', '/').Trim('/');
            while (scope.StartsWith("./", StringComparison.Ordinal)) scope = scope[2..];
            if (scope == "." || scope.Equals("preview", StringComparison.OrdinalIgnoreCase) ||
                scope.Equals("preview/index-test.html", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals((string?)location.Attribute("overrideMode"), "Deny", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException();
                scopes.Add(location);
            }
        }
        foreach (var scope in scopes)
        {
            XElement? section = scope;
            foreach (var name in new[] { "system.webServer", "httpProtocol", "customHeaders" })
            {
                section = section?.Element(name);
                if (section?.Attributes().Any(attribute => attribute.Name.LocalName.StartsWith("lock", StringComparison.OrdinalIgnoreCase)) == true)
                    throw new InvalidOperationException();
            }
        }
    }

    public static bool Verify()
    {
        byte[] Bytes(string text) => Encoding.UTF8.GetBytes(text);
        string Config(string policy) => "<configuration><system.webServer><httpProtocol><customHeaders>" +
            "<add name='X-Content-Type-Options' value='nosniff'/><add name='Content-Security-Policy' value=\"" +
            SecurityElement.Escape(policy) + "\"/></customHeaders></httpProtocol></system.webServer></configuration>";
        const string initial = "default-src 'none'; script-src 'self'; style-src 'self'; object-src 'none'; connect-src 'self'";
        const string previous = "<script>const DATA={v:1};</script><style>body{color:red}</style>";
        const string fresh = "<script>const DATA={v:2};</script><style>body{color:red}</style>";
        var parent = Bytes(Config(initial));
        var original = parent.ToArray();
        var first = Prepare(parent, null, previous)!;
        var next = Prepare(parent, first.Bytes, fresh, previous)!;
        var repeated = Prepare(parent, next.Bytes, fresh, previous)!;
        var tightened = Prepare(Bytes(Config(initial.Replace("connect-src 'self'", "connect-src 'none'", StringComparison.Ordinal))), next.Bytes, fresh, previous)!;
        var noParent = Prepare(null, next.Bytes, fresh)!;
        bool Rejects(byte[]? root, byte[]? existing)
        {
            try { Prepare(root, existing, fresh); return false; }
            catch (InvalidOperationException) { return true; }
        }
        var effective = IisWebsiteCspPolicyService.GetEffectivePolicy(Decode(tightened.Bytes), RemotePagePath)!;
        return parent.AsSpan().SequenceEqual(original) && first.Changed && next.Changed && !repeated.Changed &&
            first.AddedScriptHashes == 1 && next.AddedScriptHashes == 2 && next.AddedStyleHashes == 1 &&
            effective.Contains("connect-src 'none'", StringComparison.Ordinal) && !effective.Contains("connect-src 'self'", StringComparison.Ordinal) &&
            !effective.Contains("unsafe-inline", StringComparison.Ordinal) && noParent.Policy is null &&
            Prepare(null, null, fresh) is null &&
            Rejects(parent, Bytes("<configuration/>")) &&
            Rejects(parent, Bytes(Decode(next.Bytes).Replace("</configuration>", "<appSettings/></configuration>", StringComparison.Ordinal))) &&
            Rejects(Bytes(Config(initial).Replace("<customHeaders>", "<customHeaders lockItem='true'>", StringComparison.Ordinal)), null) &&
            Rejects(Bytes(Config(initial.Replace("object-src 'none'", "sandbox", StringComparison.Ordinal))), null);
    }
}
