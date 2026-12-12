namespace SurvivalBody.Mod;

public static class HungerRules
{
    public const float MaximumHungerCalories = 2_500f;
    public const double StartingStoredCalories = 120_000;
    // A reference for the inherited effect curves, not a storage ceiling.
    // 120k/200k preserves the previous default's 12k/20k position on those curves.
    public const double ReserveEffectScaleCalories = 200_000;

    public static float ReserveEffectRatio(double calories) =>
        (float)Math.Clamp(calories / ReserveEffectScaleCalories, 0, 1);
    public const float WellFedThreshold = 0.8f;
    public const float PeckishThreshold = 0.6f;
    public const float MalnourishedThreshold = 0.35f;
    public const float StarvationWarningThreshold = 0.25f;
    public const float StarvationThreshold = 0.2f;
    public const float CarryBonusStart = 2.5f;
    public const float CarryBonusEnd = 2f;

    private static readonly (float X, float Y)[] NourishmentCurve =
        { (0, -20), (StarvationThreshold, -2.5f), (MalnourishedThreshold, 0), (WellFedThreshold, 0), (1, 1.5f) };

    public static float BurnMultiplier(float reserveRatio) => 0.95f + 0.4f * (reserveRatio * reserveRatio);
    public static float NourishmentTarget(float hungerRatio) => Interpolate(NourishmentCurve, hungerRatio);
    public static float CarryBonus(float hungerScore, float reserveScore, float maximumKg) =>
        (float)Math.Round(Math.Clamp(reserveScore + hungerScore, 0, 1) * maximumKg, 1);

    private static float Interpolate((float X, float Y)[] curve, float value)
    {
        if (value < curve[0].X) return curve[0].Y;
        for (var index = 1; index < curve.Length; index++)
        {
            if (value >= curve[index].X) continue;
            var before = curve[index - 1];
            var after = curve[index];
            var fraction = Math.Clamp((value - before.X) / (after.X - before.X), 0, 1);
            return before.Y + (after.Y - before.Y) * fraction;
        }
        return curve[^1].Y;
    }
}
