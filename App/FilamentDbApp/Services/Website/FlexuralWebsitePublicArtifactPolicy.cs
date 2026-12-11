using System.Text.Json;
using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Public publishing rejects local-review artifacts independently of the rendering path.</summary>
public static class FlexuralWebsitePublicArtifactPolicy
{
    public static void RequirePublishable(string html)
    {
        if (Regex.IsMatch(html, "<aside\\b[^>]*\\bid\\s*=\\s*[\"']flexuralLocalPreviewBanner[\"']", RegexOptions.IgnoreCase))
            throw new InvalidOperationException("Local Flexural preview cannot be published. Generate a reviewed public snapshot first.");

        var scripts = Regex.Matches(html, @"<script\b[^>]*>([\s\S]*?)</script\s*>", RegexOptions.IgnoreCase);
        if (scripts.Count == 0) InspectDataDeclaration(html);
        else foreach (Match script in scripts) InspectDataDeclaration(script.Groups[1].Value);
    }

    private static void InspectDataDeclaration(string script)
    {
        for (var i = 0; i < script.Length;)
        {
            SkipTrivia(script, ref i);
            if (i >= script.Length) return;
            if (script[i] is '"' or '\'' or '`') { SkipQuoted(script, ref i); continue; }
            if (!IsIdentifierStart(script[i])) { i++; continue; }
            var token = ReadIdentifier(script, ref i);
            if (token is not ("const" or "let" or "var")) continue;
            SkipTrivia(script, ref i);
            if (i >= script.Length || !IsIdentifierStart(script[i])) continue;
            if (ReadIdentifier(script, ref i) != "DATA") continue;
            SkipTrivia(script, ref i);
            if (i >= script.Length || script[i] != '=') continue;
            i++;
            SkipTrivia(script, ref i);
            if (i >= script.Length || script[i] != '{')
                throw new InvalidOperationException("Website DATA must be a complete JSON object before publishing.");
            var start = i;
            var depth = 0;
            var inString = false;
            var escaped = false;
            var end = -1;
            for (; i < script.Length; i++)
            {
                var character = script[i];
                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (character == '\\') escaped = true;
                    else if (character == '"') inString = false;
                    continue;
                }
                if (character == '"') inString = true;
                else if (character == '{') depth++;
                else if (character == '}' && --depth == 0) { end = ++i; break; }
            }
            if (end < 0) throw new InvalidOperationException("Website DATA is incomplete; public publishing was stopped.");
            try
            {
                using var document = JsonDocument.Parse(script[start..end]);
                foreach (var dataset in document.RootElement.EnumerateObject())
                {
                    if (dataset.Value.ValueKind != JsonValueKind.Array) continue;
                    foreach (var row in dataset.Value.EnumerateArray())
                    {
                        if (row.ValueKind != JsonValueKind.Object || !row.TryGetProperty("flexural", out var flexural) ||
                            flexural.ValueKind != JsonValueKind.Object) continue;
                        if (HasDraftState(flexural) ||
                            flexural.TryGetProperty("behavior", out var behavior) && behavior.ValueKind == JsonValueKind.Object && HasDraftState(behavior))
                            throw new InvalidOperationException("Local Flexural review or unapproved development data cannot be published. Generate and approve a public snapshot first.");
                    }
                }
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Website DATA is malformed; public publishing was stopped.", ex);
            }
        }
    }

    private static bool IsTrue(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
    private static bool HasDraftState(JsonElement element) =>
        IsTrue(element, "localPreview") || IsTrue(element, "development") ||
        element.TryGetProperty("publicationApproved", out var approval) && approval.ValueKind == JsonValueKind.False;
    private static bool IsIdentifierStart(char value) => char.IsLetter(value) || value is '_' or '$';
    private static string ReadIdentifier(string text, ref int position)
    {
        var start = position++;
        while (position < text.Length && (IsIdentifierStart(text[position]) || char.IsDigit(text[position]))) position++;
        return text[start..position];
    }
    private static void SkipQuoted(string text, ref int position)
    {
        var quote = text[position++];
        while (position < text.Length)
        {
            if (text[position] == '\\') { position = Math.Min(text.Length, position + 2); continue; }
            if (text[position++] == quote) return;
        }
    }
    private static void SkipTrivia(string text, ref int position)
    {
        while (position < text.Length)
        {
            if (char.IsWhiteSpace(text[position])) { position++; continue; }
            if (position + 1 >= text.Length || text[position] != '/') return;
            if (text[position + 1] == '/')
            {
                position += 2;
                while (position < text.Length && text[position] is not ('\r' or '\n')) position++;
            }
            else if (text[position + 1] == '*')
            {
                var end = text.IndexOf("*/", position + 2, StringComparison.Ordinal);
                position = end < 0 ? text.Length : end + 2;
            }
            else return;
        }
    }

    public static bool Verify()
    {
        static bool Allowed(string html)
        {
            try { RequirePublishable(html); return true; }
            catch (InvalidOperationException) { return false; }
        }
        static string Html(object data) => "<script>const DATA=" + JsonSerializer.Serialize(data) + ";</script>";
        return Allowed("<html>Legacy publish-plan fixture without DATA</html>") &&
            Allowed(Html(new { tensile = new[] { new { label = "const DATA = { broken; localPreview true; quote\"} brace\\", flexural = new { localPreview = false } } } })) &&
            Allowed("<script>const note='const DATA = {broken'; /* const DATA={broken */ const DATA={\"tensile\":[]};</script>") &&
            !Allowed(Html(new { tensile = new[] { new { flexural = new { localPreview = true } } } })) &&
            !Allowed(Html(new { thermal = new[] { new { flexural = new { behavior = new { localPreview = true } } } } })) &&
            !Allowed(Html(new { tensile = new[] { new { flexural = new { localPreview = false, publicationApproved = false } } } })) &&
            !Allowed(Html(new { tensile = new[] { new { flexural = new { behavior = new { publicationApproved = true, development = true } } } } })) &&
            !Allowed("<aside id=\"flexuralLocalPreviewBanner\">Draft</aside>") &&
            !Allowed("<script>const DATA={\"tensile\":[};</script>") &&
            !Allowed("<script>const DATA=notJson;</script>");
    }
}
