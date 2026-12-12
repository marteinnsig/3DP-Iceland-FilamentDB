using System.Text.Json.Serialization;

namespace FilamentDbApp.Models;

// Persisted numeric values 0–7 are the original v1.0 contract. Append; never reorder.
public enum FlexuralOutcome { NotTested = 0, CompletedAtTarget = 1, Fractured = 2, PeakObserved = 3,
    EquipmentLimit = 4, NotMeasurable = 5, Aborted = 6, Invalid = 7,
    CompletedAtReference = 8, StoppedBeforePeak = 9, FixtureLimit = 10, InProgress = 11, CompletedAtStop = 12,
    DisplacementLimitReached = 13, SupportLossRisk = 14, EquipmentLimitReached = 15, FixtureDeformation = 16, OperatorAborted = 17 }

public enum FlexuralTerminationReason { None = 0, SupportLossRisk = 1, EquipmentLimitReached = 2, FixtureDeformation = 3, OperatorAborted = 4 }

/// <summary>Versioned immutable inputs; never replace a used method with a changed configuration.</summary>
public sealed record FlexuralMethod
{
    public string MethodID { get; init; } = "3DPI-FLEX-001:1.0";
    public string MethodCode { get; init; } = "3DPI-FLEX-001";
    public string MethodVersion { get; init; } = "1.0";
    public string MethodName { get; init; } = "3DPIceland Labs – Manual Three-Point Flexural Test";
    public string MethodStatus { get; init; } = "Provisional – repeatability validation pending";
    public string ReferenceStandard { get; init; } = "ISO 178 based – Modified manual flexural modulus measurement";
    public double SpecimenLengthMm { get; init; } = 80;
    public double DefaultWidthMm { get; init; } = 10;
    public double DefaultThicknessMm { get; init; } = 4;
    public double SupportSpanMm { get; init; } = 64;
    public double TargetSpeedMmPerMin { get; init; } = 2;
    public double ModulusTargetD1Mm { get; init; } = 0.5;
    public double ModulusTargetD2Mm { get; init; } = 1.5;
    public double FinalTargetStrainPercent { get; init; } = 3.5;
    // Configured worksheet reference position; never changes the 3.5% result criterion.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? NominalReferenceDisplacementMm { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? NominalStopDisplacementMm { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ExtendedAnalysisVersion { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? EndpointToleranceMm { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FixtureVersion { get; init; }
    public double ModulusDisplacementToleranceMm { get; init; } = 0.05;
    public double FinalStrainTolerancePercent { get; init; } = 0.05;
    public double LowForceResolutionIncrements { get; init; } = 20;
    public double GoodCvThresholdPercent { get; init; } = 5;
    public double HighCvThresholdPercent { get; init; } = 10;
    public int DefaultSpecimenCount { get; init; } = 5;
    public string MethodologyText { get; init; } = "Manual rate; modified interval; no compliance correction. Not ISO 178 certified. Provisional warning tolerances require operator confirmation.";
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxExtendedDisplacementMm { get; init; }
    public static FlexuralMethod Default { get; } = new();
    public static FlexuralMethod Extended { get; } = new()
    {
        MethodID = "3DPI-FLEX-001:1.1", MethodVersion = "1.1",
        MethodologyText = "Extended manual loading with independent reference, maximum-force and fracture readings. Nominal engineering values; large-deflection beam-theory limitations. Not fully ISO 178 compliant. Extended displacement limit remains unknown until confirmed by the operator; repeatability validation pending."
    };
}

public sealed record FlexuralEquipment
{
    public string EquipmentID { get; init; } = "SAUTER-KERN-TVL:1";
    public string Version { get; init; } = "1";
    public string Stand { get; init; } = "SAUTER/KERN TVL manual force test stand";
    public string? GaugeManufacturer { get; init; }
    public string? GaugeModel { get; init; }
    public string? GaugeSerialNumber { get; init; }
    public double? MaximumForceN { get; init; }
    public double? ForceResolutionN { get; init; }
    public double? ForceAccuracyN { get; init; }
    public double? MinimumUsableForceN { get; init; }
    public double? DisplacementResolutionMm { get; init; }
    public double? DisplacementAccuracyMm { get; init; }
    public string? CalibrationDate { get; init; }
    public string? FixtureIdentifier { get; init; }
    public double? LoadingNoseRadiusMm { get; init; }
    public double? SupportRollerRadiusMm { get; init; }
}

public sealed class FlexuralSpecimen
{
    public string SpecimenID { get; set; } = Guid.NewGuid().ToString("N");
    public int SpecimenNumber { get; set; }
    public double? ActualWidthMm { get; set; }
    public double? ActualThicknessMm { get; set; }
    public double? ActualSupportSpanMm { get; set; }
    public double? D1 { get; set; } = 0.5;
    public double? F1 { get; set; }
    public double? D2 { get; set; } = 1.5;
    public double? F2 { get; set; }
    public double? EndD { get; set; } = 5.973333333333333;
    public double? EndF { get; set; }
    public double? MaxF { get; set; }
    public double? RefD { get; set; }
    public double? RefF { get; set; }
    public double? MaxD { get; set; }
    // Supported historical SQLite/JSON evidence only. The current editor records
    // a completed maximum through numeric Max D/F commits, never this checkbox.
    public bool PeakConfirmed { get; set; }
    // Null retains untouched historical confirmation semantics. Stored in the
    // existing specimen MetadataJson; no raw reading is inferred on load.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CompletedMaximumEntryVersion { get; set; }
    public double? BreakD { get; set; }
    public double? BreakF { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StopD { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StopF { get; set; }
    public string LegacyMigrationReview { get; set; } = "";
    public bool NonLinearBeforeD2 { get; set; }
    public FlexuralOutcome Outcome { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public FlexuralTerminationReason TerminationReason { get; set; }
    public bool PeakObserved { get; set; }
    public double? PeakDisplacementMm { get; set; }
    public bool PositionsConfirmed { get; set; }
    // Null preserves the historical manual confirmation contract. New UI records own
    // per-reading evidence; never infer provenance for untouched historical values.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FlexuralPositionAcceptance? PositionAcceptance { get; set; }
    public bool DimensionsAreNominal { get; set; } = true;
    public bool IsExcluded { get; set; }
    public string ExclusionReason { get; set; } = "";
    public string QualityFlags { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Operator { get; set; } = "";
    public FlexuralEquipment? EquipmentOverride { get; set; }
    public List<FlexuralMeasurementPoint> DevelopmentPoints { get; set; } = [];

    // Calculation changes only the scalar outcome; referenced raw evidence remains read-only.
    internal FlexuralSpecimen WithOutcomeForCalculation(FlexuralOutcome outcome)
    {
        var copy = (FlexuralSpecimen)MemberwiseClone();
        copy.Outcome = outcome;
        return copy;
    }
}

public enum FlexuralPositionOrigin { NominalDefault = 0, ManualOverride = 1 }
public enum FlexuralPositionAcceptanceState { Unperformed = 0, Accepted = 1, Missing = 2, NotApplicable = 3 }

public sealed class FlexuralPositionEvidence
{
    public FlexuralPositionOrigin Origin { get; set; }
    public FlexuralPositionAcceptanceState State { get; set; }
    public double? AcceptedDisplacementMm { get; set; }
    public double? AcceptedForceN { get; set; }
    public string GeometrySignature { get; set; } = "";
    public string OverrideSignature { get; set; } = "";
}

public sealed class FlexuralPositionAcceptance
{
    public int Version { get; set; } = 1;
    public FlexuralPositionEvidence? D1 { get; set; }
    public FlexuralPositionEvidence? D2 { get; set; }
    public FlexuralPositionEvidence? Reference { get; set; }
    public FlexuralPositionEvidence? Maximum { get; set; }
    public FlexuralPositionEvidence? Break { get; set; }
    public FlexuralPositionEvidence? End { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FlexuralPositionEvidence? Stop { get; set; }
}

public sealed class FlexuralMeasurementPoint
{
    public int PointNumber { get; set; }
    public double? TargetDisplacementMm { get; set; }
    public double? ActualDisplacementMm { get; set; }
    public double? ForceN { get; set; }
    public bool IsExcluded { get; set; }
    public string ExclusionReason { get; set; } = "";
}

public sealed class FlexuralTestSeries
{
    public string SeriesID { get; set; } = Guid.NewGuid().ToString("N");
    public string MaterialID { get; set; } = "";
    public FlexuralMethod Method { get; set; } = FlexuralMethod.Default;
    public FlexuralEquipment Equipment { get; set; } = new();
    public string? PrintProfileID { get; set; }
    public string PrintOrientation { get; set; } = "Standard";
    public string PrintingConditions { get; set; } = "";
    public string TestDate { get; set; } = "";
    public string Operator { get; set; } = "";
    public int SpecimenCountPlanned { get; set; } = 5;
    public string SeriesStatus { get; set; } = "Not started";
    public bool IsSelectedForPublication { get; set; }
    public bool PublicationApproved { get; set; }
    public bool IsDevelopment { get; set; }
    public string Notes { get; set; } = "";
    public string CreatedUtc { get; set; } = DateTime.UtcNow.ToString("O");
    public List<FlexuralSpecimen> Specimens { get; set; } = [];
}
