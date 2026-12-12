using System.Text.Json.Serialization;

namespace SurvivalBody.Mod;

// Persist the reference, not a repeatedly rounded/integrated weight.
// Only the body energy deposit affects mass; fullness contains no additional energy.
public sealed record BodyMassState
{
    public double StartingMassKg { get; init; } = double.NaN;
    public double ReferenceEnergyKcal { get; init; } = double.NaN;
    public AdiposeComposition? Composition { get; init; }
    [JsonPropertyName("KcalPerKg")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LegacyKcalPerKg { get; init; }
    [JsonIgnore]
    public double KcalPerKg => Composition?.KcalPerKg ?? LegacyKcalPerKg ?? double.NaN;

    public static bool IsValid(BodyMassState? state) => state is not null
        && double.IsFinite(state.StartingMassKg) && state.StartingMassKg > 0 && state.StartingMassKg <= 1000
        && double.IsFinite(state.ReferenceEnergyKcal) && state.ReferenceEnergyKcal >= 0
        && (AdiposeComposition.IsValid(state.Composition)
            || (state.Composition is null && state.LegacyKcalPerKg is double density
                && double.IsFinite(density) && density > 0 && density <= 20000));

    internal BodyMassState UpgradeComposition() => Composition is not null ? this
        : this with { Composition = AdiposeComposition.FromLegacyDensity(LegacyKcalPerKg!.Value), LegacyKcalPerKg = null };

    public double CurrentMassKg(double totalEnergyKcal)
    {
        if (!double.IsFinite(totalEnergyKcal)) throw new ArgumentOutOfRangeException(nameof(totalEnergyKcal));
        // Numerical safeguard for corrupt/extreme saves, not a survival threshold.
        var energyChange = totalEnergyKcal - ReferenceEnergyKcal;
        var massChange = Composition?.TissueMassChangeKg(energyChange) ?? energyChange / KcalPerKg;
        return Math.Max(1, StartingMassKg + massChange);
    }
}
