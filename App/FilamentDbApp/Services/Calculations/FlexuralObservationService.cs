using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

/// <summary>Extended readings establish observed progress; a current completed maximum requires its accepted numeric pair.</summary>
public static class FlexuralObservationService
{
    public static FlexuralOutcome InferOutcome(FlexuralSpecimen specimen, FlexuralEquipment? equipment = null, FlexuralMethod? method = null)
    {
        // Explicit rejection/exclusion and stop observations remain authoritative.
        // A valid later fracture reading can supersede a stop, but not invalid/excluded evidence.
        if (specimen.IsExcluded || specimen.Outcome is FlexuralOutcome.NotMeasurable or FlexuralOutcome.Aborted or FlexuralOutcome.Invalid)
            return specimen.Outcome;
        equipment = specimen.EquipmentOverride ?? equipment;
        bool Force(double? value) => value is double number && double.IsFinite(number) && number >= 0 &&
            (equipment?.MaximumForceN is not double capacity || number <= capacity);
        bool Position(double? value) => value is double number && double.IsFinite(number) && number > 0;
        var recordedStopPosition = HasObservedStopPosition(specimen, equipment);
        if (Position(specimen.BreakD) || Force(specimen.BreakF)) return FlexuralOutcome.Fractured;
        if (method?.ExtendedAnalysisVersion >= 1)
        {
            if (specimen.TerminationReason != FlexuralTerminationReason.None)
                return specimen.TerminationReason switch
                {
                    FlexuralTerminationReason.SupportLossRisk => FlexuralOutcome.SupportLossRisk,
                    FlexuralTerminationReason.EquipmentLimitReached => FlexuralOutcome.EquipmentLimitReached,
                    FlexuralTerminationReason.FixtureDeformation => FlexuralOutcome.FixtureDeformation,
                    FlexuralTerminationReason.OperatorAborted => FlexuralOutcome.OperatorAborted,
                    _ => FlexuralOutcome.Invalid
                };
            var acceptedManualPosition = specimen.PositionAcceptance?.Stop?.Origin == FlexuralPositionOrigin.ManualOverride &&
                FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "StopD", method);
            if (Position(specimen.StopD) && (Force(specimen.StopF) || acceptedManualPosition) && IsAtLimit(specimen.StopD, method))
                return FlexuralOutcome.DisplacementLimitReached;
        }
        if (Position(specimen.StopD) && Force(specimen.StopF)) return FlexuralOutcome.CompletedAtStop;
        if (specimen.Outcome is FlexuralOutcome.StoppedBeforePeak or FlexuralOutcome.EquipmentLimit or FlexuralOutcome.FixtureLimit)
            return specimen.Outcome;
        if (specimen.CompletedMaximumEntryVersion == FlexuralMaximumEntryService.CurrentVersion &&
            method is not null && FlexuralMaximumEntryService.IsMaximumEstablished(specimen, method, equipment))
            return FlexuralOutcome.PeakObserved;
        if (recordedStopPosition || Force(specimen.StopF)) return FlexuralOutcome.InProgress;
        if (Force(specimen.F1) && Force(specimen.F2) && Force(specimen.RefF)) return FlexuralOutcome.CompletedAtReference;
        if (new[] { specimen.F1, specimen.F2, specimen.RefF, specimen.MaxF, specimen.StopF }.Any(Force) || Position(specimen.MaxD) || recordedStopPosition)
            return FlexuralOutcome.InProgress;
        return FlexuralOutcome.NotTested;
    }

    public static void ApplyCommittedReadings(FlexuralSpecimen specimen, FlexuralEquipment? equipment = null, FlexuralMethod? method = null) =>
        specimen.Outcome = InferOutcome(specimen, equipment, method);

    public static bool IsAtLimit(double? displacement, FlexuralMethod method) =>
        method.ExtendedAnalysisVersion >= 1 && method.MaxExtendedDisplacementMm is double limit && double.IsFinite(limit) && limit > 0 &&
        method.EndpointToleranceMm is double tolerance && double.IsFinite(tolerance) && tolerance >= 0 &&
        displacement is double position && double.IsFinite(position) &&
        Math.Abs(position - limit) <= tolerance + 1e-12 * Math.Max(1, Math.Abs(limit));

    public static bool HasObservedStopPosition(FlexuralSpecimen specimen, FlexuralEquipment? equipment = null)
    {
        if (specimen.StopD is not double position || !double.IsFinite(position) || position <= 0) return false;
        if (specimen.PositionAcceptance?.Stop?.Origin != FlexuralPositionOrigin.NominalDefault) return true;
        equipment = specimen.EquipmentOverride ?? equipment;
        var validForce = specimen.StopF is double force && double.IsFinite(force) && force >= 0 &&
            (equipment?.MaximumForceN is not double capacity || force <= capacity);
        return validForce || FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "StopD");
    }

    public static string DisplayStatus(FlexuralSpecimen specimen, FlexuralEquipment? equipment = null, FlexuralMethod? method = null) =>
        InferOutcome(specimen, equipment, method) switch
        {
            FlexuralOutcome.CompletedAtReference => "Tested",
            FlexuralOutcome.CompletedAtStop => "Completed",
            FlexuralOutcome.PeakObserved => "Completed",
            FlexuralOutcome.InProgress => "In progress",
            FlexuralOutcome.NotTested => "Not tested",
            var outcome => outcome.ToString()
        };

    internal static FlexuralSpecimen ForCalculation(FlexuralSpecimen specimen, FlexuralEquipment? equipment, FlexuralMethod? method = null)
    {
        var outcome = InferOutcome(specimen, equipment, method);
        if (outcome == specimen.Outcome) return specimen;
        return specimen.WithOutcomeForCalculation(outcome);
    }
}
