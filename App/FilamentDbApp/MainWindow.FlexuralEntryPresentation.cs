using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp;

public partial class MainWindow
{
    private static string FlexuralSummaryFieldHelp(string property) => property switch
    {
        "Modulus" => "Mean of valid two-point Estimated Flexural Modulus results, in MPa.",
        "Strength" => "Mean valid completed-test maximum stress with an accepted positive maximum-force position and consistent Max F. New Max D/F entry needs no Peak checkbox; supported historical qualification is retained. It remains available beyond the 3.5% reference strain. Extended Peak Stress is the beyond-reference subset. Maximum Stress also includes tests stopped while force is rising. A specimen's values can coincide; material means can differ because each metric has its own valid population.",
        "EndpointStress" => "Mean valid reference stress within the configured approximate 3.5% strain tolerance. Other reference strains are retained separately.",
        "MaximumStress" => "Mean maximum measured nominal bending stress from the highest valid recorded instantaneous force, including reference, stop and pre-fracture readings. If entered Max F is lower, it is retained with an error; no Max D is invented for the higher force. A genuine peak need not be confirmed. This is not automatically Flexural Strength.",
        "ExtendedPeakStress" => "Mean confirmed peak stress beyond the reference strain: an informational subset of Flexural Strength. Tests stopped while force was rising, and pause relaxation, do not establish a genuine peak.",
        "MaximumDeflection" => "Mean recorded displacement at maximum force. Final, reference or break displacement is never substituted when maximum-force displacement is unknown.",
        "MaximumStrain" => "Mean calculated nominal flexural strain at the recorded maximum-force displacement; unavailable when that position is unknown.",
        "BreakStress" => "Mean nominal flexural stress immediately BEFORE fracture. Residual force after fracture is not a valid pre-fracture reading.",
        "BreakStrain" => "Mean nominal strain at the recorded fracture displacement, for applicable fractured specimens.",
        "StopDeflection" => "Mean actual final loading-point displacement; extended analysis retains a known point before later fracture. Older snapshots retain non-fracture endpoint semantics. Independent of reference, maximum-force and fracture positions; missing readings are never substituted.",
        "StopStress" => "Mean nominal bending stress at the final recorded loading point; extended analysis can retain it before later fracture. End F is instantaneous force, not automatically maximum force or a genuine peak.",
        "StopStrain" => "Mean nominal strain at the recorded final loading point; extended analysis can retain it before later fracture. End D is independent of the shared reference default and Max D.",
        "FinalForceAtLimit" => "Mean valid instantaneous final force at the configured displacement limit, within the method endpoint tolerance. Requires comparable fixture/limit evidence. Unsupported older methods are N/A; no end force is invented.",
        "LoadRetentionAtLimit" => "Central calculation of final force retained relative to a valid confirmed peak. The at-limit metric additionally requires the configured endpoint and comparable fixture. Missing or zero peak denominators are unavailable.",
        "SurvivalRatePercent" => "Survival at the configured displacement limit: successes divided by determinate successes plus fractures. Indeterminate attempts and excluded specimens are counted separately; unsafe termination or an unknown/incomparable fixture is not silently counted as success. Older method snapshots are N/A.",
        "ModulusCount" => "Number of valid modulus specimen results used in Estimated Flexural Modulus and its SD/CV. Each stress/strain metric has its own valid sample count in the centralized statistics.",
        "ModulusCv" => "Sample SD and CV require at least two valid modulus results. Valid F1/F2 readings establish performed-test status automatically; no manual status choice is needed. CV is undefined when the mean is zero. Unperformed specimens do not count.",
        "FractureCount" => "Number of fractured specimens among applicable valid outcomes; independent of whether the pre-fracture force was captured.",
        "FractureRate" => "Fractured specimens divided by applicable valid outcomes, in percent. Missing/NotTested/excluded outcomes are not fabricated as completed tests.",
        "ConfirmedPeakRate" => "Qualified completed maxima divided by applicable valid outcomes, in percent. New entry uses the valid Max D/F pair; untouched historical records retain their qualification.",
        "Quality" => "Shared calculation/validation quality status. Missing or inconsistent readings can require review; unavailable results are not fabricated.",
        _ => "Read-only material result. Each metric has its own valid sample count; unavailable is not zero. Different series or orientations are not pooled."
    };

}
