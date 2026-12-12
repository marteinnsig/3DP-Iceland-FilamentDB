using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

/// <summary>
/// Current Max D/F entry declares the maximum of a completed test. The retired
/// checkbox remains a fallback only for untouched supported historical records.
/// </summary>
public static class FlexuralMaximumEntryService
{
    public const int CurrentVersion = 1;

    /// <summary>Call after committing position provenance and before deriving the outcome.</summary>
    public static void ApplyCommittedEdit(FlexuralSpecimen specimen, FlexuralMethod method, string property,
        FlexuralEquipment? equipment = null)
    {
        if (method.MethodVersion != "1.1" || property is not ("MaxD" or "MaxF")) return;
        // Retain the marker on clearing/invalidating a pair: an old true checkbox
        // must never resurrect a maximum after the current owner clears it.
        specimen.CompletedMaximumEntryVersion = CurrentVersion;
        // A new explicitly committed complete maximum supersedes this historical
        // stop declaration. Loading old data or editing another field never does.
        if (specimen.Outcome == FlexuralOutcome.StoppedBeforePeak && HasAcceptedPair(specimen, method, equipment))
            specimen.Outcome = FlexuralOutcome.InProgress;
    }

    public static bool IsMaximumEstablished(FlexuralSpecimen specimen, FlexuralMethod method,
        FlexuralEquipment? equipment = null)
    {
        if (method.MethodVersion != "1.1") return false;
        // This is the sole supported old-checkbox consumer outside persistence.
        if (specimen.CompletedMaximumEntryVersion is null) return specimen.PeakConfirmed;
        return specimen.CompletedMaximumEntryVersion == CurrentVersion &&
            specimen.Outcome != FlexuralOutcome.StoppedBeforePeak && HasAcceptedPair(specimen, method, equipment);
    }

    private static bool HasAcceptedPair(FlexuralSpecimen specimen, FlexuralMethod method, FlexuralEquipment? equipment)
    {
        if (specimen.IsExcluded || specimen.Outcome is FlexuralOutcome.NotMeasurable or FlexuralOutcome.Aborted or FlexuralOutcome.Invalid)
            return false;
        equipment = specimen.EquipmentOverride ?? equipment;
        bool Force(double? value) => value is double force && double.IsFinite(force) && force >= 0 &&
            (equipment?.MaximumForceN is not double capacity || force <= capacity);
        if (!Force(specimen.MaxF) || specimen.MaxD is not double displacement || !double.IsFinite(displacement) || displacement <= 0 ||
            !FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "MaxD", method)) return false;
        if (specimen.BreakD is double fracture && double.IsFinite(fracture) && fracture > 0 && displacement > fracture)
            return false;
        var tolerance = equipment?.ForceAccuracyN is double accuracy && double.IsFinite(accuracy) && accuracy >= 0 ? accuracy : 0;
        return !new[] { specimen.F1, specimen.F2, specimen.RefF, specimen.StopF, specimen.BreakF }
            .Any(force => Force(force) && force!.Value > specimen.MaxF!.Value + tolerance);
    }
}
