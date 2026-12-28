using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace FilamentDbApp.Services.Website;

/// <summary>Read-only, fail-closed compatibility check. Never edits or relaxes a server policy.</summary>
public static partial class IisWebsiteCspPolicyService
{
    private const string Header = "Content-Security-Policy";

    public static void RequireAllows(string webConfigXml, string generatedHtml, string remotePagePath = "/index.html")
    {
        try
        {
            using var reader = XmlReader.Create(new System.IO.StringReader(webConfigXml), new XmlReaderSettings
            { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var document = XDocument.Load(reader);
            var (policy, _) = EffectivePolicy(document, remotePagePath);
            if (policy is null) return;
            var directives = ParseDirectives(policy);
            if (directives.TryGetValue("sandbox", out var sandbox) && !sandbox.Contains("allow-scripts", StringComparer.OrdinalIgnoreCase) ||
                directives.ContainsKey("require-trusted-types-for")) throw new InvalidOperationException();
            RequireHashes(directives, "script-src-elem", "script-src", InlineBodies(generatedHtml, "script"));
            RequireHashes(directives, "style-src-elem", "style-src", InlineBodies(generatedHtml, "style"));
            if (WebsiteAnalytics.RequiresGoogleSources(generatedHtml, remotePagePath) &&
                MissingAnalyticsSources(directives).Any()) throw new InvalidOperationException();
        }
        catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException)
        {
            throw new InvalidOperationException("Website publication blocked before remote changes. Check the IIS Content-Security-Policy against the page's inline hashes and required Google Analytics sources.", ex);
        }
    }

    private static bool HasCsp(XElement headers) => headers.Elements().Any(element =>
        string.Equals((string?)element.Attribute("name"), Header, StringComparison.OrdinalIgnoreCase));

    private static XElement? Headers(XElement container)
    {
        XElement? current = container;
        foreach (var name in new[] { "system.webServer", "httpProtocol", "customHeaders" })
        {
            if (current?.Attribute("configSource") is not null || current?.Attribute("file") is not null) throw new InvalidOperationException();
            if (current?.Elements(name).Skip(1).Any() == true) throw new InvalidOperationException();
            current = current?.Element(name);
        }
        if (current?.Attribute("configSource") is not null || current?.Attribute("file") is not null) throw new InvalidOperationException();
        return current;
    }

    private static (string? Policy, XElement? Owner) EffectivePolicy(XDocument document, string remotePagePath)
    {
        var root = document.Root;
        if (root?.Name != "configuration") throw new InvalidOperationException();
        var target = NormalizeScope(remotePagePath);
        if (target == ".") throw new InvalidOperationException();
        string? policy = null;
        XElement? owner = null;
        void Apply(XElement? headers)
        {
            if (headers is null) return;
            foreach (var element in headers.Elements())
            {
                if (element.Name == "clear") { policy = null; owner = null; continue; }
                if (!string.Equals((string?)element.Attribute("name"), Header, StringComparison.OrdinalIgnoreCase)) continue;
                if (element.Name == "remove") { policy = null; owner = null; continue; }
                if (element.Name != "add" || policy is not null || element.Attribute("value") is null)
                    throw new InvalidOperationException();
                policy = (string)element.Attribute("value")!;
                owner = element;
            }
        }
        Apply(Headers(root));
        var relevant = new Dictionary<string, XElement>(StringComparer.OrdinalIgnoreCase);
        foreach (var location in root.Elements("location"))
        {
            var preliminary = location.Element("system.webServer")?.Element("httpProtocol")?.Element("customHeaders");
            string scope;
            try { scope = NormalizeScope((string?)location.Attribute("path") ?? ""); }
            catch (InvalidOperationException)
            {
                if (preliminary is not null && HasCsp(preliminary)) throw;
                continue;
            }
            if (scope != "." && !target.Equals(scope, StringComparison.OrdinalIgnoreCase) &&
                !target.StartsWith(scope + "/", StringComparison.OrdinalIgnoreCase)) continue;
            var headers = Headers(location);
            if (headers is not null && !relevant.TryAdd(scope, headers)) throw new InvalidOperationException();
        }
        foreach (var entry in relevant.OrderBy(entry => entry.Key == "." ? 0 : entry.Key.Count(c => c == '/') + 1))
            Apply(entry.Value);
        return (policy, owner);
    }

    private static string NormalizeScope(string raw)
    {
        raw = raw.Trim().Replace('\\', '/');
        var path = raw.Trim('/');
        if (raw.Length > 0 && path.Length == 0) path = ".";
        while (path.StartsWith("./", StringComparison.Ordinal)) path = path[2..];
        if (path.Length == 0 || path.IndexOfAny(['*', '?', '%', '#', ':']) >= 0 ||
            path.Any(char.IsWhiteSpace) || path.Split('/').Any(part => part is ".." or ""))
            throw new InvalidOperationException();
        return path;
    }

    private static Dictionary<string, string[]> ParseDirectives(string policy)
    {
        if (policy.Contains(',')) throw new InvalidOperationException(); // Multiple policies require separate browser enforcement.
        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in policy.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var tokens = part.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) continue;
            if (!Regex.IsMatch(tokens[0], "^[A-Za-z][A-Za-z0-9-]*$") || !result.TryAdd(tokens[0], tokens.Skip(1).ToArray()))
                throw new InvalidOperationException();
        }
        return result;
    }

    private static void RequireHashes(IReadOnlyDictionary<string, string[]> directives, string elementDirective,
        string fallbackDirective, IEnumerable<string> bodies)
    {
        if (!directives.TryGetValue(elementDirective, out var sources) &&
            !directives.TryGetValue(fallbackDirective, out sources) &&
            !directives.TryGetValue("default-src", out sources)) return;
        foreach (var body in bodies)
        {
            var bytes = Encoding.UTF8.GetBytes(body.Replace("\r\n", "\n").Replace('\r', '\n'));
            var hashes = new[] { "'sha256-" + Convert.ToBase64String(SHA256.HashData(bytes)) + "'",
                "'sha384-" + Convert.ToBase64String(SHA384.HashData(bytes)) + "'",
                "'sha512-" + Convert.ToBase64String(SHA512.HashData(bytes)) + "'" };
            if (!hashes.Any(hash => sources.Contains(hash, StringComparer.Ordinal))) throw new InvalidOperationException();
        }
    }

    private static IEnumerable<string> InlineBodies(string html, string tag)
    {
        var pattern = "<" + tag + "\\b(?<attrs>(?:\"[^\"]*\"|'[^']*'|[^'\">])*)>(?<body>[\\s\\S]*?)</" + tag + "\\s*>";
        foreach (Match match in Regex.Matches(html, pattern, RegexOptions.IgnoreCase))
        {
            // Attribute-looking text inside another quoted value is not a real src.
            var attributeNames = Regex.Replace(match.Groups["attrs"].Value, "\"[^\"]*\"|'[^']*'", "\"\"");
            if (tag == "script" && Regex.IsMatch(attributeNames, @"(?:^|\s)src(?:\s*=|\s|$)", RegexOptions.IgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(match.Groups["body"].Value)) yield return match.Groups["body"].Value;
        }
    }

    public static bool Verify()
    {
        const string html = "<style>body { color: red; }\n</style><script>const DATA={value:1};\nrenderAll();</script>";
        string HashFor(string body) => "'sha256-" + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(body))) + "'";
        var policy = "default-src 'none'; script-src " + HashFor("const DATA={value:1};\nrenderAll();") +
            "; style-src " + HashFor("body { color: red; }\n") + "; object-src 'none'; base-uri 'none'";
        string Config(string value, string extra = "") => "<configuration><system.webServer><httpProtocol><customHeaders><remove name='Content-Security-Policy'/><add name='Content-Security-Policy' value=\"" +
            System.Security.SecurityElement.Escape(value) + "\"/></customHeaders></httpProtocol></system.webServer>" + extra + "</configuration>";
        bool Allows(string config, string page) { try { RequireAllows(config, page); return true; } catch (InvalidOperationException) { return false; } }
        var unrelated = "<location path='documents'><system.webServer><httpProtocol><customHeaders><remove name='Content-Security-Policy'/><add name='Content-Security-Policy' value=\"base-uri 'none'; object-src 'none'; sandbox\"/></customHeaders></httpProtocol></system.webServer></location>";
        return Allows(Config(policy, unrelated), html) && Allows(Config(policy), html.Replace("\n", "\r\n")) &&
            !Allows(Config(policy), html.Replace("value:1", "value:2")) &&
            !Allows(Config(policy), html.Replace("renderAll()", "renderNew()")) &&
            !Allows(Config(policy), html.Replace("<script>", "<script data-label=\" src='not-an-attribute'\">").Replace("value:1", "value:2")) &&
            !Allows(Config(policy), html.Replace("red", "blue")) &&
            !Allows(Config("script-src 'unsafe-inline'; style-src 'unsafe-inline'"), html) &&
            !Allows(Config(policy + "; script-src 'unsafe-inline'"), html) &&
            !Allows(Config(policy + "; sandbox"), html) &&
            Allows(Config("object-src 'none'; base-uri 'none'"), html) &&
            Allows("<configuration/>", html) && !Allows(Config("default-src 'none'"), html) &&
            !Allows(Config("default-src 'self'"), html) &&
            Allows("<configuration><appSettings configSource='unrelated.config'/></configuration>", html) &&
            !Allows("<configuration><system.webServer configSource='unknown.config'/></configuration>", html) &&
            Allows(Config(policy.Replace("script-src", "script-src-elem") + "; script-src 'none'"), html) &&
            !Allows(Config(policy.Replace("script-src", "script-src-elem") + "; script-src 'none'"), html.Replace("value:1", "value:2"));
    }
}
