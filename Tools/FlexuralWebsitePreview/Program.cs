using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Website;
using Microsoft.Data.Sqlite;
using IOPath = System.IO.Path;
using IOFile = System.IO.File;
using IODirectory = System.IO.Directory;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 1 && args[0] == "--verify")
            {
                var errors = FlexuralWebsitePresentationVerification.Failures()
                    .Concat(FlexuralWebsitePublicationVerification.Failures())
                    .Concat(MaterialTestCoverageVerification.Failures()).ToList();
                if (!WebsitePortalSectionRefreshService.VerifyContract()) errors.Add("Reused portal coverage refresh failed.");
                if (!FilamentSelectorWebsiteService.VerifyContract()) errors.Add("Filament Selector portal contract failed.");
                if (!ImpactScorePolicyVerification.RunVerification()) errors.Add("Available-weight scoring contract failed.");
                if (!TorsionProjectionService.Verify()) errors.Add("Peak torque scoring contract failed.");
                if (!LegacyImpactRadarVerification.RunVerification()) errors.Add("Legacy impact isolation failed.");
                if (!PendulumPresentationVerification.VerifyContract()) errors.Add("Impact history, radar or report contract failed.");
                if (!TorsionWebsiteVerification.Verify() || !ShrinkageWebsitePresentationService.VerifyContract())
                    errors.Add("Torsion or Shrinkage radar integration failed.");
                if (!FlexuralWebsitePublicArtifactPolicy.Verify()) errors.Add("Public artifact boundary failed.");
                foreach (var error in errors) Console.WriteLine(error);
                Console.WriteLine(errors.Count == 0 ? "Flexural website export/privacy/transforms verification PASS" : "FAIL");
                return errors.Count == 0 ? 0 : 1;
            }
            var source = IOPath.GetFullPath(args[0]);
            var output = IOPath.GetFullPath(args[1]);
            if (!IOPath.GetFileName(source).StartsWith("3DPIceland-Automatic-", StringComparison.Ordinal) || IOPath.GetExtension(source) != ".bak")
                throw new InvalidOperationException("Source must be an existing automatic backup, never the active owner database.");
            var sourceHash = Convert.ToHexString(SHA256.HashData(IOFile.ReadAllBytes(source)));
            var profileId = "flexural-website-" + Guid.NewGuid().ToString("N");
            var root = IOPath.Combine(IOPath.GetTempPath(), "3DPIceland-Automation", profileId);
            string Folder(string name) { var folder = IOPath.Combine(root, name); IODirectory.CreateDirectory(folder); return folder; }
            var database = Folder("database");
            var preferences = Folder("preferences");
            var tempOutput = Folder("output");
            var evidence = Folder("evidence");
            IOFile.Copy(source, IOPath.Combine(database, "filamentdb.sqlite"));
            using (var check = new SqliteConnection($"Data Source={IOPath.Combine(database, "filamentdb.sqlite")};Mode=ReadOnly;Pooling=False"))
            {
                check.Open();
                using var command = check.CreateCommand();
                command.CommandText = "PRAGMA integrity_check";
                if (!string.Equals(command.ExecuteScalar()?.ToString(), "ok", StringComparison.Ordinal)) throw new InvalidOperationException("Backup integrity failed.");
                command.CommandText = "PRAGMA foreign_key_check";
                using (var reader = command.ExecuteReader()) if (reader.Read()) throw new InvalidOperationException("Backup has broken relationships.");
                command.CommandText = "SELECT Value FROM AppMeta WHERE Key='SchemaVersion' LIMIT 1";
                if (Convert.ToInt32(command.ExecuteScalar()) != BuildInfo.CurrentDatabaseSchema) throw new InvalidOperationException("Review source must match the current accepted schema; do not migrate owner data here.");
            }
            var manifest = IOPath.Combine(root, AutomationRuntimeProfile.MarkerFileName);
            IOFile.WriteAllText(manifest, JsonSerializer.Serialize(new AutomationRuntimeProfile
            {
                ProfileId = profileId, Purpose = AutomationRuntimeProfile.VerificationPurpose,
                RootPath = root, DatabaseFolder = database, PreferencesFolder = preferences,
                OutputFolder = tempOutput, EvidenceFolder = evidence,
                ExpectedExecutableSha256 = Convert.ToHexString(SHA256.HashData(IOFile.ReadAllBytes(Environment.ProcessPath!))),
                ProductionAndFtpsBlocked = true, UpdatesBlocked = true
            }));
            AutomationRuntimeProfile.Configure([AutomationRuntimeProfile.ArgumentName, manifest]);
            var app = new App();
            app.InitializeComponent();
            var window = new MainWindow();
            var method = typeof(MainWindow).GetMethod("BuildFlexuralWebsiteReviewPreviewHtml", BindingFlags.NonPublic | BindingFlags.Instance)!;
            var html = (string)method.Invoke(window, null)!;
            if (html.Contains("id=\"flexuralLocalPreviewBanner\"", StringComparison.Ordinal)) throw new InvalidOperationException("Preview warning banner must not be displayed.");
            IODirectory.CreateDirectory(output);
            IOFile.WriteAllText(IOPath.Combine(output, "index-test.html"), html);
            WriteCoverageComparison(window, html, output);
            new WebsiteBrandingAssetService().Stage(output);
            var docs = new DocumentationEngineService();
            IOFile.WriteAllBytes(IOPath.Combine(output, DocumentationEngineService.WhitepaperFileName), docs.RenderPdf(docs.BuildDocument(DateTime.Now)));
            if (sourceHash != Convert.ToHexString(SHA256.HashData(IOFile.ReadAllBytes(source)))) throw new InvalidOperationException("Source backup changed during review.");
            IOFile.WriteAllText(IOPath.Combine(output, "preview-evidence.json"), JsonSerializer.Serialize(new
            {
                Version = BuildInfo.Version, SourceBackup = source, SourceHash = sourceHash, SourceUnchanged = true,
                Manifest = manifest, LocalOnly = true, ApprovalFlagsChanged = false, ProductionPublished = false,
                Html = IOPath.Combine(output, "index-test.html")
            }, new JsonSerializerOptions { WriteIndented = true }));
            window.Close();
            app.Shutdown();
            Console.WriteLine("Local Flexural website review generated from validated backup. Source unchanged; no approval or publication mutation.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }

    private static void WriteCoverageComparison(MainWindow window, string html, string output)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var candidateRows = typeof(MainWindow).GetMethod("GetNativeWebsiteExportCandidateRows", flags)!.Invoke(window, null)!;
        var summaries = (IDictionary<string, MaterialResults>)typeof(MainWindow).GetMethod("BuildVerifiedMaterialSummaryMap", flags)!
            .Invoke(window, [candidateRows])!;
        var marker = Regex.Match(html, @"\bconst\s+DATA\s*=");
        if (!marker.Success) throw new InvalidOperationException("Preview has no DATA payload.");
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(html[(marker.Index + marker.Length)..].TrimStart()));
        using var payload = JsonDocument.ParseValue(ref reader);
        var website = payload.RootElement.GetProperty("tensile").EnumerateArray()
            .ToDictionary(row => row.GetProperty("materialId").GetString()!, StringComparer.OrdinalIgnoreCase);
        var records = new List<(string Id, bool Flexible, string App, string Website)>();
        foreach (var row in (IEnumerable)candidateRows)
        {
            string Text(string property) => row.GetType().GetProperty(property)!.GetValue(row)?.ToString() ?? "";
            var id = Text("MaterialID").Trim();
            if (!website.TryGetValue(id, out var exported)) throw new InvalidOperationException("Preview material missing: " + id);
            var appStatus = Text("TestedStatus");
            var webStatus = exported.GetProperty("testedStatus").GetString()!;
            if (appStatus != webStatus || summaries[id].TestedStatus != appStatus ||
                exported.GetProperty("isFullyTested").GetBoolean() != (appStatus == "Fully tested"))
                throw new InvalidOperationException("App/summary/preview status mismatch: " + id);
            records.Add((id, Text("InFlexible") == "Yes", appStatus, webStatus));
        }
        if (records.Count != website.Count) throw new InvalidOperationException("Preview scope differs from app active scope.");
        var displayed = Regex.Match(html, @"<span>Engineering reports</span><strong>(\d+)</strong><small>complete engineering summaries</small>");
        var full = records.Count(row => row.App == "Fully tested");
        if (!displayed.Success || int.Parse(displayed.Groups[1].Value) != full)
            throw new InvalidOperationException("Displayed manufacturer completion count differs from app.");
        object Counts(bool flexible)
        {
            var group = records.Where(row => row.Flexible == flexible).ToArray();
            return new { Materials = group.Length, AppFullyTested = group.Count(row => row.App == "Fully tested"),
                WebsiteFullyTested = group.Count(row => row.Website == "Fully tested"),
                PartiallyTested = group.Count(row => row.App == "Partially tested"), NotTested = group.Count(row => row.App == "Not tested") };
        }
        IOFile.WriteAllText(IOPath.Combine(output, "coverage-comparison.json"), JsonSerializer.Serialize(new
        {
            Status = "PASS", Version = BuildInfo.Version, ActiveMaterials = records.Count,
            AppAssemblySha256 = Convert.ToHexString(SHA256.HashData(IOFile.ReadAllBytes(typeof(MainWindow).Assembly.Location))),
            AllMaterialStatusesMatch = true, AppFullyTested = full, WebsiteFullyTested = full,
            DisplayedManufacturerCompleteCount = int.Parse(displayed.Groups[1].Value),
            Regular = Counts(false), Flexible = Counts(true),
            FullyTestedMaterials = records.Where(row => row.App == "Fully tested").Select(row => new { MaterialId = row.Id, row.Flexible }).ToArray()
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
