using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Shared endpoint acceptance and independent measured-position examples; no copy workflow.</summary>
public static class FlexuralSharedEndVerification
{
    public static bool Verify() => Failures().Count == 0;
    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool value, string message) { if (!value) failures.Add("Shared End: " + message); }
        var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
        var first = new FlexuralSpecimen { SpecimenNumber = 1, EndD = null, F1 = 5, F2 = 15, StopD = 20,
            PositionsConfirmed = true, PositionAcceptance = new() { Stop = new() } };
        var before = JsonSerializer.Serialize(first);
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(first, "StopD", method) &&
            FlexuralCalculationService.Calculate(first, method).EstimatedModulusMPa == 1024 &&
            FlexuralCalculationService.Calculate(first, method).TerminalStrainPercent is null &&
            JsonSerializer.Serialize(first) == before,
            "unperformed shared stop cannot fabricate endpoint, mutate history or erase valid modulus");
        first.StopF = 10;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(first, method, "StopF");
        Check(FlexuralPositionAcceptanceService.IsPositionAccepted(first, "StopD", method) &&
            first.PositionAcceptance?.Stop?.Origin == FlexuralPositionOrigin.NominalDefault &&
            FlexuralObservationService.InferOutcome(first, null, method) == FlexuralOutcome.DisplacementLimitReached &&
            FlexuralCalculationService.Calculate(first, method).TerminalStressMPa == 6,
            "force-only commit accepts saved 20 mm and computes endpoint");
        first.StopF = null;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(first, method, "StopF");
        Check(first.StopD == 20 && !FlexuralPositionAcceptanceService.IsPositionAccepted(first, "StopD", method) &&
            FlexuralCalculationService.Calculate(first, method).TerminalStrainPercent is null,
            "clearing force retains an unperformed nominal endpoint without a fabricated result");
        var manual = new FlexuralSpecimen { SpecimenNumber = 2, EndD = null, StopD = 18, StopF = 18 };
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(manual, method, "StopD");
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(manual, method, "StopF");
        Check(manual.StopD == 18 && manual.StopF == 18 &&
            manual.PositionAcceptance?.Stop?.Origin == FlexuralPositionOrigin.ManualOverride &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(manual, "StopD", method) &&
            FlexuralCalculationService.Calculate(manual, method).TerminalStressMPa == 10.8,
            "recorded 18 mm manual endpoint is not replaced by the shared 20 mm setting");
        var unknown = new FlexuralSpecimen { SpecimenNumber = 3, StopD = null, StopF = 17, PositionsConfirmed = true };
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(unknown, method, "StopF");
        Check(unknown.StopD is null && unknown.StopF == 17 &&
            !FlexuralPositionAcceptanceService.IsPositionAccepted(unknown, "StopD", method),
            "unknown displacement is not invented for an existing force or global historical confirmation");
        return failures;
    }
}
