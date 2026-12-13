using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.Api;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Mod.Patches;

internal static class FoodCaloriePatches
{
    private static double energyBeforeEating;
    private static double TotalEnergy => SurvivalSession.HasInstance ? SurvivalSession.Instance.StoredCalories : 0;

    [HarmonyPatch(typeof(Hunger), nameof(Hunger.AddReserveCalories))]
    private static class ImmediateFoodEnergy
    {
        private static void Prefix(Hunger __instance, out float? __state) =>
            __state = SurvivalSession.HasInstance && !BodyEnergyAdapter.IsUpdating
                ? __instance.m_CurrentReserveCalories : null;
        private static void Postfix(Hunger __instance, float? __state)
        {
            if (__state.HasValue)
            {
                var consumed = Math.Max(0, __instance.m_CurrentReserveCalories - __state.Value);
                BodyEnergyAdapter.CreditConsumedEnergy(consumed);
                __instance.m_CurrentReserveCalories = FullnessRules.AfterEating(__state.Value, consumed,
                    ModOptions.Current.OvereatingFullnessFactor);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.UseFoodInventoryItem))]
    private static class EatFood
    {
        private static void Prefix(GearItem gi)
        {
            FullnessAdapter.BeginMeal();
            FoodCalorieAdapter.Apply(gi);
            BodyEnergyAdapter.BeginFoodConsumption(gi ? gi.m_FoodItem : null!);
            energyBeforeEating = TotalEnergy;
            if (gi && gi.m_FoodItem)
                DebugHelper.Log(FormattableString.Invariant($"Eating {gi.name}: condition={gi.GetNormalizedCondition() * 100:F1}%, energyFactor={FoodEnergyRules.ConditionFactor(gi.GetNormalizedCondition()):F3}, remaining={gi.m_FoodItem.m_CaloriesRemaining:F3} kcal, base={gi.m_FoodItem.m_CaloriesTotal:F3} kcal, mass={gi.GetSingleItemWeightKG().ToQuantity(1):F4} kg."));
        }
        private static void Finalizer() => FullnessAdapter.RestoreCapacity();
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OnEatingComplete))]
    private static class ObserveEatingComplete
    {
        private static void Postfix()
        {
            DebugHelper.Log(FormattableString.Invariant($"Eating completed: total energy change={TotalEnergy - energyBeforeEating:F3} kcal (after activity expenditure)."));
            FullnessAdapter.EndMeal();
        }
    }

    [HarmonyPatch(typeof(Hunger), nameof(Hunger.AddReserveCaloriesOverTime))]
    private static class ObserveFoodEnergy
    {
        private static void Prefix(FoodItem fi, float calories, float timeSeconds)
        {
            BodyEnergyAdapter.BeginFoodConsumption(fi);
            DebugHelper.Log(FormattableString.Invariant($"Food energy scheduled: {fi.name}, {calories:F3} kcal over {timeSeconds:F3} s; fullness={GameManager.GetHungerComponent().m_CurrentReserveCalories:F3}, capacity={GameManager.GetHungerComponent().m_MaxReserveCalories:F3}."));
        }
    }

    [HarmonyPatch(typeof(GearItem), nameof(GearItem.Clone))]
    private static class CloneFood
    {
        private static void Prefix(GearItem __instance) => FoodCalorieAdapter.RestoreGameUnits(__instance);
        private static void Postfix(GearItem __result) => FoodCalorieAdapter.Apply(__result);
        private static void Finalizer(GearItem __instance) => FoodCalorieAdapter.Apply(__instance);
    }

    [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
    private static class InitializeFood
    {
        private static void Postfix(GearItem __instance) => FoodCalorieAdapter.Apply(__instance);
    }

    [HarmonyPatch(typeof(GearItem), nameof(GearItem.Deserialize))]
    private static class RestoreFood
    {
        private static void Prefix(GearItem __instance) => FoodCalorieAdapter.RestoreGameUnits(__instance);
        private static void Finalizer(GearItem __instance) => FoodCalorieAdapter.Apply(__instance);
    }

    [HarmonyPatch(typeof(GearItem), nameof(GearItem.MaybeRollRandomWeightAndCalories))]
    private static class RandomizeFood
    {
        private static void Prefix(GearItem __instance) => FoodCalorieAdapter.RestoreGameUnits(__instance);
        private static void Finalizer(GearItem __instance) => FoodCalorieAdapter.Apply(__instance);
    }

    // Keep BOTH serialization hooks: standalone component saves reach this method,
    // but GearItem saves can bypass it entirely through native inlining (see below).
    [HarmonyPatch(typeof(FoodItem), nameof(FoodItem.Serialize))]
    private static class SaveFood
    {
        private static void Prefix(FoodItem __instance, out GearItem? __state) => __state = FoodCalorieAdapter.BeginSerialize(__instance);
        private static void Finalizer(GearItem? __state)
        {
            if (__state) FoodCalorieAdapter.Apply(__state!);
        }
    }

    // REGRESSION: repeated food conversion / enormous cooking times (2026-12-13).
    // TLD 2.61 inlines FoodItem.Serialize inside GearItem.Serialize: the native
    // implementation copies food fields directly, bypassing the component hook.
    // Without this OUTER guard, realistic kcal leak into saves and are converted
    // again on reload. Observed salmon had 467,693,340 kcal instead of ~7,233;
    // the inflation matched seven extra factors of 1460/300. Cooking's calorie
    // ratio then produced millions of minutes. Zero condition was not the cause
    // of the conversion error, so never repair this by special-casing ruined food.
    // Invariant: ALL serialized food values are native units; runtime values are
    // restored exactly once by the guard that actually performed the conversion.
    // Do not remove this hook as "redundant" with FoodItem.Serialize. When
    // remapping game versions, verify both direct-field and component save paths,
    // nested saves, partial portions, and repeated save/load cycles with no drift.
    [HarmonyPatch(typeof(GearItem), nameof(GearItem.Serialize))]
    private static class SaveGearFood
    {
        private static void Prefix(GearItem __instance, out GearItem? __state) =>
            __state = FoodCalorieAdapter.BeginSerialize(__instance.m_FoodItem);
        private static void Finalizer(GearItem? __state)
        {
            if (__state) FoodCalorieAdapter.Apply(__state!);
        }
    }

    [HarmonyPatch(typeof(FoodItem), nameof(FoodItem.Deserialize))]
    private static class RestoreFoodComponent
    {
        private static void Prefix(FoodItem __instance) => FoodCalorieAdapter.RestoreGameUnits(__instance.GetComponent<GearItem>());
        // GearItem.Deserialize owns the full restore; wait for its weight and calorie fields.
    }

    [HarmonyPatch(typeof(CookingPotItem), nameof(CookingPotItem.SetCookedGearProperties))]
    private static class CookFood
    {
        private static void Prefix(GearItem rawItem, GearItem cookedItem)
        {
            FoodCalorieAdapter.RestoreGameUnits(rawItem);
            FoodCalorieAdapter.RestoreGameUnits(cookedItem);
        }
        private static void Finalizer(GearItem rawItem, GearItem cookedItem)
        {
            FoodCalorieAdapter.Apply(rawItem);
            FoodCalorieAdapter.Apply(cookedItem);
        }
    }
}
