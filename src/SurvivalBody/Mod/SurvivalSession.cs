using SurvivalBody.Game.Api;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Mod;

// Owns one mod session and coordinates the game API with the independent simulation.
internal sealed class SurvivalSession
{
    private static SurvivalSession? current;
    internal static bool HasInstance => current is not null && current.game.IsAvailable;
    internal static SurvivalSession Instance => HasInstance ? current!
        : throw new InvalidOperationException("SurvivalBody has no active survival session.");
    internal static void Start(IGameApi game, double startingCalories) => current = new(game, startingCalories);
    internal static void Reset() => current = null;

    private readonly IGameApi game;
    internal HungerSimulation Simulation { get; }
    internal double StoredCalories { get => Simulation.StoredCalories; set => Simulation.StoredCalories = value; }
    internal double WellFedScore { get => Simulation.WellFedScore; set => Simulation.WellFedScore = value; }
    internal double CurrentBodyMassKg => Simulation.BodyMass.CurrentMassKg(TotalBodyEnergy);
    internal double BodyWeightChangeKg => CurrentBodyMassKg - Simulation.BodyMass.StartingMassKg;
    private double TotalBodyEnergy => Simulation.StoredCalories;

    private SurvivalSession(IGameApi game, double startingCalories)
    {
        this.game = game;
        Simulation = new HungerSimulation(startingCalories);
        InitializeBodyMass();
    }

    internal void InitializeBodyMass()
    {
        var profile = CalorieExpenditureConfiguration.Profile;
        Simulation.InitializeBodyMass(TotalBodyEnergy, profile.StartingBodyMassKg, profile.AdiposeComposition!);
    }

    private HungerInput ReadInput(float? burnRate = null)
    {
        var reading = game.ReadHunger(burnRate);
        return new(reading.Calories, reading.Capacity, reading.BurnPerHour,
            ModOptions.Current.FullnessDepletionFactor);
    }

    internal void Update()
    {
        if (game.IsPaused) return;
        var hours = game.ElapsedGameHours;
        var input = ReadInput();
        var reservesBefore = Simulation.StoredCalories;
        var result = Simulation.Advance(input, hours);
        if (!ColdThermogenesisEnabled) Simulation.Warmth.ClearColdHeat();
        if (ModOptions.Current.BodyThermoregulation)
            Simulation.Warmth.Advance(input, game.StandingCalorieBurnPerHour,
                Math.Max(0, reservesBefore - Simulation.StoredCalories), Simulation.StoredCalories, hours,
                game.EffectiveClothingWarmth, GetActivityWarmthMultiplier(),
                ColdThermogenesisEnabled ? Math.Min(input.BurnPerHour, game.ColdThermogenesisPerHour) : 0);
        else
            Simulation.Warmth.Reset();
        game.SetHungerCalories(result.Calories);
        if (result.ConditionChange < 0)
            game.ApplyStarvationDamage(result.ConditionChange);
        var hunger = game.ReadHunger();
        Simulation.UpdateWellFedScore(hunger.Calories / Math.Min(hunger.Capacity, HungerRules.MaximumHungerCalories), hours);
    }

    internal float GetStoredCaloriesChangePerHour() => -ReadInput().BurnPerHour;
    private static bool ColdThermogenesisEnabled => ModOptions.Current.ColdThermogenesis
        && ModOptions.Current.RealisticCalorieExpenditure;
    internal float GetBodyWarmthModifier() => ModOptions.Current.BodyThermoregulation
        ? Simulation.Warmth.TotalModifier(Simulation.StoredCalories, game.NativeRunningWarmth, ColdThermogenesisEnabled) : 0;
    // Vanilla already includes running warmth; only apply the remaining adjustment.
    internal float GetAdditionalBodyWarmthModifier() => ModOptions.Current.BodyThermoregulation
        ? GetBodyWarmthModifier() - game.NativeRunningWarmth : 0;
    internal float GetMetabolicWarmthModifier() => ModOptions.Current.BodyThermoregulation
        ? Math.Max(Simulation.Warmth.ActivityWarmth, game.NativeRunningWarmth)
            + (ColdThermogenesisEnabled ? Simulation.Warmth.ColdWarmth : 0)
        : game.NativeRunningWarmth;
    internal float GetCalorieBurnRateMultiplier() => Simulation.BurnMultiplier;
    private float GetActivityWarmthMultiplier()
    {
        var options = ModOptions.Current;
        // Pulling a travois still reports walking. Explicit effort activities win
        // over that broad native movement flag, including during climbing.
        var walking = game.IsWalking && !game.IsSprinting && !game.IsClimbing && !game.IsTowing;
        var multiplier = walking ? options.WalkingWarmthMultiplier : options.EffortWarmthMultiplier;
        return float.IsFinite(multiplier)
            ? walking ? Math.Clamp(multiplier, 0, 0.5f) : Math.Clamp(multiplier, 1, 3)
            : walking ? 0.25f : 2f;
    }
    // Disabled with the vanilla Well Fed override.
    // internal float GetCarryBonus() => Simulation.CarryBonus(ModOptions.Current.MaxCarryBonus);
    internal HungerPrediction SimulateHungerBar(float calorieBurnPerHour, float hours) =>
        Simulation.Predict(ReadInput(calorieBurnPerHour), hours);

}
