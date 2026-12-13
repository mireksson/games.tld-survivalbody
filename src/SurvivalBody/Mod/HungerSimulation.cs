namespace SurvivalBody.Mod;

public readonly record struct HungerInput(float Calories, float Capacity, float BurnPerHour,
    float FullnessDepletionMultiplier = FullnessRules.DefaultDepletionMultiplier)
{
    // Fullness has extra room; nourishment still uses the normal meal capacity.
    public float NourishmentCapacity => Math.Min(Capacity, HungerRules.MaximumHungerCalories);
}
public readonly record struct HungerStep(float Calories, float ConditionChange);
public readonly record struct HungerPrediction(double StoredCalories, float HungerRatio);

// Persist only plain values. Neither Unity objects nor frame-time baselines belong in a save.
public sealed record BodyState
{
    // Missing JSON properties must remain invalid rather than silently resetting a running save.
    public int Version { get; init; }
    public double StoredCalories { get; init; } = double.NaN;
    public double WellFedScore { get; init; } = double.NaN;
    public BodyWarmthState? Warmth { get; init; }
    public BodyMassState? BodyMass { get; init; }
}

public sealed class HungerSimulation
{
    public BodyWarmthSimulation Warmth { get; } = new();
    public FullnessSimulation Fullness { get; } = new();
    public BodyEnergySimulation Energy { get; }
    public BodyMassState BodyMass => Energy.BodyMass;
    private double wellFedScore = -1;

    public HungerSimulation(double startingCalories = HungerRules.StartingStoredCalories)
    {
        Energy = new BodyEnergySimulation(startingCalories);
    }
    public void InitializeBodyMass(double totalEnergyKcal, double startingMassKg, AdiposeComposition composition)
    {
        var state = new BodyMassState { StartingMassKg = startingMassKg, ReferenceEnergyKcal = totalEnergyKcal, Composition = composition };
        if (!BodyMassState.IsValid(state)) throw new ArgumentOutOfRangeException(nameof(totalEnergyKcal));
        Energy.SetBodyMass(state);
    }
    public double StoredCalories
    {
        get => Energy.Calories;
        set => Energy.Calories = value;
    }
    public double WellFedScore
    {
        get => wellFedScore;
        set => wellFedScore = double.IsFinite(value) ? Math.Clamp(value, -1, 1)
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public float BurnMultiplier => HungerRules.BurnMultiplier(HungerRules.ReserveEffectRatio(StoredCalories));
    public float CarryBonus(float maximumKg) => HungerRules.CarryBonus((float)WellFedScore,
        2 * HungerRules.ReserveEffectRatio(StoredCalories) - 1, maximumKg);

    public void AddFoodEnergy(double calories)
    {
        Energy.AddFood(calories);
    }

    // The game supplies activity/time and food fullness. Native expenditure is suppressed
    // by the adapter so this one calculation can debit both simulations exactly once.
    public HungerStep Advance(HungerInput input, float gameHours)
    {
        Validate(input, gameHours);
        var expenditure = (double)input.BurnPerHour * gameHours;
        var unpaid = Energy.Spend(expenditure);
        var unfundedHours = input.BurnPerHour > 0 ? unpaid / input.BurnPerHour : 0;
        return new HungerStep(Fullness.Spend(input.Calories, input.Capacity, expenditure, input.FullnessDepletionMultiplier),
            (float)(-5 * unfundedHours));
    }

    // Update nourishment after applying starvation damage.
    public void UpdateWellFedScore(float hungerRatio, float gameHours)
    {
        var decay = Math.Pow(0.98, gameHours);
        WellFedScore = decay * WellFedScore + (1 - decay) * HungerRules.NourishmentTarget(hungerRatio);
    }

    // Predictions use the same fullness multiplier; reserves always lose actual expenditure.
    public HungerPrediction Predict(HungerInput input, float hours)
    {
        Validate(input, hours);
        var expenditure = (double)input.BurnPerHour * hours;
        return new(Math.Max(StoredCalories - expenditure, 0),
            Fullness.Spend(input.Calories, input.Capacity, expenditure, input.FullnessDepletionMultiplier) / input.NourishmentCapacity);
    }

    public BodyState Capture() => new()
    {
        Version = 6,
        StoredCalories = StoredCalories,
        WellFedScore = WellFedScore,
        Warmth = Warmth.Capture(),
        BodyMass = BodyMass
    };

    public void Restore(BodyState state, float legacyFullness = 0)
    {
        // Validate the entire snapshot before changing live state.
        // Version 1 included an obsolete poisoning queue; ignore it when loading old saves.
        if (state.Version is not (1 or 2 or 3 or 4 or 5 or 6) || !double.IsFinite(state.StoredCalories) || state.StoredCalories < 0
            || !float.IsFinite(legacyFullness) || legacyFullness < 0 || !double.IsFinite(state.WellFedScore)
            || (state.Version >= 3 && !BodyWarmthSimulation.IsValid(state.Warmth))
            || (state.Version >= 4 && !BodyMassState.IsValid(state.BodyMass))
            || (state.Version >= 5 && !AdiposeComposition.IsValid(state.BodyMass?.Composition)))
            throw new ArgumentException("Unsupported or invalid SurvivalBody save state.", nameof(state));
        // Old saves counted fullness as usable energy. Fold it into the deposit once,
        // preserving total energy and the existing weight reference, then save as v6.
        StoredCalories = state.StoredCalories + (state.Version < 6 ? legacyFullness : 0);
        WellFedScore = state.WellFedScore;
        var warmth = state.Version >= 3 ? state.Warmth! : new BodyWarmthState { ActivityHeatWatts = 0, FuelStrain = 0 };
        Warmth.Restore(state.Version < 6 ? warmth with { FuelStrain = 0 } : warmth);
        if (state.Version >= 4) Energy.SetBodyMass(state.BodyMass!);
    }

    private static void Validate(HungerInput input, float hours)
    {
        if (!float.IsFinite(hours) || hours < 0 || !float.IsFinite(input.Capacity) || input.Capacity <= 0
            || !float.IsFinite(input.Calories) || !float.IsFinite(input.BurnPerHour) || input.BurnPerHour < 0
            || !float.IsFinite(input.FullnessDepletionMultiplier)
            || input.FullnessDepletionMultiplier < FullnessRules.MinimumDepletionMultiplier
            || input.FullnessDepletionMultiplier > FullnessRules.MaximumDepletionMultiplier)
            throw new ArgumentOutOfRangeException(nameof(input));
    }
}
