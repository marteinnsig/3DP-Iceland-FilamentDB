using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

public sealed class FlexuralSpecimenResult
{
    public double? EstimatedModulusMPa { get; set; }
    public double? FinalStressMPa { get; set; }
    public double? ActualFinalStrainPercent { get; set; }
    public double? StressAtApprox35PercentMPa { get; set; }
    public double? FlexuralStrengthMPa { get; set; }
    public double? StressAtBreakMPa { get; set; }
    public double? StrainAtBreakPercent { get; set; }
    public double? MaximumMeasuredStressMPa { get; set; }
    public double? MaximumForceN { get; set; }
    public double? DeflectionAtBreakMm { get; set; }
    public double? DeltaForceN { get; set; }
    public double? ForceResolutionRatio { get; set; }
    public double? ReferenceStressMPa { get; set; }
    public double? ReferenceStrainPercent { get; set; }
    public double? DeflectionAtMaximumForceMm { get; set; }
    public double? StrainAtMaximumForcePercent { get; set; }
    public double? ConfirmedPeakStressMPa { get; set; }
    public double? TerminalStressMPa { get; set; }
    public double? TerminalStrainPercent { get; set; }
    public double? TerminalDeflectionMm { get; set; }
    public double? FinalForceN { get; set; }
    public double? FinalForceAtLimitN { get; set; }
    public double? LoadRetentionPercent { get; set; }
    public double? LoadRetentionAtLimitPercent { get; set; }
    public double? PostPeakLoadReductionPercent { get; set; }
    public double? PostPeakLoadReductionAtLimitPercent { get; set; }
    public double? PostPeakDisplacementMm { get; set; }
    public double? PostReferenceStressIncreasePercent { get; set; }
    public bool? SurvivalAtLimit { get; set; }
    public string SurvivalAssessment { get; set; } = "Not attempted";
    public double? ExtendedFlexuralPeakStressMPa { get; set; }
    public List<string> Errors { get; } = [];
    public List<string> Warnings { get; } = [];
}

/// <summary>All display/export paths use this geometry-dependent implementation. Missing is never zero.</summary>
public static class FlexuralCalculationService
{
    public static double NominalReferencePosition(FlexuralMethod method, double? thicknessMm = null, double? spanMm = null) =>
        method.NominalReferenceDisplacementMm ?? TargetDisplacement(method, thicknessMm, spanMm);
    public static double TargetDisplacement(FlexuralMethod method, double? thicknessMm = null, double? spanMm = null)
    {
        var h = thicknessMm ?? method.DefaultThicknessMm;
        var l = spanMm ?? method.SupportSpanMm;
        return Positive(h) && Positive(l) && Positive(method.FinalTargetStrainPercent)
            ? method.FinalTargetStrainPercent / 100 * l * l / (6 * h) : double.NaN;
    }

    private static bool Positive(double value) => double.IsFinite(value) && value > 0;
    private static bool Nonnegative(double? value) => value is double v && double.IsFinite(v) && v >= 0;

    public static double? NominalStressMPa(double? force, double width, double thickness, double span)
    {
        if (!Nonnegative(force) || !Positive(width) || !Positive(thickness) || !Positive(span)) return null;
        var stress = 3 * force!.Value * span / (2 * width * thickness * thickness);
        return double.IsFinite(stress) ? stress : null;
    }

    public static double? NominalStrainPercent(double? displacement, double thickness, double span)
    {
        if (!Nonnegative(displacement) || !Positive(thickness) || !Positive(span)) return null;
        var strain = 6 * thickness * displacement!.Value / (span * span) * 100;
        return double.IsFinite(strain) ? strain : null;
    }

    private static void AddPositionWarnings(FlexuralSpecimenResult result, FlexuralSpecimen specimen, FlexuralMethod method)
    {
        if (specimen.PositionAcceptance is null)
        {
            if (!specimen.PositionsConfirmed)
                result.Warnings.Add("Confirm actual displacement readings; defaults alone are not measured positions.");
            return;
        }
        if (FlexuralPositionAcceptanceService.HasAcceptedNominalPosition(specimen, method))
            result.Warnings.Add("Nominal displacement accepted on force commit; not independently verified measured displacement.");
        if ((specimen.F1.HasValue && !FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "D1", method)) ||
            (specimen.F2.HasValue && !FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "D2", method)) ||
            (specimen.RefF.HasValue && !FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "RefD", method)) ||
            (specimen.StopF.HasValue && !FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, "StopD", method)))
            result.Warnings.Add("A force reading has missing or unaccepted displacement evidence; only applicable metrics are calculated.");
    }

    public static FlexuralSpecimenResult Calculate(FlexuralSpecimen sample, FlexuralMethod method, FlexuralEquipment? equipment = null)
    {
        if (method.MethodVersion == "1.1") return CalculateExtended(sample, method, equipment);
        if (method.MethodVersion != "1.0")
            return new FlexuralSpecimenResult { Errors = { "Unsupported flexural method version; preserve historical data for review." } };
        var r = new FlexuralSpecimenResult();
        if (!string.IsNullOrWhiteSpace(sample.LegacyMigrationReview)) r.Warnings.Add(sample.LegacyMigrationReview);
        equipment = sample.EquipmentOverride ?? equipment;
        var b = sample.ActualWidthMm ?? method.DefaultWidthMm;
        var h = sample.ActualThicknessMm ?? method.DefaultThicknessMm;
        var l = sample.ActualSupportSpanMm ?? method.SupportSpanMm;
        if (!Positive(b) || !Positive(h) || !Positive(l))
        { r.Errors.Add("Width, thickness and support span must be positive finite values."); return r; }
        if (sample.IsExcluded)
        { if (string.IsNullOrWhiteSpace(sample.ExclusionReason)) r.Errors.Add("Excluded specimen requires a reason."); return r; }
        if (sample.Outcome is FlexuralOutcome.NotTested or FlexuralOutcome.NotMeasurable or FlexuralOutcome.Aborted or FlexuralOutcome.Invalid)
            return r;
        bool ForceValid(double? value)
        {
            if (value is null) return false;
            if (!Nonnegative(value)) { r.Errors.Add("Force must be finite and nonnegative."); return false; }
            if (equipment?.MaximumForceN is double capacity && value > capacity)
            { r.Errors.Add("Force exceeds confirmed gauge capacity."); return false; }
            if (equipment?.MinimumUsableForceN is double minimum && value < minimum)
                r.Warnings.Add("Force is below the confirmed usable force range.");
            return true;
        }
        var f1valid = ForceValid(sample.F1);
        var f2valid = ForceValid(sample.F2);
        var endvalid = ForceValid(sample.EndF);
        var maxvalid = ForceValid(sample.MaxF);
        // An accuracy bound, where confirmed, is distinct from the gauge resolution.
        var maximumTolerance = equipment?.ForceAccuracyN is double accuracy && accuracy >= 0 ? accuracy : 0;
        if (maxvalid && new[] { f1valid ? sample.F1 : null, f2valid ? sample.F2 : null, endvalid ? sample.EndF : null }
            .Any(f => f is double value && value > sample.MaxF!.Value + maximumTolerance))
        { maxvalid = false; r.Errors.Add("Maximum force is below a recorded instantaneous force."); }
        double Stress(double force) => NominalStressMPa(force, b, h, l) ?? double.NaN;
        double Strain(double displacement) => NominalStrainPercent(displacement, h, l) ?? double.NaN;
        var fractured = sample.Outcome == FlexuralOutcome.Fractured;
        AddPositionWarnings(r, sample, method);
        if (f1valid && f2valid)
        {
            if (!Nonnegative(sample.D1) || !Nonnegative(sample.D2) || sample.D2 <= sample.D1)
                r.Errors.Add("Modulus requires finite nonnegative D1 and D2 > D1.");
            else if (sample.F2 <= sample.F1)
                r.Errors.Add("Modulus requires F2 > F1.");
            else if (fractured && (!Nonnegative(sample.EndD) || sample.EndD < sample.D2))
                r.Errors.Add("Modulus points must precede fracture.");
            else if ((sample.PeakObserved || sample.Outcome == FlexuralOutcome.PeakObserved) &&
                (!Nonnegative(sample.PeakDisplacementMm) || sample.PeakDisplacementMm < sample.D2))
                r.Errors.Add("Confirm the genuine peak displacement; modulus points must precede the peak.");
            else if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method) && FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D2", method))
            {
                r.DeltaForceN = sample.F2!.Value - sample.F1!.Value;
                r.EstimatedModulusMPa = l * l * l / (4 * b * h * h * h) * r.DeltaForceN / (sample.D2!.Value - sample.D1!.Value);
                if (Math.Abs(sample.D1.Value - method.ModulusTargetD1Mm) > method.ModulusDisplacementToleranceMm ||
                    Math.Abs(sample.D2.Value - method.ModulusTargetD2Mm) > method.ModulusDisplacementToleranceMm)
                    r.Warnings.Add("Actual modulus interval is outside the provisional method tolerance; review required.");
                if (equipment?.ForceResolutionN is double resolution && Positive(resolution))
                {
                    r.ForceResolutionRatio = r.DeltaForceN / resolution;
                    if (r.ForceResolutionRatio < method.LowForceResolutionIncrements)
                        r.Warnings.Add("Low force difference relative to gauge resolution.");
                }
            }
        }
        if (maxvalid)
        {
            r.MaximumForceN = sample.MaxF;
            r.MaximumMeasuredStressMPa = Stress(sample.MaxF!.Value);
            if (fractured || sample.PeakObserved || sample.Outcome == FlexuralOutcome.PeakObserved)
                r.FlexuralStrengthMPa = r.MaximumMeasuredStressMPa;
        }
        if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "EndD", method) && Nonnegative(sample.EndD))
        {
            var strain = Strain(sample.EndD!.Value);
            if (fractured)
            {
                r.DeflectionAtBreakMm = sample.EndD;
                r.StrainAtBreakPercent = strain;
                if (endvalid) r.StressAtBreakMPa = Stress(sample.EndF!.Value);
            }
            else
            {
                r.ActualFinalStrainPercent = strain;
                if (endvalid)
                {
                    r.FinalStressMPa = Stress(sample.EndF!.Value);
                    if (Math.Abs(strain - method.FinalTargetStrainPercent) <= method.FinalStrainTolerancePercent)
                        r.StressAtApprox35PercentMPa = r.FinalStressMPa;
                    else r.Warnings.Add("Non-standard endpoint: retain actual final strain; outside target tolerance.");
                }
            }
        }
        else if (sample.EndD is not null && !Nonnegative(sample.EndD)) r.Errors.Add("End displacement must be finite and nonnegative.");
        if (equipment?.ForceResolutionN is null || equipment.ForceAccuracyN is null)
            r.Warnings.Add("Gauge resolution or accuracy unknown; no numerical uncertainty claim is available.");
        if (sample.DimensionsAreNominal) r.Warnings.Add("Nominal dimensions used; thickness uncertainty affects modulus cubically.");
        foreach (var value in new[] { r.EstimatedModulusMPa, r.FinalStressMPa, r.ActualFinalStrainPercent, r.StressAtApprox35PercentMPa,
            r.FlexuralStrengthMPa, r.StressAtBreakMPa, r.StrainAtBreakPercent, r.MaximumMeasuredStressMPa })
            if (value is double number && !double.IsFinite(number))
                return new FlexuralSpecimenResult { Errors = { "Geometry or measurement magnitude causes a non-finite calculation." } };
        if (sample.Outcome == FlexuralOutcome.CompletedAtTarget)
        {
            r.ReferenceStressMPa = r.FinalStressMPa;
            r.ReferenceStrainPercent = r.ActualFinalStrainPercent;
        }
        return r;
    }

    private static FlexuralSpecimenResult CalculateExtended(FlexuralSpecimen sample, FlexuralMethod method, FlexuralEquipment? equipment)
    {
        var seriesEquipment = equipment;
        sample = FlexuralObservationService.ForCalculation(sample, equipment, method);
        var r = new FlexuralSpecimenResult();
        var newAnalysis = method.ExtendedAnalysisVersion >= 1;
        if (newAnalysis && (sample.F1.HasValue || sample.F2.HasValue || sample.RefF.HasValue || sample.MaxF.HasValue ||
            sample.StopF.HasValue || sample.BreakF.HasValue || sample.BreakD.HasValue ||
            FlexuralObservationService.HasObservedStopPosition(sample, equipment) || sample.TerminationReason != FlexuralTerminationReason.None))
            r.SurvivalAssessment = "Indeterminate";
        if (newAnalysis && sample.IsExcluded) r.SurvivalAssessment = "Excluded";
        equipment = sample.EquipmentOverride ?? equipment;
        var b = sample.ActualWidthMm ?? method.DefaultWidthMm;
        var h = sample.ActualThicknessMm ?? method.DefaultThicknessMm;
        var l = sample.ActualSupportSpanMm ?? method.SupportSpanMm;
        if (!Positive(b) || !Positive(h) || !Positive(l))
        { r.Errors.Add("Width, thickness and support span must be positive finite values."); return r; }
        if (sample.IsExcluded)
        { if (string.IsNullOrWhiteSpace(sample.ExclusionReason)) r.Errors.Add("Excluded specimen requires a reason."); return r; }
        if (sample.Outcome is FlexuralOutcome.NotMeasurable or FlexuralOutcome.Aborted or FlexuralOutcome.Invalid)
            return r;
        double Stress(double force) => NominalStressMPa(force, b, h, l) ?? double.NaN;
        double Strain(double displacement) => NominalStrainPercent(displacement, h, l) ?? double.NaN;
        bool ForceValid(double? force, string name)
        {
            if (force is null) return false;
            if (!Nonnegative(force)) { r.Errors.Add(name + " must be finite and nonnegative."); return false; }
            if (equipment?.MaximumForceN is double capacity && force > capacity)
            { r.Errors.Add(name + " exceeds confirmed gauge capacity."); return false; }
            if (equipment?.MinimumUsableForceN is double minimum && force < minimum)
                r.Warnings.Add(name + " is below the confirmed usable force range.");
            return true;
        }
        bool DisplacementValid(double? displacement, string name, bool positive = false)
        {
            if (displacement is null) return false;
            if (!Nonnegative(displacement) || positive && displacement <= 0)
            { r.Errors.Add(name + (positive ? " must be positive and finite." : " must be finite and nonnegative.")); return false; }
            return true;
        }
        var fractured = sample.Outcome == FlexuralOutcome.Fractured;
        var f1Valid = ForceValid(sample.F1, "F1");
        var f2Valid = ForceValid(sample.F2, "F2");
        var refForceValid = ForceValid(sample.RefF, "Reference force");
        var maxForceValid = ForceValid(sample.MaxF, "Maximum force");
        var breakForceValid = fractured && ForceValid(sample.BreakF, "Pre-fracture force");
        var refDisplacementValid = DisplacementValid(sample.RefD, "Reference displacement");
        var maxDisplacementValid = DisplacementValid(sample.MaxD, "Maximum-force displacement", positive: true);
        var breakDisplacementValid = fractured && DisplacementValid(sample.BreakD, "Fracture displacement", positive: true);
        var stopForceValid = ForceValid(sample.StopF, "Stop force");
        var recordedStopForceValid = stopForceValid;
        var observedStopPosition = FlexuralObservationService.HasObservedStopPosition(sample, equipment);
        var stopDisplacementValid = DisplacementValid(sample.StopD, "Stop displacement", positive: true) && observedStopPosition;
        if ((sample.BreakD.HasValue || sample.BreakF.HasValue) && (observedStopPosition || sample.StopF.HasValue))
        {
            if (fractured && !(newAnalysis && breakDisplacementValid && stopDisplacementValid && sample.StopD < sample.BreakD))
            {
                stopForceValid = stopDisplacementValid = false;
                r.Warnings.Add("Final and fracture readings coexist without an established earlier final position; final results are unavailable until chronology is reviewed.");
            }
            else if (!newAnalysis)
                r.Warnings.Add("Nonfracture stop and fracture readings coexist; review the terminal event.");
        }
        if (stopDisplacementValid && maxDisplacementValid && sample.StopD < sample.MaxD)
        {
            stopDisplacementValid = false;
            r.Warnings.Add("Stop displacement precedes the recorded maximum-force displacement; stop position/strain are unavailable until chronology is reviewed.");
        }
        if (!fractured && (sample.BreakD.HasValue || sample.BreakF.HasValue))
            r.Errors.Add("Fracture measurements require the Fractured outcome; other metrics remain available.");
        if (fractured && breakDisplacementValid && refDisplacementValid && sample.RefD > sample.BreakD)
        {
            refDisplacementValid = refForceValid = false;
            if (sample.RefF.HasValue || sample.PositionAcceptance?.Reference?.Origin == FlexuralPositionOrigin.ManualOverride)
                r.Errors.Add("Reference position was not reached before fracture; reference measurements are unavailable.");
        }
        if (fractured && breakDisplacementValid && maxDisplacementValid && sample.MaxD > sample.BreakD)
        {
            maxDisplacementValid = false;
            r.Errors.Add("Maximum-force displacement cannot exceed fracture displacement; the separately valid maximum force is retained.");
        }
        var tolerance = equipment?.ForceAccuracyN is double accuracy && accuracy >= 0 ? accuracy : 0;
        var observedForces = new[] { f1Valid ? sample.F1 : null, f2Valid ? sample.F2 : null,
                refForceValid ? sample.RefF : null, breakForceValid ? sample.BreakF : null,
                recordedStopForceValid ? sample.StopF : null, maxForceValid ? sample.MaxF : null };
        if (maxForceValid && observedForces
            .Any(value => value is double force && force > sample.MaxF!.Value + tolerance))
        {
            maxForceValid = false;
            r.Errors.Add("Maximum force is below a valid recorded instantaneous force.");
            r.Warnings.Add("Maximum measured stress uses the highest valid observed instantaneous force. The declared maximum is inconsistent; maximum position and genuine-peak classifications are unavailable until reviewed.");
        }
        AddPositionWarnings(r, sample, method);
        var peakConfirmed = FlexuralMaximumEntryService.IsMaximumEstablished(sample, method, equipment);
        if (peakConfirmed && sample.Outcome == FlexuralOutcome.StoppedBeforePeak)
        {
            peakConfirmed = false;
            r.Errors.Add("StoppedBeforePeak cannot also establish a confirmed force peak.");
        }
        if (sample.Outcome == FlexuralOutcome.PeakObserved && !peakConfirmed)
            r.Warnings.Add("Historical PeakObserved outcome does not supply a completed accepted maximum pair or retained historical confirmation.");
        if (!peakConfirmed && maxDisplacementValid && Nonnegative(sample.D2) && sample.MaxD < sample.D2)
            r.Warnings.Add("The maximum-force observation precedes D2; review possible nonlinear behavior before the second modulus point. No genuine peak is inferred.");
        if (f1Valid && f2Valid)
        {
            if (!Nonnegative(sample.D1) || !Nonnegative(sample.D2) || sample.D2 <= sample.D1)
                r.Errors.Add("Modulus requires finite nonnegative D1 and D2 > D1.");
            else if (sample.F2 <= sample.F1)
                r.Errors.Add("Modulus requires F2 > F1.");
            else if (fractured && breakDisplacementValid && sample.BreakD < sample.D2)
                r.Errors.Add("Modulus points must precede fracture.");
            else if (peakConfirmed && maxDisplacementValid && sample.MaxD < sample.D2)
                r.Errors.Add("Modulus points must precede the confirmed force peak; review nonlinear behavior.");
            else if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method) && FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D2", method))
            {
                r.DeltaForceN = sample.F2!.Value - sample.F1!.Value;
                r.EstimatedModulusMPa = l * l * l / (4 * b * h * h * h) * r.DeltaForceN / (sample.D2!.Value - sample.D1!.Value);
                if (Math.Abs(sample.D1.Value - method.ModulusTargetD1Mm) > method.ModulusDisplacementToleranceMm ||
                    Math.Abs(sample.D2.Value - method.ModulusTargetD2Mm) > method.ModulusDisplacementToleranceMm)
                    r.Warnings.Add("Actual modulus interval is outside the provisional method tolerance; review required.");
                if (equipment?.ForceResolutionN is double resolution && Positive(resolution))
                {
                    r.ForceResolutionRatio = r.DeltaForceN / resolution;
                    if (r.ForceResolutionRatio < method.LowForceResolutionIncrements)
                        r.Warnings.Add("Low force difference relative to gauge resolution.");
                }
                if (fractured && !breakDisplacementValid || peakConfirmed && !maxDisplacementValid)
                    r.Warnings.Add("Peak/fracture timing is incomplete; review the modulus measurement interval.");
            }
        }
        if (sample.NonLinearBeforeD2)
            r.Warnings.Add("Operator observed nonlinear behavior before D2; review Estimated Flexural Modulus.");
        var highestObservedForce = observedForces.Where(value => value.HasValue).Select(value => value!.Value).DefaultIfEmpty(double.NaN).Max();
        if (double.IsFinite(highestObservedForce))
        {
            r.MaximumForceN = highestObservedForce;
            r.MaximumMeasuredStressMPa = Stress(highestObservedForce);
            if (peakConfirmed && maxForceValid) r.ConfirmedPeakStressMPa = Stress(sample.MaxF!.Value);
        }
        if (maxForceValid && FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "MaxD", method) && maxDisplacementValid)
        {
            r.DeflectionAtMaximumForceMm = sample.MaxD;
            r.StrainAtMaximumForcePercent = Strain(sample.MaxD!.Value);
            if (r.ConfirmedPeakStressMPa.HasValue)
            {
                r.FlexuralStrengthMPa = r.ConfirmedPeakStressMPa;
                if (r.StrainAtMaximumForcePercent > method.FinalTargetStrainPercent)
                    r.ExtendedFlexuralPeakStressMPa = r.ConfirmedPeakStressMPa;
            }
        }
        else if (r.ConfirmedPeakStressMPa.HasValue)
            r.Warnings.Add("Confirm maximum-force displacement before classifying the peak within or beyond the original reference scope.");
        if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "RefD", method) && refDisplacementValid)
        {
            r.ReferenceStrainPercent = Strain(sample.RefD!.Value);
            if (refForceValid)
            {
                r.ReferenceStressMPa = Stress(sample.RefF!.Value);
                if (Math.Abs(r.ReferenceStrainPercent.Value - 3.5) <= method.FinalStrainTolerancePercent)
                    r.StressAtApprox35PercentMPa = r.ReferenceStressMPa;
                else r.Warnings.Add("Reference reading is outside approximate 3.5% strain tolerance; retain actual reference strain.");
            }
        }
        if (fractured)
        {
            if (breakForceValid) r.StressAtBreakMPa = Stress(sample.BreakF!.Value);
            if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "BreakD", method) && breakDisplacementValid)
            {
                r.DeflectionAtBreakMm = sample.BreakD;
                r.StrainAtBreakPercent = Strain(sample.BreakD!.Value);
            }
        }
        if (!fractured || newAnalysis)
        {
            if (stopForceValid) r.TerminalStressMPa = Stress(sample.StopF!.Value);
            if (FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "StopD", method) && stopDisplacementValid)
            {
                r.TerminalDeflectionMm = sample.StopD;
                r.TerminalStrainPercent = Strain(sample.StopD!.Value);
            }
        }
        var recordedDisplacements = new[] { sample.D1, sample.D2, refDisplacementValid ? sample.RefD : null,
            maxDisplacementValid ? sample.MaxD : null, breakDisplacementValid ? sample.BreakD : null,
            stopDisplacementValid ? sample.StopD : null }
            .Where(value => value.HasValue && double.IsFinite(value.Value)).Select(value => value!.Value).ToArray();
        if (recordedDisplacements.Any(d => d > TargetDisplacement(method, h, l)))
        {
            r.Warnings.Add("Extended stress and strain are nominal engineering beam-theory values; large-deflection accuracy is limited. No unverified correction is applied.");
            if (method.MaxExtendedDisplacementMm is null)
                r.Warnings.Add("Maximum permitted extended displacement is unknown; operator must confirm equipment/fixture limits.");
        }
        if (method.MaxExtendedDisplacementMm is double limit && recordedDisplacements.Any(d => d > limit))
            r.Warnings.Add("Recorded displacement exceeds the operator-confirmed method limit; review required. Values are retained without truncation.");
        if (equipment?.ForceResolutionN is null || equipment.ForceAccuracyN is null)
            r.Warnings.Add("Gauge resolution or accuracy unknown; no numerical uncertainty claim is available.");
        if (sample.DimensionsAreNominal) r.Warnings.Add("Nominal dimensions used; thickness uncertainty affects modulus cubically.");
        if (newAnalysis) AddPostPeakAnalysis(r, sample, method, seriesEquipment, stopForceValid);
        foreach (var value in new[] { r.EstimatedModulusMPa, r.ReferenceStressMPa, r.ReferenceStrainPercent,
            r.StressAtApprox35PercentMPa, r.MaximumMeasuredStressMPa, r.DeflectionAtMaximumForceMm,
            r.StrainAtMaximumForcePercent, r.ConfirmedPeakStressMPa, r.ExtendedFlexuralPeakStressMPa,
            r.FlexuralStrengthMPa, r.StressAtBreakMPa, r.StrainAtBreakPercent,
            r.TerminalStressMPa, r.TerminalStrainPercent, r.TerminalDeflectionMm })
            if (value is double number && !double.IsFinite(number))
                return new FlexuralSpecimenResult { Errors = { "Geometry or measurement magnitude causes a non-finite calculation." } };
        return r;
    }

    private static void AddPostPeakAnalysis(FlexuralSpecimenResult r, FlexuralSpecimen sample, FlexuralMethod method,
        FlexuralEquipment? seriesEquipment, bool finalForceValid)
    {
        if (finalForceValid) r.FinalForceN = sample.StopF;
        var unsafeReason = sample.TerminationReason != FlexuralTerminationReason.None;
        var comparable = !string.IsNullOrWhiteSpace(method.FixtureVersion) && !string.IsNullOrWhiteSpace(seriesEquipment?.FixtureIdentifier) &&
            (sample.ActualSupportSpanMm is null || sample.ActualSupportSpanMm == method.SupportSpanMm) &&
            (sample.EquipmentOverride is null || seriesEquipment is not null &&
                sample.EquipmentOverride.EquipmentID == seriesEquipment.EquipmentID && sample.EquipmentOverride.Version == seriesEquipment.Version &&
                sample.EquipmentOverride.FixtureIdentifier == seriesEquipment.FixtureIdentifier &&
                sample.EquipmentOverride.LoadingNoseRadiusMm == seriesEquipment.LoadingNoseRadiusMm &&
                sample.EquipmentOverride.SupportRollerRadiusMm == seriesEquipment.SupportRollerRadiusMm);
        if (!comparable && r.SurvivalAssessment != "Not attempted")
            r.Warnings.Add("Fixed-limit comparison is unavailable: fixture/version metadata is unknown or the specimen fixture/support span differs from the configured setup.");
        var finalPair = r.FinalForceN.HasValue && r.TerminalDeflectionMm.HasValue;
        var observedAtLimit = FlexuralObservationService.IsAtLimit(r.TerminalDeflectionMm, method);
        var qualifiedLimitCompletion = observedAtLimit && (sample.Outcome == FlexuralOutcome.DisplacementLimitReached ||
            sample.Outcome == FlexuralOutcome.Fractured && method.MaxExtendedDisplacementMm is double configuredLimit &&
            method.EndpointToleranceMm is double endpointTolerance && r.DeflectionAtBreakMm is double laterBreak &&
            laterBreak > configuredLimit + endpointTolerance && r.TerminalDeflectionMm < laterBreak);
        if (!unsafeReason && comparable && qualifiedLimitCompletion && finalPair) r.FinalForceAtLimitN = r.FinalForceN;
        if (!unsafeReason && r.FlexuralStrengthMPa.HasValue && r.DeflectionAtMaximumForceMm is double knownPeakPosition &&
            r.TerminalDeflectionMm is double knownFinalPosition && knownFinalPosition >= knownPeakPosition)
            r.PostPeakDisplacementMm = knownFinalPosition - knownPeakPosition;
        if (!unsafeReason && r.FlexuralStrengthMPa.HasValue && sample.MaxF is double maximum && maximum > 0 &&
            r.DeflectionAtMaximumForceMm is double peakPosition && finalPair && r.TerminalDeflectionMm >= peakPosition && r.FinalForceN <= maximum)
        {
            var retention = r.FinalForceN!.Value / maximum * 100;
            if (double.IsFinite(retention))
            {
                r.LoadRetentionPercent = retention;
                r.PostPeakLoadReductionPercent = 100 - retention;
                if (comparable && qualifiedLimitCompletion)
                {
                    r.LoadRetentionAtLimitPercent = retention;
                    r.PostPeakLoadReductionAtLimitPercent = 100 - retention;
                }
            }
        }
        if (r.ExtendedFlexuralPeakStressMPa is double peakStress && r.ReferenceStressMPa is double referenceStress && referenceStress > 0 &&
            r.ReferenceStrainPercent is double referenceStrain && Math.Abs(referenceStrain - 3.5) <= method.FinalStrainTolerancePercent &&
            r.DeflectionAtMaximumForceMm >= sample.RefD)
        {
            var increase = (peakStress / referenceStress - 1) * 100;
            if (double.IsFinite(increase)) r.PostReferenceStressIncreasePercent = increase;
        }
        if (r.SurvivalAssessment == "Not attempted") return;
        if (unsafeReason || !comparable) { r.SurvivalAssessment = "Indeterminate"; return; }
        if (method.MaxExtendedDisplacementMm is not double limit || !double.IsFinite(limit) || limit <= 0 ||
            method.EndpointToleranceMm is not double tolerance || !double.IsFinite(tolerance) || tolerance < 0) return;
        if (r.DeflectionAtBreakMm is double fracturePosition && fracturePosition <= limit + tolerance)
        { r.SurvivalAtLimit = false; r.SurvivalAssessment = "Fractured at or before limit"; }
        else if (qualifiedLimitCompletion)
        { r.SurvivalAtLimit = true; r.SurvivalAssessment = "Survived limit"; }
        else r.SurvivalAssessment = "Indeterminate";
    }
}
