namespace FilamentDbApp.Models;

/// <summary>Peak torque in N·m, five independently printed specimens per orientation.</summary>
public sealed class TorsionMeasurementRecord
{
    public string MaterialID { get; set; } = "";
    public string[] UprightSamples { get; set; } = ["", "", "", "", ""];
    public string[] FlatSamples { get; set; } = ["", "", "", "", ""];
    public string TestNotes { get; set; } = "";
    // Empty or invariant yyyy-MM-dd; display formatting belongs to the editor.
    public string MeasuredDate { get; set; } = "";
}
