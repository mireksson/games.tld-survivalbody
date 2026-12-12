namespace SurvivalBody.Mod;

internal sealed record ColdThermogenesisParameters
{
    public double MaximumExtraKcalPerHourAt75Kg { get; init; } = 300;
    public double FullColdDeficitCelsius { get; init; } = 30;
    public double ExposureOnsetFraction { get; init; } = 0.25;

    internal bool IsValid => double.IsFinite(MaximumExtraKcalPerHourAt75Kg)
        && MaximumExtraKcalPerHourAt75Kg is >= 0 and <= 3000
        && double.IsFinite(FullColdDeficitCelsius) && FullColdDeficitCelsius is > 0 and <= 100
        && double.IsFinite(ExposureOnsetFraction) && ExposureOnsetFraction is >= 0 and <= 1;
}

// Skin/core temperatures are not available. Native cold burden supplies exposure
// history; the temperature deficit supplies a modest early response. Both are proxies.
internal static class ColdThermogenesis
{
    internal static float ExtraKcalPerHour(double massKg, double coldFraction, double temperatureDeficitCelsius,
        double activityAndTowingKcalPerHour, double standingKcalPerHour, ColdThermogenesisParameters parameters)
    {
        if (!parameters.IsValid || !double.IsFinite(massKg) || massKg <= 0
            || !double.IsFinite(coldFraction) || !double.IsFinite(temperatureDeficitCelsius)
            || !double.IsFinite(activityAndTowingKcalPerHour) || activityAndTowingKcalPerHour < 0
            || !double.IsFinite(standingKcalPerHour) || standingKcalPerHour < 0)
            throw new ArgumentOutOfRangeException(nameof(massKg));

        var exposure = Math.Clamp(temperatureDeficitCelsius / parameters.FullColdDeficitCelsius, 0, 1);
        var stress = Math.Max(Math.Clamp(coldFraction, 0, 1), exposure * parameters.ExposureOnsetFraction);
        var demand = parameters.MaximumExtraKcalPerHourAt75Kg * (massKg / CalorieExpenditureProfile.ReferenceMassKg)
            * stress * stress * (3 - 2 * stress);
        // Existing exercise/towing heat meets part of this demand. Shivering cost
        // becomes heat without the external-work loss assumed for exercise.
        var existingHeat = Math.Max(0, activityAndTowingKcalPerHour - standingKcalPerHour) * 0.8;
        return (float)Math.Min(float.MaxValue, Math.Max(0, demand - existingHeat));
    }
}
