
#nullable disable
using SurvivalBody.Game.UI.Settings;
using System.Globalization;
using System.Reflection;

namespace SurvivalBody.Mod.Options;

internal class ModOptions : JsonModSettings
{
    // Disabled together with the Well Fed override; the game supplies its standard bonus.
    // [Name("Maximum carry bonus")]
    // [Description("Maximum extra carry capacity from nourishment and stored energy, in kilograms. Set to zero to disable the bonus.")]
    // [Slider(0, 15)]
    // public int MaxCarryBonus = 5;

    [Section("BODY & FOOD")]
    [Name("Starting body reserves (kcal)")]
    [Description("Energy reserves for new survival games. Default: 120000 kcal. Enter a non-negative number; there is no gameplay storage limit. Existing saves retain their reserves.")]
    public string StartingBodyReserves = "120000";

    internal double InitialStoredCalories =>
        double.TryParse(StartingBodyReserves, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
        && double.IsFinite(value) && value >= 0 ? value : HungerRules.StartingStoredCalories;

    protected override void OnConfirm()
    {
        StartingBodyReserves = InitialStoredCalories.ToString("R", CultureInfo.InvariantCulture);
        FullnessDepletionMultiplier = FullnessDepletionFactor;
        OvereatingFullnessWeightRatio = Math.Clamp(OvereatingFullnessWeightRatio, 0, 100);
        NormalizeActivityRates();
        if (!BodyThermoregulation && SurvivalSession.HasInstance)
            SurvivalSession.Instance.Simulation.Warmth.Reset();
        if ((!ColdThermogenesis || !RealisticCalorieExpenditure) && SurvivalSession.HasInstance)
            SurvivalSession.Instance.Simulation.Warmth.ClearColdHeat();
        Game.Api.FoodCalorieAdapter.RefreshAll();
        Game.Api.CalorieExpenditureAdapter.RefreshCurrentRate();
        base.OnConfirm();
    }

    [Name("Realistic food calories")]
    [Description("Use the per-food values in Mods/SurvivalBody/FoodCalories.json. Partial portions retain their weight. Disable to restore the game's calorie values. Restart the game after editing the JSON file.")]
    public bool RealisticFoodCalories = true;

    [Name("Overeating fullness/weight ratio")]
    [Description("Fullness gained from food eaten above normal fullness. 0% adds no overeating fullness; 100% gives full credit. Normal eating is unchanged. All condition-adjusted energy still affects body reserves and weight. Default: 33%.")]
    [Slider(0, 100, 101, NumberFormat = "{0}%")]
    public int OvereatingFullnessWeightRatio = 33;

    internal float OvereatingFullnessFactor => Math.Clamp(OvereatingFullnessWeightRatio, 0, 100) / 100f;

    [Name("Fullness depletion multiplier")]
    [Description("How quickly fullness decreases relative to calories spent. Above 1.00x creates room to eat sooner; below 1.00x keeps you full longer. Does not change energy expenditure, body-weight conversion or warmth. Applies during activity, sleep and accelerated tasks. Default: 1.00x.")]
    [Slider(FullnessRules.MinimumDepletionMultiplier, FullnessRules.MaximumDepletionMultiplier, 11, NumberFormat = "{0:F2}x")]
    public float FullnessDepletionMultiplier = FullnessRules.DefaultDepletionMultiplier;

    internal float FullnessDepletionFactor => float.IsFinite(FullnessDepletionMultiplier)
        ? Math.Clamp(FullnessDepletionMultiplier, FullnessRules.MinimumDepletionMultiplier, FullnessRules.MaximumDepletionMultiplier)
        : FullnessRules.DefaultDepletionMultiplier;

    [Section("INFORMATION DISPLAY")]
    [Name("Show body information")]
    [Description("Show SurvivalBody's additional body information rows in the status panel.")]
    public bool ShowBodyInformation = true;

    [Name("Show stats on HUD")]
    [Description("Show body information and temperature stats on the gameplay HUD.")]
    public bool ShowStatsOnHud = true;

    [Section("CALORIE EXPENDITURE")]
    [Name("Realistic calorie expenditure")]
    [Description("Use difficulty-independent activity rates below, specified at 75 kg and scaled to current body mass. Includes load/distance-based travois work. CalorieExpenditure.json supplies initial activity defaults and towing coefficients; saved menu values take precedence. Replaces native burn modifiers while enabled.")]
    public bool RealisticCalorieExpenditure = true;

    [Name("Cold thermogenesis")]
    [Description("Burn extra calories to produce heat when cold. Uses native cold burden and environmental temperature, scales with body mass, and credits existing activity heat. Requires realistic calorie expenditure. Default: Yes. Body Thermoregulation additionally enables retained warmth from this heat.")]
    public bool ColdThermogenesis = true;

    [Name("Sleeping")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string SleepingCalories = "75";

    [Name("Standing / light tasks")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string StandingCalories = "98";

    [Name("Walking")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string WalkingCalories = "285";

    [Name("Running")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string SprintingCalories = "638";

    [Name("Breaking down objects")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string BreakingDownCalories = "450";

    [Name("Building snow shelter")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string BuildingSnowShelterCalories = "450";

    [Name("Repairing snow shelter")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string RepairingSnowShelterCalories = "338";

    [Name("Dismantling snow shelter")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string DismantlingSnowShelterCalories = "338";

    [Name("Harvesting carcass")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string HarvestingCarcassCalories = "225";

    [Name("Climbing")]
    [Description("Total expenditure including resting metabolism, per game hour at 75 kg. Actual rate = this value * current body mass / 75. Enter a finite non-negative number; fractional values are rounded up to whole kcal/h. Used when realistic calorie expenditure is enabled.")]
    public string ClimbingCalories = "600";

    internal double RateAt75Kg(MetabolicActivity activity)
    {
        var text = (string)RateField(activity).GetValue(this);
        var rate = double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            && double.IsFinite(value) && value >= 0 ? value
            : CalorieExpenditureConfiguration.Profile.KcalPerHour(activity, CalorieExpenditureProfile.ReferenceMassKg);
        return Math.Ceiling(rate);
    }

    private void NormalizeActivityRates()
    {
        foreach (var activity in Enum.GetValues<MetabolicActivity>())
            RateField(activity).SetValue(this, RateAt75Kg(activity).ToString("R", CultureInfo.InvariantCulture));
    }

    private static FieldInfo RateField(MetabolicActivity activity) => typeof(ModOptions).GetField(activity switch
    {
        MetabolicActivity.Sleeping => nameof(SleepingCalories),
        MetabolicActivity.Standing => nameof(StandingCalories),
        MetabolicActivity.Walking => nameof(WalkingCalories),
        MetabolicActivity.Sprinting => nameof(SprintingCalories),
        MetabolicActivity.BreakingDown => nameof(BreakingDownCalories),
        MetabolicActivity.BuildingSnowShelter => nameof(BuildingSnowShelterCalories),
        MetabolicActivity.RepairingSnowShelter => nameof(RepairingSnowShelterCalories),
        MetabolicActivity.DismantlingSnowShelter => nameof(DismantlingSnowShelterCalories),
        MetabolicActivity.HarvestingCarcass => nameof(HarvestingCarcassCalories),
        MetabolicActivity.Climbing => nameof(ClimbingCalories),
        _ => throw new ArgumentOutOfRangeException(nameof(activity))
    });

    [Section("BODY THERMOREGULATION")]
    [Name("Body Thermoregulation")]
    [Description("Simulate reserve warmth, sustained fuel strain and activity heat retention. Disable to use the game's normal temperature behavior. Hunger simulation remains active.")]
    public bool BodyThermoregulation = true;

    [Name("Walking warmth multiplier")]
    [Description("Warmth produced by ordinary walking, relative to the base heat curve. Towing and climbing use the Effort multiplier. Does not change calorie consumption. Default: 0.25x.")]
    [Slider(0f, 0.5f, 11, NumberFormat = "{0:F2}x")]
    public float WalkingWarmthMultiplier = 0.25f;

    [Name("Effort warmth multiplier")]
    [Description("Warmth produced by running, climbing, towing and other physical work, relative to the base heat curve. Ordinary walking has its own multiplier. Does not change calorie consumption or cold thermogenesis. Default: 2.00x.")]
    [Slider(1f, 3f, 41, NumberFormat = "{0:F2}x")]
    public float EffortWarmthMultiplier = 2f;

    protected override void OnChange(FieldInfo field, object oldValue, object newValue)
    {
        // Also reject keyboard/controller changes to an inactive warmth slider.
        if (!BodyThermoregulation && field.Name is nameof(WalkingWarmthMultiplier) or nameof(EffortWarmthMultiplier))
        {
            field.SetValue(this, oldValue);
            RefreshGUI();
        }
        base.OnChange(field, oldValue, newValue);
    }

    // Reserved for a future debug visibility option; not registered in the menu.
    // [Name("Show debug information")]
    // public bool ShowDebugInformation = false;

    internal static ModOptions Current;

    internal static void Initialize()
    {
        Current = new ModOptions();
        // JSON provides initial defaults; persisted menu settings take precedence after registration.
        foreach (var activity in Enum.GetValues<MetabolicActivity>())
            RateField(activity).SetValue(Current, Math.Ceiling(CalorieExpenditureConfiguration.Profile
                .KcalPerHour(activity, CalorieExpenditureProfile.ReferenceMassKg)).ToString("R", CultureInfo.InvariantCulture));
        Current.AddToModSettings("SurvivalBody");
        // Normalize saved fractional values as well as fresh JSON defaults.
        Current.NormalizeActivityRates();
        Current.FullnessDepletionMultiplier = Current.FullnessDepletionFactor;
        Current.RefreshGUI();
    }
}

