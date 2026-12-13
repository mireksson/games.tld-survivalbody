using System.Reflection;
using Il2Cpp;

namespace SurvivalBody.Game;

// The active upstream patch targets live here so game-update remapping stays in one place.
// Only this file resolves method names and overloads; patch adapters bind through GameIntegration.
internal static class GameHookMap
{
    internal static readonly HookTarget[] Targets =
    {
        new(typeof(Hunger), nameof(Hunger.Start)),
        new(typeof(Hunger), "Update"),
        new(typeof(Hunger), nameof(Hunger.UpdateCalorieReserves)),
        new(typeof(Condition), "Start"),
        new(typeof(Freezing), "CalculateBodyTemperature"),
        new(typeof(PlayerManager), "CalculateModifiedCalorieBurnRate", new[] { typeof(float) }),
        new(typeof(PlayerManager), nameof(PlayerManager.UpdateCalorieBurnRate)),
        new(typeof(ExperienceModeManager), nameof(ExperienceModeManager.GetCalorieBurnScale)),
        new(typeof(GearItem), nameof(GearItem.Awake)),
        new(typeof(GearItem), nameof(GearItem.Clone)),
        // Required even with FoodItem.Serialize below: native direct-field saves
        // bypass that hook. Removing this causes repeated calorie conversion.
        new(typeof(GearItem), nameof(GearItem.Serialize)),
        new(typeof(GearItem), nameof(GearItem.Deserialize)),
        new(typeof(GearItem), nameof(GearItem.MaybeRollRandomWeightAndCalories)),
        new(typeof(FoodItem), nameof(FoodItem.Serialize)),
        new(typeof(FoodItem), nameof(FoodItem.Deserialize)),
        new(typeof(PlayerManager), nameof(PlayerManager.UseFoodInventoryItem)),
        new(typeof(PlayerManager), nameof(PlayerManager.OnEatingComplete)),
        new(typeof(Hunger), nameof(Hunger.AddReserveCaloriesOverTime)),
        new(typeof(Hunger), nameof(Hunger.AddReserveCalories)),
        new(typeof(CookingPotItem), nameof(CookingPotItem.SetCookedGearProperties)),
#if DEBUG
        new(typeof(Cookable), nameof(Cookable.GetCookTimeMinutesForCaloriesRemaining)),
        new(typeof(CookingPotItem), nameof(CookingPotItem.StartCooking)),
#endif
        // Vanilla Well Fed is left unpatched.
        // new(typeof(WellFed), nameof(WellFed.Update)),
        new(typeof(SaveGameSystem), nameof(SaveGameSystem.RestoreGlobalData)),
        new(typeof(SaveGameSystem), nameof(SaveGameSystem.SaveGlobalData)),

        new(typeof(Panel_HUD), nameof(Panel_HUD.Update)),
        new(typeof(Panel_HUD), nameof(Panel_HUD.OnDestroy)),

        new(typeof(GenericStatusBarSpawner), nameof(GenericStatusBarSpawner.Awake)),
        new(typeof(StatusBar), nameof(StatusBar.Update)),
        new(typeof(StatusBar), nameof(StatusBar.GetRateOfChange)),
        new(typeof(Panel_FirstAid), nameof(Panel_FirstAid.Enable), new[] { typeof(bool) }),
        new(typeof(Panel_FirstAid), "RefreshStatusLabels"),
        // Upstream uses UpdateButtonLegend because UpdateVisuals was inlined.
        new(typeof(Panel_Rest), "UpdateButtonLegend"),
        new(typeof(Panel_Rest), "Enable", new[] { typeof(bool) }),
        new(typeof(Panel_BodyHarvest), "RefreshCalorieLabels"),
        new(typeof(Panel_BreakDown), "UpdateCurrentCaloriesLabel"),
        new(typeof(Panel_BreakDown), "UpdateEstimatedCaloriesBurnedLabel"),
        new(typeof(Panel_IceFishing), "Enable"),
        new(typeof(Panel_IceFishing), "UpdateCurrentCaloriesLabel"),
        new(typeof(Panel_IceFishing), "UpdateEstimatedCaloriesBurnedLabel"),
        new(typeof(Panel_SnowShelterBuild), "Enable", new[] { typeof(bool) }),
        new(typeof(Panel_SnowShelterBuild), "UpdateCurrentCaloriesLabel"),
        new(typeof(Panel_SnowShelterBuild), "UpdateEstimatedCaloriesBurnedLabel"),
        new(typeof(Panel_SnowShelterInteract), "Enable", new[] { typeof(bool) }),
        new(typeof(Panel_SnowShelterInteract), "UpdateCurrentCaloriesLabel"),
        new(typeof(Panel_SnowShelterInteract), "UpdateEstimatedCaloriesBurnedLabel"),

        new(typeof(Panel_Cooking), "OnCookRecipe"),
        new(typeof(Panel_Cooking), "OnRecipePrepSuccess"),
        new(typeof(Panel_Cooking), "OnCancelRecipePreparation"),
        new(typeof(ConsoleManager), "RegisterCommands")
    };

    // MethodName is the stable patch key. Set RuntimeMethodName here when an update renames a method.
    internal sealed record HookTarget(Type Owner, string MethodName, Type[]? Parameters = null, string? RuntimeMethodName = null)
    {
        internal MethodInfo Resolve()
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic
                                     | BindingFlags.Instance | BindingFlags.Static;
            var matches = Owner.GetMethods(flags)
                .Where(method => method.Name == (RuntimeMethodName ?? MethodName))
                .Where(method => Parameters is null || method.GetParameters()
                    .Select(parameter => parameter.ParameterType).SequenceEqual(Parameters))
                .ToArray();

            return matches.Length switch
            {
                1 => matches[0],
                0 => throw new MissingMethodException($"Remap required: {this} was not found."),
                _ => throw new AmbiguousMatchException($"Remap required: specify argument types for {this}.")
            };
        }

        public override string ToString() => $"{Owner.FullName}.{MethodName}"
            + (Parameters is null ? "" : $"({string.Join(", ", Parameters.Select(type => type.Name))})");
    }
}
