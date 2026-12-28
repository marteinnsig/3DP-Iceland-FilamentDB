using FilamentDbApp.Services.Website;
using FluentFTP;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;

namespace FilamentDbApp.Services;

public sealed partial class FtpsWebsitePublisherService
{
    public const string PublicWebsiteBaseUrl = "https://3dpiceland.is/";

    private static string ManagedCspSummary(WebsiteCspDeployment? deployment) => deployment is null ? string.Empty :
        $"Managed CSP: {deployment.Security.RemotePath}; {deployment.Security.AddedScriptHashes} script / {deployment.Security.AddedStyleHashes} style hashes added; " +
        (deployment.HasChanges ? "security updated with verified backup" : "existing security already compatible") +
        (deployment.ReplacesBlockedLegacyTest ? "; blocked legacy Test replaced without granting its scripts permission" : string.Empty) +
        "; public HTTPS page/policy verified";

    private static WebsiteCspDeployment PrepareManagedCsp(FtpClient client, WebsiteProductionPublishPlan plan)
    {
        var test = plan.Schema == WebsiteProductionPublishPlanService.TestSchema;
        var path = test ? "/preview/index-test.html" : MainRemotePath;
        var pages = plan.Files.Where(file => file.RemotePath == path).ToArray();
        if (pages.Length != 1) throw new InvalidOperationException("The publish plan must contain exactly one managed main page.");
        return new WebsiteCspDeployment(new CspStore(client), path, IOFile.ReadAllBytes(pages[0].LocalPath), test, VerifyWebsiteHttps);
    }

    private sealed class CspStore(FtpClient client) : WebsiteCspDeployment.IStore
    {
        public byte[]? Read(string path)
        {
            ConnectWithRetry(client);
            if (!client.FileExists(path)) return null;
            using var stream = new System.IO.MemoryStream();
            if (!client.DownloadStream(stream, path)) throw new System.IO.IOException("Could not read managed website security artifact.");
            return stream.ToArray();
        }
        public void Write(string path, byte[] bytes)
        {
            ConnectWithRetry(client); EnsureParentDirectory(client, path);
            if (client.UploadBytes(bytes, path, FtpRemoteExists.NoCheck) != FtpStatus.Success)
                throw new System.IO.IOException("Could not stage managed website security artifact.");
        }
        public void Move(string source, string target)
        {
            ConnectWithRetry(client); EnsureParentDirectory(client, target);
            if (!client.MoveFile(source, target, FtpRemoteExists.Overwrite))
                throw new System.IO.IOException("Could not activate managed website security artifact.");
        }
        public void Delete(string path)
        {
            ConnectWithRetry(client);
            if (client.FileExists(path)) client.DeleteFile(path);
            if (client.FileExists(path)) throw new System.IO.IOException("Could not remove owned website security artifact during recovery.");
        }
    }

    private static void VerifyWebsiteHttps(string pagePath, byte[] expectedPage, bool requireCsp, bool requireBody)
    {
        if (pagePath is not ("/index.html" or "/preview/index-test.html"))
            throw new InvalidOperationException("Unsupported public website verification route.");
        // This application's governed public origin is explicit, never derived from FTPS
        // credentials or a user-controlled page/canonical link.
        var uri = new Uri(new Uri(PublicWebsiteBaseUrl), pagePath == MainRemotePath ? "/" : pagePath);
        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(45) };
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };
        using var response = http.Send(request);
        response.EnsureSuccessStatusCode();
        var delivered = response.RequestMessage?.RequestUri;
        if (delivered is null || delivered.Scheme != Uri.UriSchemeHttps || delivered.Host != uri.Host ||
            delivered.Port != uri.Port || delivered.AbsolutePath != uri.AbsolutePath)
            throw new InvalidOperationException("Public website verification was redirected outside its exact HTTPS route.");
        var html = Encoding.UTF8.GetString(expectedPage).TrimStart('\uFEFF');
        if (response.Headers.TryGetValues("Content-Security-Policy", out var policies))
        {
            foreach (var policy in policies)
            {
                var config = "<configuration><system.webServer><httpProtocol><customHeaders><add name='Content-Security-Policy' value=\"" +
                    System.Security.SecurityElement.Escape(policy) + "\"/></customHeaders></httpProtocol></system.webServer></configuration>";
                IisWebsiteCspPolicyService.RequireAllows(config, html, pagePath);
            }
        }
        else if (requireCsp) throw new InvalidOperationException("The public website did not deliver its expected security policy.");
        if (requireBody && NormalizePublicWebsite(response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()) != NormalizePublicWebsite(expectedPage))
            throw new InvalidOperationException("Public HTTPS page bytes differ from the exact website publication artifact.");
    }

    private static string NormalizePublicWebsite(byte[] bytes)
    {
        static string Decode(string hex)
        {
            var value = Convert.FromHexString(hex);
            return Encoding.UTF8.GetString(value.Skip(1).Select(b => (byte)(b ^ value[0])).ToArray());
        }
        var text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
        // Only the established Cloudflare email-obfuscation rewrite is normalized.
        text = Regex.Replace(text, "href=\"/cdn-cgi/l/email-protection#([a-f0-9]+)\"", m => "href=\"mailto:" + Decode(m.Groups[1].Value) + "\"");
        text = Regex.Replace(text, "<span class=\"__cf_email__\" data-cfemail=\"([a-f0-9]+)\">[\\s\\S]*?</span>", m => Decode(m.Groups[1].Value));
        return Regex.Replace(text, "<script[^>]*src=\"/cdn-cgi/scripts/[^\"]*/cloudflare-static/email-decode.min.js\"[^>]*></script>", "");
    }
}
