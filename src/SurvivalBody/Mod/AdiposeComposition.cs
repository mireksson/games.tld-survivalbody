using System.Text.Json.Serialization;

namespace SurvivalBody.Mod;

// Deliberate two-component approximation: energy-bearing lipid plus associated
// tissue water. This is not a simulation of drinking, dehydration or water binding.
public sealed record AdiposeComposition
{
    public double LipidPercent { get; init; } = 87;
    public double WaterPercent { get; init; } = 13;
    public double LipidKcalPerGram { get; init; } = 9.4;

    [JsonIgnore]
    public double KcalPerKg => 1000 * (LipidPercent / 100) * LipidKcalPerGram;
    public double LipidMassChangeKg(double energyChangeKcal) => energyChangeKcal / (1000 * LipidKcalPerGram);
    public double TissueMassChangeKg(double energyChangeKcal) => LipidMassChangeKg(energyChangeKcal) / (LipidPercent / 100);
    public double WaterMassChangeKg(double energyChangeKcal) => TissueMassChangeKg(energyChangeKcal) * (WaterPercent / 100);

    public static bool IsValid(AdiposeComposition? value) => value is not null
        && double.IsFinite(value.LipidPercent) && value.LipidPercent > 0 && value.LipidPercent <= 100
        && double.IsFinite(value.WaterPercent) && value.WaterPercent >= 0
        && Math.Abs(value.LipidPercent + value.WaterPercent - 100) < 0.000001
        && double.IsFinite(value.LipidKcalPerGram) && value.LipidKcalPerGram > 0 && value.LipidKcalPerGram <= 20;

    // Preserve the interpretation of v4 saves exactly. Their formerly opaque
    // density becomes an explicit equivalent lipid/water mixture on the next save.
    internal static AdiposeComposition FromLegacyDensity(double kcalPerKg)
    {
        var energy = Math.Max(9.4, kcalPerKg / 1000);
        var lipidPercent = kcalPerKg / (1000 * energy) * 100;
        return new() { LipidPercent = lipidPercent, WaterPercent = 100 - lipidPercent, LipidKcalPerGram = energy };
    }
}
