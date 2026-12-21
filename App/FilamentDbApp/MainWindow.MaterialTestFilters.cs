using FilamentDbApp.Controls;
using FilamentDbApp.Models;
using System.Windows.Threading;

namespace FilamentDbApp;

public partial class MainWindow
{
    // The order follows the read-only In … columns. Overall completion has its own rules.
    private sealed record MaterialTestFlag(string Name, Func<NativeMaterialRow, string> Read)
    {
        public MaterialFacetSelection Tested { get; } = new(Name.ToLowerInvariant(), $"{Name} – Tested");
        public MaterialFacetSelection Missing { get; } = new($"missing-{Name.ToLowerInvariant()}", $"{Name} – Not tested");
    }

    private static readonly MaterialTestFlag[] MaterialTestFlags =
    [
        new("Tensile", row => row.InTensile),
        new("Impact", row => row.InImpact),
        new("Stiffness", row => row.InStiffness),
        new("Heat", row => row.InHeat),
        new("Flexible", row => row.InFlexible),
        new("Izod", row => row.InIzod),
        new("Charpy", row => row.InCharpy),
        new("Torsion", row => row.InTorsion),
        new("Flexural", row => row.InFlexural),
        new("Shrinkage", row => row.InShrinkage)
    ];

    private static readonly MaterialFacetSelection[] MaterialTestChoices =
    [
        new("tested", "Tested"),
        new("not-tested", "Not tested"),
        .. MaterialTestFlags.SelectMany(flag => new[] { flag.Tested, flag.Missing })
    ];

    private static HashSet<string> MaterialTestStatusKeys(NativeMaterialRow row)
    {
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            string.Equals(row.TestedStatus, "Not tested", StringComparison.OrdinalIgnoreCase)
                ? "not-tested" : "tested"
        };
        foreach (var flag in MaterialTestFlags)
        {
            keys.Add(NormalizeNativeYesNo(flag.Read(row)) == "Yes" ? flag.Tested.Key : flag.Missing.Key);
        }
        return keys;
    }

    private static IReadOnlyList<MaterialFacetOption> BuildTestStatusOptions(
        IEnumerable<MaterialFilterCandidate> candidates, HashSet<string> eligibleIds)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in candidates.Where(row => !string.IsNullOrWhiteSpace(row.MaterialId) && eligibleIds.Contains(row.MaterialId.Trim()))
                     .DistinctBy(row => row.MaterialId.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            foreach (var key in row.TestStatusKeys ?? throw new InvalidOperationException("Missing test status keys."))
                counts[key] = counts.GetValueOrDefault(key) + 1;
        }
        return MaterialTestChoices.Select(choice =>
            new MaterialFacetOption(choice.Key, choice.Label, counts.GetValueOrDefault(choice.Key), false)).ToList();
    }

    private bool _testStatusRefreshQueued;

    private void QueueMaterialTestFilterRefresh()
    {
        if (_testStatusRefreshQueued || !IsLoaded) return;
        _testStatusRefreshQueued = true;
        // Let the measurement editor finish committing and navigating before membership changes.
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
        {
            _testStatusRefreshQueued = false;
            if (!IsLoaded) return;
            PopulateNativeMaterialFacetFilters();
            if (_materialFilterState.TestStatuses.Count == 0) return;
            ApplyNativeMaterialFilters(preserveViewport: true);
            ApplyNativeMeasurementFilters();
            QueueNativeMaterialDependentIntelligenceRefresh();
        }));
    }
}
