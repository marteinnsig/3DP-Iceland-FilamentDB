using System.Text;

namespace FilamentDbApp.Services.Website;

/// <summary>Fault-injected acceptance over the native CSP transaction; no network or owner data.</summary>
public static class WebsiteCspDeploymentVerification
{
    private const string Root = "/index.html";
    private const string Config = "/web.config";
    private const string Backup = "/backups/verification-owned";
    private const string OldPage = "<script>const DATA={value:1};render();</script><style>body{color:red}</style>";
    private const string NextPage = "<script>const DATA={value:2};render();</script><style>body{color:red}</style>";
    private const string ThirdPage = "<script>const DATA={value:3};render();</script><style>body{color:red}</style>";

    public static bool Verify()
    {
        try
        {
            SuccessiveUpdatesAndNoOp();
            ProductionAnalytics();
            StageFailures();
            PredecessorDrift();
            UntrustedPredecessor();
            BlockedLegacyTest();
            ActivationFailures();
            ContentAndFinalVerificationFailures();
            ConcurrentChangeAndIncompleteRecovery();
            PostActivationPredecessorDrift();
            RestorePageContract();
            ScopedTestIsolation();
            EmptyScopedPolicyRollback();
            return true;
        }
        catch { return false; }
    }

    private static void SuccessiveUpdatesAndNoOp()
    {
        var store = CreateStore();
        var http = new HttpsProbe(store);
        var first = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, http.Verify);
        Require(first.HasChanges, "First DATA change requires an exact script hash.");
        first.Stage(Backup); first.Activate();
        Require(http.BodyChecks == 1 && http.PolicyChecks == 2, "Old body and both policies must verify before content activation.");
        store.Write(Root, Bytes(NextPage)); first.VerifyPublished();
        var second = new WebsiteCspDeployment(store, Root, Bytes(ThirdPage), false, http.Verify);
        Require(second.HasChanges, "A subsequent DATA change must work independently.");
        second.Stage(Backup + "-second"); second.Activate(); store.Write(Root, Bytes(ThirdPage)); second.VerifyPublished();
        var noOp = new WebsiteCspDeployment(store, Root, Bytes(ThirdPage), false, http.Verify);
        var configBefore = store.Read(Config)!;
        Require(!noOp.HasChanges, "Repeated exact page must not create a policy change.");
        noOp.Stage(Backup + "-noop"); noOp.Activate(); noOp.VerifyPublished(); noOp.VerifyUnchangedDeployment();
        Require(Equal(store.Read(Config), configBefore) &&
            !store.Files.Keys.Any(path => path.StartsWith(Backup + "-noop/security/", StringComparison.Ordinal) && path.EndsWith("web.config", StringComparison.Ordinal)),
            "No-op policy must not stage, back up or mutate security configuration; predecessor-page evidence is allowed.");
    }

    private static void ProductionAnalytics()
    {
        const string page = "<html><head><meta charset=\"utf-8\"/></head><body>" + OldPage + "</body></html>";
        var tagged = WebsiteAnalytics.ForProduction(page);
        Require(tagged.Contains("<script async src=\"https://www.googletagmanager.com/gtm.js?id=GTM-MPB9GPRV\"></script>") &&
            tagged.Contains("gtag('js', new Date());") && WebsiteAnalytics.CleanTemplate(tagged) == page &&
            WebsiteAnalytics.CleanTemplate(tagged.ReplaceLineEndings("\r\n")) == page, "Tag and template reuse must be exact.");
        var store = CreateStore();
        var original = store.Read(Config)!;
        var http = new HttpsProbe(store);
        MustThrow(() => IisWebsiteCspPolicyService.PrepareHashUpdate(original, tagged, "/preview/index-test.html"));
        MustThrow(() => IisWebsiteCspPolicyService.PrepareHashUpdate(original, tagged.Replace("GTM-MPB9GPRV", "GTM-OTHER")));
        MustThrow(() => IisWebsiteCspPolicyService.PrepareHashUpdate(original, tagged + tagged));
        var deployment = new WebsiteCspDeployment(store, Root, Bytes(tagged), false, http.Verify);
        deployment.Stage(Backup);
        deployment.Activate();
        store.Write(Root, Bytes(tagged));
        deployment.VerifyPublished();
        var config = store.Read(Config)!;
        var policy = IisWebsiteCspPolicyService.GetEffectivePolicy(Text(config))!;
        Require(policy.Contains("default-src 'none';") && policy.Contains("https://www.googletagmanager.com") &&
            policy.Contains("https://*.google-analytics.com") && !policy.Contains("unsafe-") && !policy.Contains("doubleclick") &&
            !IisWebsiteCspPolicyService.PrepareHashUpdate(config, tagged).Changed, "Production Analytics must be narrow and repeatable.");
        foreach (var source in new[] { "https://www.googletagmanager.com", "https://*.google-analytics.com" })
            MustThrow(() => IisWebsiteCspPolicyService.RequireAllows(Text(config).Replace(source, ""), tagged));
        deployment.RestorePage(Backup);
        deployment.Rollback(Backup, true);
        Require(Equal(original, store.Read(Config)) && Equal(Bytes(OldPage), store.Read(Root)), "Analytics rollback must restore both predecessors.");
    }

    private static void StageFailures()
    {
        foreach (var suffix in new[] { "/security/original.web.config", "/security/staged.web.config" })
        {
            var store = CreateStore(); var original = store.Read(Config)!;
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, new HttpsProbe(store).Verify);
            store.BeforeWrite = path => { if (path.EndsWith(suffix, StringComparison.Ordinal)) throw new InvalidOperationException("Injected write failure."); };
            MustThrow(() => transaction.Stage(Backup));
            store.BeforeWrite = null; transaction.Rollback(Backup, true);
            Require(Equal(store.Read(Config), original) && Equal(store.Read(Root), Bytes(OldPage)), "Stage failure must leave live predecessors intact.");
        }
        var corrupt = CreateStore();
        var guarded = new WebsiteCspDeployment(corrupt, Root, Bytes(NextPage), false, new HttpsProbe(corrupt).Verify);
        corrupt.AfterWrite = path => { if (path.EndsWith("original.web.config", StringComparison.Ordinal)) corrupt.Files[path] = Bytes("corrupt"); };
        MustThrow(() => guarded.Stage(Backup));
        Require(Equal(corrupt.Read(Root), Bytes(OldPage)), "Corrupt backup must prevent activation.");
    }

    private static void ActivationFailures()
    {
        foreach (var failAfterMove in new[] { false, true })
        {
            var store = CreateStore(); var original = store.Read(Config)!; var http = new HttpsProbe(store);
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, http.Verify);
            transaction.Stage(Backup);
            var once = false;
            store.OnMove = (source, target, after) =>
            {
                if (target == Config && after == failAfterMove && !once) { once = true; throw new InvalidOperationException("Injected config activation failure."); }
            };
            MustThrow(transaction.Activate); store.OnMove = null; transaction.Rollback(Backup, true);
            Require(Equal(store.Read(Config), original), "Activation failure, including a lost reply after rename, must recover original policy.");
        }
        {
            var store = CreateStore(); var original = store.Read(Config)!; var http = new HttpsProbe(store) { DeliveredOverride = Text(original) };
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, http.Verify);
            transaction.Stage(Backup);
            MustThrow(transaction.Activate); // HTTPS still delivers old policy: it permits OldPage but rejects NextPage.
            http.DeliveredOverride = null; transaction.Rollback(Backup, true);
            Require(Equal(store.Read(Config), original) && Equal(store.Read(Root), Bytes(OldPage)), "Delivered-policy failure must precede content activation and restore policy.");
        }
    }

    private static void PredecessorDrift()
    {
        foreach (var changedPath in new[] { Config, Root })
        {
            foreach (var afterStaging in new[] { false, true })
            {
                var store = CreateStore();
                var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, new HttpsProbe(store).Verify);
                if (afterStaging) transaction.Stage(Backup);
                var concurrent = Bytes(changedPath == Config
                    ? Text(store.Read(Config)!).Replace("</configuration>", "<!--external-edit--></configuration>", StringComparison.Ordinal)
                    : ThirdPage);
                store.Write(changedPath, concurrent);
                if (afterStaging) MustThrow(transaction.Activate);
                else MustThrow(() => transaction.Stage(Backup));
                transaction.Rollback(Backup, true);
                Require(Equal(store.Read(changedPath), concurrent), "Changed page/config predecessor must abort without overwriting the concurrent edit.");
            }
        }
    }

    private static void ContentAndFinalVerificationFailures()
    {
        foreach (var afterContentActivation in new[] { false, true })
        {
            var store = CreateStore(); var original = store.Read(Config)!; var http = new HttpsProbe(store);
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, http.Verify);
            transaction.Stage(Backup); transaction.Activate();
            if (afterContentActivation)
            {
                store.Write(Root, Bytes(NextPage)); http.FailBody = true;
                MustThrow(transaction.VerifyPublished); http.FailBody = false;
                transaction.RestorePage(Backup); // Content owner recovers old bytes before security rollback.
            }
            else
            {
                store.BeforeWrite = path => { if (path == Root) throw new InvalidOperationException("Injected root activation failure."); };
                MustThrow(() => store.Write(Root, Bytes(NextPage))); store.BeforeWrite = null;
            }
            transaction.Rollback(Backup, true);
            Require(Equal(store.Read(Config), original) && Equal(store.Read(Root), Bytes(OldPage)), "Failed content/final HTTPS verification must recover old page and policy as a pair.");
        }
    }

    private static void ConcurrentChangeAndIncompleteRecovery()
    {
        {
            var store = CreateStore(); var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, new HttpsProbe(store).Verify);
            transaction.Stage(Backup); transaction.Activate();
            var administratorBytes = Bytes(Text(store.Read(Config)!).Replace("</configuration>", "<!--administrator-change--></configuration>", StringComparison.Ordinal));
            store.Write(Config, administratorBytes);
            MustThrow(() => transaction.Rollback(Backup, true));
            Require(Equal(store.Read(Config), administratorBytes), "Concurrent administrator configuration must remain untouched.");
        }
        {
            var store = CreateStore(); var http = new HttpsProbe(store);
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, http.Verify);
            transaction.Stage(Backup); transaction.Activate(); store.Write(Root, Bytes(NextPage));
            var permitted = store.Read(Config)!;
            MustThrow(() => transaction.Rollback(Backup, false));
            Require(Equal(store.Read(Config), permitted), "Incomplete content recovery must retain successor permission.");
            transaction.VerifyPublished();
        }
    }

    private static void ScopedTestIsolation()
    {
        foreach (var previousPageExists in new[] { false, true })
        {
            var store = CreateStore(); var root = store.Read(Config)!; var production = store.Read(Root)!;
            if (previousPageExists) store.Write(WebsitePreviewCspPolicyService.RemotePagePath, Bytes(OldPage));
            var transaction = new WebsiteCspDeployment(store, WebsitePreviewCspPolicyService.RemotePagePath, Bytes(NextPage), true, new HttpsProbe(store).Verify);
            transaction.Stage(Backup); transaction.Activate();
            store.Write(WebsitePreviewCspPolicyService.RemotePagePath, Bytes(NextPage)); transaction.VerifyPublished();
            Require(Equal(store.Read(Config), root) && Equal(store.Read(Root), production), "Website Test must not mutate root config or Production page.");
            transaction.RestorePage(Backup);
            transaction.Rollback(Backup, true);
            Require(store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath) is null && Equal(store.Read(Config), root), "New Preview-scoped config must be removed on rollback with parent unchanged.");
        }
    }

    private static void UntrustedPredecessor()
    {
        foreach (var test in new[] { false, true })
        {
            var store = CreateStore();
            var pagePath = test ? WebsitePreviewCspPolicyService.RemotePagePath : Root;
            store.Files[pagePath] = Bytes(ThirdPage); // Never authorized by the existing parent policy.
            var original = store.Read(Config)!;
            byte[]? originalScoped = null;
            if (test)
            {
                originalScoped = WebsitePreviewCspPolicyService.Prepare(original, null, OldPage)!.Bytes;
                store.Files[WebsitePreviewCspPolicyService.RemoteConfigurationPath] = originalScoped;
            }
            MustThrow(() => _ = new WebsiteCspDeployment(store, pagePath, Bytes(NextPage), test, new HttpsProbe(store).Verify));
            Require(store.Mutations == 0 && Equal(store.Read(Config), original) &&
                Equal(store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath), originalScoped),
                "An unauthorized downloaded predecessor must be rejected before staging or granting it any new permission.");
        }
    }

    private static void BlockedLegacyTest()
    {
        foreach (var failFinalHttps in new[] { false, true })
        {
            var store = CreateStore(); var root = store.Read(Config)!; var production = store.Read(Root)!;
            var path = WebsitePreviewCspPolicyService.RemotePagePath;
            store.Files[path] = Bytes(ThirdPage); // Existing isolated legacy page is already blocked.
            var http = new HttpsProbe(store);
            var transaction = new WebsiteCspDeployment(store, path, Bytes(NextPage), true, http.Verify);
            Require(transaction.ReplacesBlockedLegacyTest, "Blocked legacy Test must be recognized without granting its hashes.");
            transaction.Stage(Backup); transaction.Activate();
            var scoped = Text(store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath)!);
            IisWebsiteCspPolicyService.RequireAllows(scoped, NextPage, "/index-test.html");
            MustThrow(() => IisWebsiteCspPolicyService.RequireAllows(scoped, ThirdPage, "/index-test.html"));
            Require(http.BodyChecks == 0 && http.PolicyChecks == 1, "Only new local code is checked/authorized during blocked legacy migration.");
            store.Write(path, Bytes(NextPage));
            if (failFinalHttps)
            {
                http.FailBody = true; MustThrow(transaction.VerifyPublished); http.FailBody = false;
                transaction.RestorePage(Backup); transaction.Rollback(Backup, true);
                Require(Equal(store.Read(path), Bytes(ThirdPage)) && store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath) is null,
                    "Failed migration must restore the exact prior blocked Test state without blessing old scripts or misreporting recovery failure.");
            }
            else transaction.VerifyPublished();
            Require(Equal(store.Read(Config), root) && Equal(store.Read(Root), production), "Legacy Test replacement must never change Production.");
        }
    }

    private static void PostActivationPredecessorDrift()
    {
        {
            var store = CreateStore();
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, new HttpsProbe(store).Verify);
            transaction.Stage(Backup); transaction.Activate();
            var permitted = store.Read(Config)!;
            store.Write(Root, Bytes(ThirdPage));
            MustThrow(transaction.RequirePagePredecessor);
            MustThrow(() => transaction.Rollback(Backup, true));
            Require(Equal(store.Read(Root), Bytes(ThirdPage)) && Equal(store.Read(Config), permitted),
                "A page edit after security activation must retain both the administrator page and successor security until manual recovery.");
        }
        {
            var store = CreateStore(); store.Files[WebsitePreviewCspPolicyService.RemotePagePath] = Bytes(OldPage);
            var transaction = new WebsiteCspDeployment(store, WebsitePreviewCspPolicyService.RemotePagePath, Bytes(NextPage), true, new HttpsProbe(store).Verify);
            transaction.Stage(Backup); transaction.Activate();
            var scoped = store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath)!;
            var changedParent = Bytes(Text(store.Read(Config)!).Replace("</configuration>", "<!--parent-admin-edit--></configuration>", StringComparison.Ordinal));
            store.Write(Config, changedParent);
            MustThrow(transaction.RequirePagePredecessor);
            MustThrow(() => transaction.Rollback(Backup, true));
            Require(Equal(store.Read(Config), changedParent) && Equal(store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath), scoped),
                "A parent configuration edit must prevent stale scoped rollback and preserve both current configurations.");
        }
    }

    private static void RestorePageContract()
    {
        foreach (var failure in new[] { "none", "concurrent-before", "concurrent-during", "stale-backup" })
        {
            var store = CreateStore();
            var transaction = new WebsiteCspDeployment(store, Root, Bytes(NextPage), false, new HttpsProbe(store).Verify);
            transaction.Stage(Backup); transaction.Activate(); store.Write(Root, Bytes(NextPage));
            var permitted = store.Read(Config)!;
            if (failure == "concurrent-before") store.Write(Root, Bytes(ThirdPage));
            if (failure == "concurrent-during") store.BeforeWrite = path =>
            {
                if (path.EndsWith("/security/rollback-page.html", StringComparison.Ordinal)) store.Files[Root] = Bytes(ThirdPage);
            };
            if (failure == "stale-backup") store.Files[Backup + "/security/previous-page.html"] = Bytes("corrupted predecessor");
            if (failure == "none")
            {
                transaction.RestorePage(Backup);
                Require(Equal(store.Read(Root), Bytes(OldPage)) &&
                    store.Moves.Any(move => move.Source == Backup + "/security/rollback-page.html" && move.Target == Root),
                    "Page recovery must activate a verified staged predecessor atomically.");
                transaction.Rollback(Backup, true);
            }
            else
            {
                MustThrow(() => transaction.RestorePage(Backup));
                Require(Equal(store.Read(Root), Bytes(failure.StartsWith("concurrent", StringComparison.Ordinal) ? ThirdPage : NextPage)) &&
                    Equal(store.Read(Config), permitted), "Unsafe page recovery must preserve current content/security and refuse stale backup bytes.");
            }
        }
    }

    private static void EmptyScopedPolicyRollback()
    {
        var store = new MemoryStore();
        var empty = Bytes("\uFEFF<?xml version=\"1.0\" encoding=\"utf-8\"?><configuration><!--" + WebsitePreviewCspPolicyService.ManagedMarker + "--></configuration>");
        store.Files[WebsitePreviewCspPolicyService.RemoteConfigurationPath] = empty;
        store.Files[WebsitePreviewCspPolicyService.RemotePagePath] = Bytes(OldPage);
        var http = new HttpsProbe(store);
        var transaction = new WebsiteCspDeployment(store, WebsitePreviewCspPolicyService.RemotePagePath, Bytes(NextPage), true, http.Verify);
        Require(transaction.HasChanges, "Empty managed config BOM change exercises policy-free rollback.");
        transaction.Stage(Backup); transaction.Activate(); store.Write(WebsitePreviewCspPolicyService.RemotePagePath, Bytes(NextPage));
        transaction.VerifyPublished(); transaction.RestorePage(Backup); transaction.Rollback(Backup, true);
        Require(Equal(store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath), empty) && http.RequiredPolicyChecks == 0 &&
            Equal(store.Read(WebsitePreviewCspPolicyService.RemotePagePath), Bytes(OldPage)),
            "A managed empty original config must not falsely require a delivered CSP header during rollback.");
    }

    private static MemoryStore CreateStore()
    {
        var policy = "default-src 'none'; script-src 'self'; style-src 'self'; object-src 'none'";
        var config = "<configuration><system.webServer><httpProtocol><customHeaders><add name='Content-Security-Policy' value=\"" + policy + "\"/></customHeaders></httpProtocol></system.webServer></configuration>";
        var permitted = IisWebsiteCspPolicyService.PrepareHashUpdate(Bytes(config), OldPage).UpdatedBytes;
        var store = new MemoryStore(); store.Files[Config] = permitted; store.Files[Root] = Bytes(OldPage); return store;
    }

    private sealed class MemoryStore : WebsiteCspDeployment.IStore
    {
        public readonly Dictionary<string, byte[]> Files = new(StringComparer.Ordinal);
        public Action<string>? BeforeWrite;
        public Action<string>? AfterWrite;
        public Action<string, string, bool>? OnMove;
        public readonly List<(string Source, string Target)> Moves = new();
        public int Mutations;
        public byte[]? Read(string path) => Files.TryGetValue(path, out var value) ? value.ToArray() : null;
        public void Write(string path, byte[] bytes) { BeforeWrite?.Invoke(path); Files[path] = bytes.ToArray(); Mutations++; AfterWrite?.Invoke(path); }
        public void Move(string source, string target)
        {
            OnMove?.Invoke(source, target, false);
            var bytes = Read(source) ?? throw new InvalidOperationException("Missing staged source.");
            Files[target] = bytes; Files.Remove(source); Mutations++;
            Moves.Add((source, target));
            OnMove?.Invoke(source, target, true);
        }
        public void Delete(string path) { Files.Remove(path); Mutations++; }
    }

    private sealed class HttpsProbe(MemoryStore store)
    {
        public string? DeliveredOverride;
        public bool FailBody;
        public int BodyChecks;
        public int PolicyChecks;
        public int RequiredPolicyChecks;
        public void Verify(string pagePath, byte[] expectedPage, bool requirePolicy, bool checkBody)
        {
            var scoped = pagePath == WebsitePreviewCspPolicyService.RemotePagePath
                ? store.Read(WebsitePreviewCspPolicyService.RemoteConfigurationPath) : null;
            var config = DeliveredOverride ?? Text(scoped ?? store.Read(Config) ?? Bytes("<configuration/>"));
            var relative = scoped is not null ? "/index-test.html" : pagePath;
            var policy = IisWebsiteCspPolicyService.GetEffectivePolicy(config, relative);
            if (requirePolicy && policy is null) throw new InvalidOperationException("Required delivered CSP missing.");
            if (requirePolicy) RequiredPolicyChecks++;
            IisWebsiteCspPolicyService.RequireAllows(config, Text(expectedPage), relative); PolicyChecks++;
            if (checkBody)
            {
                if (FailBody || !Equal(store.Read(pagePath), expectedPage)) throw new InvalidOperationException("Delivered HTTPS body differs.");
                BodyChecks++;
            }
        }
    }

    private static bool Equal(byte[]? left, byte[]? right) => left is null ? right is null : right is not null && left.SequenceEqual(right);
    private static byte[] Bytes(string text) => Encoding.UTF8.GetBytes(text);
    private static string Text(byte[] bytes) => Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    private static void MustThrow(Action action)
    {
        try { action(); }
        catch (InvalidOperationException) { return; }
        throw new InvalidOperationException("Injected failure was not rejected.");
    }
}
