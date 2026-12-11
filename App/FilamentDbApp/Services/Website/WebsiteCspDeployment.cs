using System.Security.Cryptography;
using System.Text;

namespace FilamentDbApp.Services.Website;

/// <summary>A managed security artifact, outside the user-controlled content plan.</summary>
public sealed class WebsiteCspDeployment
{
    public interface IStore
    {
        byte[]? Read(string path);
        void Write(string path, byte[] bytes);
        void Move(string source, string target);
        void Delete(string path);
    }

    public sealed record Evidence(string RemotePath, bool OriginalExisted, string OriginalSha256,
        string PublishedSha256, int AddedScriptHashes, int AddedStyleHashes, bool Changed);

    private readonly IStore _store;
    private readonly Action<string, byte[], bool, bool> _verifyHttps;
    private readonly string _pagePath;
    private readonly byte[] _page;
    private readonly byte[]? _previousPage;
    private readonly byte[]? _original;
    private readonly byte[]? _next;
    private readonly byte[]? _parent;
    private readonly bool _test;
    private readonly bool _previousPageAllowed = true;
    private string? _stagedPath;
    private bool _attempted;
    public Evidence Security { get; }
    public bool HasChanges => Security.Changed;
    public string PagePath => _pagePath;
    public bool ReplacesBlockedLegacyTest => _test && _original is null && _previousPage is not null && !_previousPageAllowed;

    public WebsiteCspDeployment(IStore store, string pagePath, byte[] page, bool test,
        Action<string, byte[], bool, bool> verifyHttps)
    {
        if (pagePath != (test ? "/preview/index-test.html" : "/index.html"))
            throw new InvalidOperationException("Unsupported managed website CSP target.");
        _store = store; _pagePath = pagePath; _page = page.ToArray(); _test = test;
        _verifyHttps = verifyHttps; _previousPage = store.Read(pagePath);
        var root = store.Read("/web.config");
        var configPath = test ? "/preview/web.config" : "/web.config";
        _original = test ? store.Read(configPath) : root;
        _parent = test ? root : null;
        var scripts = 0; var styles = 0;
        // Trust only the new local artifact. A downloaded predecessor must already be
        // permitted by its existing policy; never bless a previously blocked injection.
        if (_previousPage is not null)
        {
            var originalPolicy = _original is not null &&
                IisWebsiteCspPolicyService.GetEffectivePolicy(Text(_original), test ? "/index-test.html" : pagePath) is not null
                ? _original : root;
            var configuration = originalPolicy is null ? "<configuration/>" : Text(originalPolicy);
            var policyRoute = test && ReferenceEquals(originalPolicy, _original) ? "/index-test.html" : pagePath;
            // Unsupported policy structures still fail closed. Only a missing hash on an
            // already-blocked, legacy isolated Test page may be replaced from local bytes.
            IisWebsiteCspPolicyService.RequireAllows(configuration, string.Empty, policyRoute);
            try { IisWebsiteCspPolicyService.RequireAllows(configuration, Text(_previousPage), policyRoute); }
            catch (InvalidOperationException) when (test && _original is null)
            {
                _previousPageAllowed = false;
            }
        }
        if (test)
        {
            var update = WebsitePreviewCspPolicyService.Prepare(root, _original, Text(_page),
                _previousPage is null || !_previousPageAllowed ? null : Text(_previousPage));
            _next = update?.Bytes;
            scripts = update?.AddedScriptHashes ?? 0; styles = update?.AddedStyleHashes ?? 0;
        }
        else if (root is not null)
        {
            var next = IisWebsiteCspPolicyService.PrepareHashUpdate(root, Text(_page));
            _next = next.UpdatedBytes; scripts += next.AddedScriptHashes; styles += next.AddedStyleHashes;
        }
        var changed = !Equal(_original, _next);
        Security = new(configPath, _original is not null, Hash(_original), Hash(_next), changed ? scripts : 0, changed ? styles : 0, changed);
    }

    public void Stage(string backupFolder)
    {
        GuardPredecessors();
        if (_previousPage is not null) WriteChecked(backupFolder + "/security/previous-page.html", _previousPage);
        if (!HasChanges) return;
        if (_original is not null) WriteChecked(backupFolder + "/security/original.web.config", _original);
        _stagedPath = backupFolder + "/security/staged.web.config";
        if (_next is null) throw new InvalidOperationException("Managed CSP removal is unsupported.");
        WriteChecked(_stagedPath, _next);
    }

    public void Activate()
    {
        GuardPredecessors();
        if (HasChanges)
        {
            if (_stagedPath is null || _next is null) throw new InvalidOperationException("CSP was not staged.");
            Guard(_stagedPath, _next);
            _attempted = true;
            _store.Move(_stagedPath, Security.RemotePath);
            Guard(Security.RemotePath, _next);
        }
        // Existing pages must stay usable before any content activation. For a new Test
        // route, first verify HTTPS after its page exists; Production is never used as a probe.
        if (_previousPage is not null)
        {
            if (_previousPageAllowed) _verifyHttps(_pagePath, _previousPage, HasPolicy(), true);
            _verifyHttps(_pagePath, _page, HasPolicy(), false);
        }
    }

    public void VerifyPublished()
    {
        Guard(Security.RemotePath, _next);
        if (_test) Guard("/web.config", _parent);
        Guard(_pagePath, _page);
        _verifyHttps(_pagePath, _page, HasPolicy(), true);
    }

    public void RequirePagePredecessor()
    {
        Guard(_pagePath, _previousPage);
        Guard(Security.RemotePath, _next);
        if (_test) Guard("/web.config", _parent);
    }

    public void VerifyUnchangedDeployment()
    {
        GuardPredecessors();
        _verifyHttps(_pagePath, _page, HasPolicy(), true);
    }

    public void Rollback(string backupFolder, bool contentRestored)
    {
        if (!_attempted) return;
        // A partly restored page must retain permission for both versions. Never restore
        // an older CSP over a still-active successor page or concurrent administrator edit.
        if (!contentRestored) throw new InvalidOperationException("CSP retained until content recovery completes.");
        Guard(_pagePath, _previousPage);
        if (_test) Guard("/web.config", _parent);
        var current = _store.Read(Security.RemotePath);
        if (Equal(current, _original)) return;
        Guard(Security.RemotePath, _next);
        if (_original is null)
        {
            Guard(_pagePath, _previousPage);
            if (_test) Guard("/web.config", _parent);
            _store.Delete(Security.RemotePath);
        }
        else
        {
            Guard(backupFolder + "/security/original.web.config", _original);
            var rollback = backupFolder + "/security/rollback.web.config";
            WriteChecked(rollback, _original);
            Guard(Security.RemotePath, _next);
            Guard(_pagePath, _previousPage);
            if (_test) Guard("/web.config", _parent);
            _store.Move(rollback, Security.RemotePath);
        }
        Guard(Security.RemotePath, _original);
        // A previously blocked legacy Test page returns to that exact original state;
        // do not misreport its pre-existing CSP block as a failed recovery or trust it.
        if (_previousPage is not null && _previousPageAllowed) _verifyHttps(_pagePath, _previousPage, OriginalHasPolicy(), true);
    }

    public void RestorePage(string backupFolder)
    {
        if (Equal(_store.Read(_pagePath), _previousPage)) return;
        Guard(_pagePath, _page);
        if (_previousPage is null) _store.Delete(_pagePath);
        else
        {
            Guard(backupFolder + "/security/previous-page.html", _previousPage);
            var staged = backupFolder + "/security/rollback-page.html";
            WriteChecked(staged, _previousPage);
            Guard(_pagePath, _page);
            _store.Move(staged, _pagePath);
        }
        Guard(_pagePath, _previousPage);
    }

    private bool OriginalHasPolicy() => _test
        ? _original is not null && IisWebsiteCspPolicyService.GetEffectivePolicy(Text(_original), "/index-test.html") is not null ||
          _parent is not null && IisWebsiteCspPolicyService.GetEffectivePolicy(Text(_parent), _pagePath) is not null
        : _original is not null && IisWebsiteCspPolicyService.GetEffectivePolicy(Text(_original)) is not null;
    private bool HasPolicy() => _next is not null && IisWebsiteCspPolicyService.GetEffectivePolicy(Text(_next), _test ? "/index-test.html" : _pagePath) is not null;
    private void GuardPredecessors()
    {
        Guard(Security.RemotePath, _original);
        Guard(_pagePath, _previousPage);
        if (_test) Guard("/web.config", _parent);
    }
    private void Guard(string path, byte[]? expected)
    {
        if (!Equal(_store.Read(path), expected)) throw new InvalidOperationException("Managed website security/page predecessor changed; publication stopped.");
    }
    private void WriteChecked(string path, byte[] bytes)
    {
        _store.Write(path, bytes); Guard(path, bytes);
    }
    private static bool Equal(byte[]? left, byte[]? right) => left is null ? right is null : right is not null && left.SequenceEqual(right);
    private static string Hash(byte[]? bytes) => bytes is null ? string.Empty : Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Text(byte[] bytes) => Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
}
