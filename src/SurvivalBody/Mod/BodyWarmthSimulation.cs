namespace SurvivalBody.Mod;

public sealed record BodyWarmthState
{
    public double ActivityHeatWatts { get; init; } = double.NaN;
    public double FuelStrain { get; init; } = double.NaN;
    public double ExtraActivityHeatWatts { get; init; }
    // Optional in existing v3-v5 snapshots; absent values start at zero.
    public double ColdHeatWatts { get; init; }
}

// Heat production is estimated from game expenditure. Degree offsets and response times
// are gameplay calibration, not predictions of core temperature.
public sealed class BodyWarmthSimulation
{
    private const double WattsPerKcalPerHour = 4184.0 / 3600;
    private const double ActivityHeatFraction = 0.8;
    private const double MaximumActivityWarmth = 5;
    // Compensate for short stamina-limited bursts without changing energy use or inertia.
    private const double ActivityWarmthMultiplier = 2.0;
    private const double HeatScaleWatts = 250;
    private const double WarmUpHours = 5.0 / 60;

    private const double StrainBuildHours = 24;
    private const double StrainRecoveryHours = 6;
    private const double MaximumUnderfeedingPenalty = 1.5;

    private static readonly (double Energy, float Degrees)[] ReserveCurve =
    {
        (0, -3), (30_000, -2), (60_000, -1), (90_000, 0), (150_000, 0), (240_000, 1)
    };

    private double activityHeatWatts;
    private double extraActivityHeatWatts;
    private double fuelStrain;
    private double coldHeatWatts;
    public double ActivityHeatWatts => activityHeatWatts;
    public double FuelStrain => fuelStrain;
    public float ColdWarmth => (float)(MaximumActivityWarmth * (1 - Math.Exp(-coldHeatWatts / HeatScaleWatts)));
    public float ActivityWarmth => (float)(ActivityWarmthMultiplier * MaximumActivityWarmth
        * (1 - Math.Exp(-activityHeatWatts / HeatScaleWatts))
        + MaximumActivityWarmth * (1 - Math.Exp(-extraActivityHeatWatts / HeatScaleWatts)));
    public float UnderfeedingPenalty => (float)(-MaximumUnderfeedingPenalty * fuelStrain);

    // Values are kcal/hour; subtract a standing baseline sampled at rest so
    // movement-dependent load is included in exercise expenditure.
    public static double EstimateExtraHeatWatts(float burnPerHour, float standingBurnPerHour) =>
        Math.Max(0, (double)burnPerHour - standingBurnPerHour) * WattsPerKcalPerHour * ActivityHeatFraction;

    public void Advance(HungerInput input, float standingBurnPerHour, double reserveCaloriesUsed,
        double storedCalories, float gameHours, float effectiveClothingWarmth = 10,
        float activityWarmthMultiplier = 2, float coldThermogenesisPerHour = 0)
    {
        if (!float.IsFinite(input.BurnPerHour) || input.BurnPerHour < 0
            || !float.IsFinite(input.Calories)
            || !float.IsFinite(standingBurnPerHour) || standingBurnPerHour < 0
            || !double.IsFinite(reserveCaloriesUsed) || reserveCaloriesUsed < 0
            || !double.IsFinite(storedCalories) || storedCalories < 0
            || !float.IsFinite(gameHours) || gameHours < 0
            || !float.IsFinite(effectiveClothingWarmth)
            || !float.IsFinite(activityWarmthMultiplier) || activityWarmthMultiplier is < 0 or > 3
            || !float.IsFinite(coldThermogenesisPerHour) || coldThermogenesisPerHour < 0
            || coldThermogenesisPerHour > input.BurnPerHour)
            throw new ArgumentOutOfRangeException(nameof(input));
        if (gameHours == 0) return;

        // Fullness is a feeling, not fuel. Only the body deposit powers heat production.
        var fuelAvailable = Math.Clamp(storedCalories / 250, 0, 1);
        var producedHeat = EstimateExtraHeatWatts(input.BurnPerHour - coldThermogenesisPerHour,
            standingBurnPerHour) * fuelAvailable;
        // Cold thermogenesis is heat, not exercise: no walking/running multiplier,
        // and no second calorie debit. Retain it in its own saved channel.
        var targetColdHeat = coldThermogenesisPerHour * WattsPerKcalPerHour * fuelAvailable;
        coldHeatWatts = Approach(coldHeatWatts, targetColdHeat, gameHours,
            targetColdHeat > coldHeatWatts ? WarmUpHours : CoolingTimeHours(effectiveClothingWarmth));
        // Calibrate new heat, never the retained state: stopping or changing activity
        // must not instantly erase warmth. Encode the calibrated target in the existing
        // heat state so old saves and the 2x sprint response remain unchanged.
        var baseMultiplier = Math.Min(activityWarmthMultiplier, ActivityWarmthMultiplier);
        var targetFraction = (1 - Math.Exp(-producedHeat / HeatScaleWatts))
            * baseMultiplier / ActivityWarmthMultiplier;
        var targetHeat = baseMultiplier == ActivityWarmthMultiplier ? producedHeat
            : -HeatScaleWatts * Math.Log(1 - targetFraction);
        activityHeatWatts = Approach(activityHeatWatts, targetHeat, gameHours,
            targetHeat > activityHeatWatts ? WarmUpHours : CoolingTimeHours(effectiveClothingWarmth));

        // An extra retained channel extends the range to 3x without changing the
        // existing 0-2x response or reinterpreting heat already stored in old saves.
        var extraMultiplier = Math.Max(0, activityWarmthMultiplier - ActivityWarmthMultiplier);
        var extraTarget = extraMultiplier == 1 ? producedHeat
            : -HeatScaleWatts * Math.Log(1 - extraMultiplier * (1 - Math.Exp(-producedHeat / HeatScaleWatts)));
        extraActivityHeatWatts = Approach(extraActivityHeatWatts, extraTarget, gameHours,
            extraTarget > extraActivityHeatWatts ? WarmUpHours : CoolingTimeHours(effectiveClothingWarmth));

        // Normal deposit use is not underfeeding. Strain follows unmet energy demand.
        var expenditure = (double)input.BurnPerHour * gameHours;
        var targetStrain = expenditure > 0 ? Math.Clamp(1 - reserveCaloriesUsed / expenditure, 0, 1) : 0;
        fuelStrain = Approach(fuelStrain, targetStrain, gameHours,
            targetStrain > fuelStrain ? StrainBuildHours : StrainRecoveryHours);
    }

    public float TotalModifier(double storedCalories, float nativeRunningWarmth, bool includeColdWarmth = true) =>
        ReserveWarmth(storedCalories) + UnderfeedingPenalty + Math.Max(ActivityWarmth, nativeRunningWarmth)
        + (includeColdWarmth ? ColdWarmth : 0);

    public static float ReserveWarmth(double calories)
    {
        // Neutral at the normal 120k baseline; a modest, bounded insulation proxy.
        var curve = ReserveCurve;
        for (var index = 1; index < curve.Length; index++)
        {
            if (calories >= curve[index].Energy) continue;
            var previous = curve[index - 1];
            var next = curve[index];
            var fraction = Math.Clamp((calories - previous.Energy) / (next.Energy - previous.Energy), 0, 1);
            return previous.Degrees + (float)fraction * (next.Degrees - previous.Degrees);
        }
        return curve[^1].Degrees;
    }

    // Effective clothing warmth already incorporates the game's wetness/condition rules.
    // The body retains heat even without clothing; insulation slows the decay further.
    public static double CoolingTimeHours(float effectiveClothingWarmth)
    {
        // 20 C of effective clothing warmth is the calibration reference for strong insulation.
        // Half-life ranges from 1.5 game minutes naked to 15 minutes well insulated.
        var insulation = Math.Clamp(effectiveClothingWarmth / 20.0, 0, 1);
        var halfLifeMinutes = 1.5 + 13.5 * insulation;
        return halfLifeMinutes / (60 * Math.Log(2));
    }

    public void Reset()
    {
        activityHeatWatts = 0;
        extraActivityHeatWatts = 0;
        fuelStrain = 0;
        ClearColdHeat();
    }

    public void ClearColdHeat() => coldHeatWatts = 0;

    public BodyWarmthState Capture() => new()
    {
        ActivityHeatWatts = activityHeatWatts, FuelStrain = fuelStrain,
        ExtraActivityHeatWatts = extraActivityHeatWatts, ColdHeatWatts = coldHeatWatts
    };
    public static bool IsValid(BodyWarmthState? state) => state is not null
        && double.IsFinite(state.ActivityHeatWatts) && state.ActivityHeatWatts >= 0
        && double.IsFinite(state.FuelStrain) && state.FuelStrain is >= 0 and <= 1
        && double.IsFinite(state.ExtraActivityHeatWatts) && state.ExtraActivityHeatWatts >= 0
        && double.IsFinite(state.ColdHeatWatts) && state.ColdHeatWatts >= 0;
    public void Restore(BodyWarmthState state)
    {
        if (!IsValid(state)) throw new ArgumentException("Invalid body warmth state.", nameof(state));
        activityHeatWatts = state.ActivityHeatWatts;
        extraActivityHeatWatts = state.ExtraActivityHeatWatts;
        coldHeatWatts = state.ColdHeatWatts;
        fuelStrain = state.FuelStrain;
    }

    private static double Approach(double current, double target, double hours, double timeConstantHours) =>
        current + (target - current) * (1 - Math.Exp(-hours / timeConstantHours));
}
