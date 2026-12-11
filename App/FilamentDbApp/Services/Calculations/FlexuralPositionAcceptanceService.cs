using FilamentDbApp.Models;
using System.Globalization;

namespace FilamentDbApp.Services.Calculations;

/// <summary>Records operator commit provenance, separately from unchanged historical PositionsConfirmed.</summary>
public static class FlexuralPositionAcceptanceService
{
    private static readonly string[] Points = ["D1", "D2", "RefD", "MaxD", "StopD", "BreakD", "EndD"];

    public static FlexuralPositionAcceptance CreateNew() => new()
    {
        D1 = new(), D2 = new(), Reference = new(), Maximum = new(), Stop = new(), Break = new(), End = new()
    };

    public static void ApplyCommittedEdit(FlexuralSpecimen specimen, FlexuralMethod method, string property,
        FlexuralEquipment? equipment = null)
    {
        var point = Point(property);
        if (point is null) return;
        var previous = Evidence(specimen, point);
        var displacementEdit = property == point;
        var acceptsNominalStop = point == "StopD" && method.NominalStopDisplacementMm is double nominalStop &&
            specimen.StopD == nominalStop && previous?.Origin != FlexuralPositionOrigin.ManualOverride;
        var forceDoesNotAcceptPosition = point is "MaxD" or "BreakD" || point == "StopD" && !acceptsNominalStop ||
            point == "EndD" && specimen.Outcome == FlexuralOutcome.Fractured;
        if (!displacementEdit && forceDoesNotAcceptPosition && previous is null) return; // Preserve historical position provenance.
        specimen.PositionAcceptance ??= new(); // Other null readings retain legacy fallback.
        var evidence = previous ?? new FlexuralPositionEvidence();
        SetEvidence(specimen.PositionAcceptance, point, evidence);
        var displacement = Displacement(specimen, point);
        var force = Force(specimen, point);
        var applicable = Applicable(specimen, point, method);
        if (displacementEdit) evidence.Origin = FlexuralPositionOrigin.ManualOverride;

        // A force cannot invent a maximum/fracture position. Those positions must
        // have their own explicit commit (or retained historical confirmation).
        if (!displacementEdit && forceDoesNotAcceptPosition)
        {
            if (evidence.State == FlexuralPositionAcceptanceState.Accepted && evidence.AcceptedDisplacementMm == displacement && applicable)
                evidence.AcceptedForceN = ValidForce(force, specimen.EquipmentOverride ?? equipment) ? force : null;
            else if (displacement is null)
                Clear(evidence, FlexuralPositionAcceptanceState.Missing);
            return;
        }

        if (!applicable) { Clear(evidence, FlexuralPositionAcceptanceState.NotApplicable); return; }
        if (!ValidDisplacement(displacement, point, specimen))
        { Clear(evidence, displacement is null ? FlexuralPositionAcceptanceState.Missing : FlexuralPositionAcceptanceState.Unperformed); return; }
        if (displacementEdit)
        {
            Accept(evidence, specimen, method, displacement!.Value,
                ValidForce(force, specimen.EquipmentOverride ?? equipment) ? force : null, FlexuralPositionOrigin.ManualOverride);
            return;
        }
        if (!ValidForce(force, specimen.EquipmentOverride ?? equipment))
        { Clear(evidence, FlexuralPositionAcceptanceState.Unperformed); return; }
        if (previous is null && displacement != NominalDisplacement(point, specimen, method)) evidence.Origin = FlexuralPositionOrigin.ManualOverride;
        Accept(evidence, specimen, method, displacement!.Value, force, evidence.Origin);
    }

    public static bool IsPositionAccepted(FlexuralSpecimen specimen, string property, FlexuralMethod? method = null)
    {
        var point = Point(property);
        if (point is null || !Applicable(specimen, point, method)) return false;
        var displacement = Displacement(specimen, point);
        if (!ValidDisplacement(displacement, point, specimen)) return false;
        var evidence = Evidence(specimen, point);
        if (evidence is null) return point != "StopD" && specimen.PositionsConfirmed;
        if (point == "StopD" && evidence.Origin == FlexuralPositionOrigin.NominalDefault && method is not null &&
            method.NominalStopDisplacementMm != displacement) return false;
        return evidence.State == FlexuralPositionAcceptanceState.Accepted &&
            evidence.AcceptedDisplacementMm == displacement && evidence.OverrideSignature == OverrideSignature(specimen) &&
            (evidence.AcceptedForceN is null || evidence.AcceptedForceN == Force(specimen, point)) &&
            (evidence.Origin != FlexuralPositionOrigin.NominalDefault || evidence.AcceptedForceN.HasValue) &&
            (method is null || evidence.GeometrySignature == GeometrySignature(specimen, method));
    }

    public static string Describe(FlexuralSpecimen specimen, string property, FlexuralMethod? method = null)
    {
        var point = Point(property);
        if (point is null) return "Not a displacement reading";
        var evidence = Evidence(specimen, point);
        var origin = evidence is null ? "historical origin unknown" :
            evidence.Origin == FlexuralPositionOrigin.ManualOverride ? "operator override" : "nominal default";
        if (!Applicable(specimen, point, method)) return "Not applicable; " + origin + " retained";
        if (Displacement(specimen, point) is null) return "Missing displacement; " + origin + " retained";
        if (evidence is null) return point == "StopD" ? "Recorded stop position unaccepted; no historical stop confirmation inferred" : specimen.PositionsConfirmed
            ? "Historical operator confirmation retained; per-reading origin not reconstructed"
            : "Historical position unconfirmed (unchanged)";
        if (IsPositionAccepted(specimen, point, method))
            return evidence.Origin == FlexuralPositionOrigin.ManualOverride
                ? "Operator-entered displacement; not independently verified"
                : "Nominal position accepted on force commit; not independently measured";
        return "Unperformed/unaccepted position; " + origin + " retained";
    }

    public static bool HasAcceptedNominalPosition(FlexuralSpecimen specimen, FlexuralMethod method) =>
        Points.Any(point => Evidence(specimen, point)?.Origin == FlexuralPositionOrigin.NominalDefault && IsPositionAccepted(specimen, point, method));

    public static bool IsUnchangedNominal(FlexuralSpecimen specimen, FlexuralMethod method, string property)
    {
        var point = Point(property);
        return (point is "D1" or "D2" or "RefD") && property == point &&
            Evidence(specimen, point)?.Origin == FlexuralPositionOrigin.NominalDefault &&
            Displacement(specimen, point) == NominalDisplacement(point, specimen, method);
    }

    public static void InvalidateForGeometryChange(FlexuralSpecimen specimen, FlexuralMethod? method = null)
    {
        if (specimen.PositionAcceptance is null) return;
        foreach (var point in Points)
        {
            var evidence = Evidence(specimen, point);
            if (evidence is null || evidence.State != FlexuralPositionAcceptanceState.Accepted) continue;
            if (evidence.Origin == FlexuralPositionOrigin.NominalDefault && (point is "RefD" or "EndD"))
            { Clear(evidence, FlexuralPositionAcceptanceState.Unperformed); continue; }
            // Explicitly recorded positions and fixed D1/D2 positions are not
            // replaced when the operator corrects specimen geometry.
            evidence.OverrideSignature = OverrideSignature(specimen);
            if (method is not null) evidence.GeometrySignature = GeometrySignature(specimen, method);
            else Clear(evidence, FlexuralPositionAcceptanceState.Unperformed);
        }
    }

    public static void Validate(FlexuralSpecimen specimen, FlexuralMethod method)
    {
        if (specimen.PositionAcceptance is null) return;
        if (specimen.PositionAcceptance.Version != 1) throw new InvalidOperationException("Unsupported position acceptance provenance version.");
        foreach (var point in Points)
        {
            var evidence = Evidence(specimen, point);
            if (evidence is null) continue;
            if (!Enum.IsDefined(evidence.Origin) || !Enum.IsDefined(evidence.State))
                throw new InvalidOperationException("Invalid position acceptance provenance.");
            if (evidence.AcceptedForceN is double force && (!double.IsFinite(force) || force < 0))
                throw new InvalidOperationException("Accepted force provenance must be finite and nonnegative.");
            if (evidence.State == FlexuralPositionAcceptanceState.Accepted &&
                (!ValidDisplacement(evidence.AcceptedDisplacementMm, point, specimen) ||
                 point == "StopD" && evidence.Origin == FlexuralPositionOrigin.NominalDefault &&
                    method.NominalStopDisplacementMm != evidence.AcceptedDisplacementMm ||
                 evidence.AcceptedDisplacementMm != Displacement(specimen, point) ||
                 evidence.AcceptedForceN.HasValue && evidence.AcceptedForceN != Force(specimen, point) ||
                 evidence.Origin == FlexuralPositionOrigin.NominalDefault && !evidence.AcceptedForceN.HasValue ||
                 evidence.OverrideSignature != OverrideSignature(specimen) || evidence.GeometrySignature != GeometrySignature(specimen, method)))
                throw new InvalidOperationException("Position acceptance does not match the saved raw displacement/geometry.");
            if (evidence.State != FlexuralPositionAcceptanceState.Accepted && evidence.AcceptedDisplacementMm is not null)
                throw new InvalidOperationException("Unaccepted position provenance must not carry an accepted displacement.");
        }
    }

    private static void Accept(FlexuralPositionEvidence evidence, FlexuralSpecimen specimen, FlexuralMethod method,
        double displacement, double? force, FlexuralPositionOrigin origin)
    {
        evidence.Origin = origin; evidence.State = FlexuralPositionAcceptanceState.Accepted;
        evidence.AcceptedDisplacementMm = displacement; evidence.AcceptedForceN = force;
        evidence.OverrideSignature = OverrideSignature(specimen); evidence.GeometrySignature = GeometrySignature(specimen, method);
    }

    private static void Clear(FlexuralPositionEvidence evidence, FlexuralPositionAcceptanceState state)
    { evidence.State = state; evidence.AcceptedDisplacementMm = null; evidence.AcceptedForceN = null; evidence.GeometrySignature = ""; evidence.OverrideSignature = ""; }

    private static bool ValidForce(double? force, FlexuralEquipment? equipment) => force is double value && double.IsFinite(value) && value >= 0 &&
        (equipment?.MaximumForceN is not double capacity || value <= capacity);
    private static bool ValidDisplacement(double? value, string point, FlexuralSpecimen specimen) => value is double number && double.IsFinite(number) &&
        (point is "MaxD" or "StopD" or "BreakD" ? number > 0 : number >= 0);
    private static bool Applicable(FlexuralSpecimen specimen, string point, FlexuralMethod? method = null)
    {
        if (point == "BreakD") return specimen.Outcome == FlexuralOutcome.Fractured;
        if (point == "StopD" && method?.ExtendedAnalysisVersion == 1 && specimen.Outcome == FlexuralOutcome.Fractured)
            return specimen.BreakD is double knownBreak && double.IsFinite(knownBreak) && knownBreak > 0 && specimen.StopD < knownBreak;
        if (specimen.Outcome == FlexuralOutcome.Fractured && specimen.BreakD is double fracture && double.IsFinite(fracture) && fracture > 0)
        {
            if (point == "RefD" && specimen.RefD > fracture) return false;
            if (point == "MaxD" && specimen.MaxD > fracture) return false;
        }
        return true;
    }
    private static string? Point(string property) => property switch
    { "D1" or "F1" => "D1", "D2" or "F2" => "D2", "RefD" or "RefF" => "RefD", "MaxD" or "MaxF" => "MaxD", "StopD" or "StopF" => "StopD", "BreakD" or "BreakF" => "BreakD", "EndD" or "EndF" => "EndD", _ => null };
    private static double? Displacement(FlexuralSpecimen s, string point) => point switch
    { "D1" => s.D1, "D2" => s.D2, "RefD" => s.RefD, "MaxD" => s.MaxD, "StopD" => s.StopD, "BreakD" => s.BreakD, "EndD" => s.EndD, _ => null };
    private static double? Force(FlexuralSpecimen s, string point) => point switch
    { "D1" => s.F1, "D2" => s.F2, "RefD" => s.RefF, "MaxD" => s.MaxF, "StopD" => s.StopF, "BreakD" => s.BreakF, "EndD" => s.EndF, _ => null };
    private static FlexuralPositionEvidence? Evidence(FlexuralSpecimen s, string point) => point switch
    { "D1" => s.PositionAcceptance?.D1, "D2" => s.PositionAcceptance?.D2, "RefD" => s.PositionAcceptance?.Reference,
        "MaxD" => s.PositionAcceptance?.Maximum, "StopD" => s.PositionAcceptance?.Stop, "BreakD" => s.PositionAcceptance?.Break, "EndD" => s.PositionAcceptance?.End, _ => null };
    private static void SetEvidence(FlexuralPositionAcceptance p, string point, FlexuralPositionEvidence evidence)
    {
        switch (point) { case "D1": p.D1 = evidence; break; case "D2": p.D2 = evidence; break; case "RefD": p.Reference = evidence; break;
            case "MaxD": p.Maximum = evidence; break; case "StopD": p.Stop = evidence; break; case "BreakD": p.Break = evidence; break; case "EndD": p.End = evidence; break; }
    }
    private static string Number(double? value) => value?.ToString("G17", CultureInfo.InvariantCulture) ?? "null";
    private static string OverrideSignature(FlexuralSpecimen s) => string.Join("|", Number(s.ActualWidthMm), Number(s.ActualThicknessMm), Number(s.ActualSupportSpanMm));
    private static string GeometrySignature(FlexuralSpecimen s, FlexuralMethod m) => string.Join("|", m.MethodID,
        Number(s.ActualWidthMm ?? m.DefaultWidthMm), Number(s.ActualThicknessMm ?? m.DefaultThicknessMm), Number(s.ActualSupportSpanMm ?? m.SupportSpanMm));
    private static double? NominalDisplacement(string point, FlexuralSpecimen s, FlexuralMethod m) => point switch
    { "D1" => m.ModulusTargetD1Mm, "D2" => m.ModulusTargetD2Mm,
        "StopD" => m.NominalStopDisplacementMm,
        "RefD" or "EndD" => FlexuralCalculationService.NominalReferencePosition(m, s.ActualThicknessMm, s.ActualSupportSpanMm), _ => null };
}
