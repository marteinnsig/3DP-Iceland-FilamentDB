namespace FilamentDbApp.Models;

/// <summary>Measured lengths in mm of five independently printed 80 mm specimens.</summary>
public sealed class ShrinkageMeasurementRecord
{
    public string MaterialID { get; set; } = "";
    public string[] Lengths { get; set; } = ["", "", "", "", ""];
    public string TestNotes { get; set; } = "";
    public string MeasuredDate { get; set; } = "";
}
