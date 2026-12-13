#if DEBUG
using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.Api;
using UnityEngine;

namespace SurvivalBody.Mod.Patches;

// Observation only: do not normalize fields or replace cooking results while reproducing.
internal static class CookingDiagnostics
{
    private static readonly Dictionary<int, float> LastLogTime = new();

    internal static void Observe(GearItem gear, string stage, float minutes, bool force = false)
    {
        if (!DebugHelper.IsEnabled || !gear) return;
        try
        {
            var id = gear.GetInstanceID();
            var now = Time.realtimeSinceStartup;
            if (!force && LastLogTime.TryGetValue(id, out var previous) && now - previous < 10) return;
            LastLogTime[id] = now;
            var food = gear.m_FoodItem;
            var weight = gear.m_FoodWeight;
            var cookable = gear.m_Cookable;
            DebugHelper.Log(FormattableString.Invariant(
                $"Cooking diagnostic: stage={stage} item={gear.name} id={id} condition={gear.GetNormalizedCondition():R} massKg={gear.WeightKG.ToQuantity(1):R} minutes={minutes:R} baseMinutes={(cookable ? cookable.m_CookTimeMinutes : -1):R} remaining={(food ? food.m_CaloriesRemaining : -1):R} total={(food ? food.m_CaloriesTotal : -1):R} density={(weight ? weight.m_CaloriesPerKG : -1):R} maxWeightKg={(weight ? weight.m_MaxWeight.ToQuantity(1) : -1):R} {(food ? FoodCalorieAdapter.DescribeMapping(food) : "noFood")}"));
        }
        catch (Exception exception)
        {
            DebugHelper.Log($"Cooking diagnostic failed: {exception.Message}");
        }
    }
}

[HarmonyPatch(typeof(Cookable), nameof(Cookable.GetCookTimeMinutesForCaloriesRemaining))]
internal static class ObserveCookingDuration
{
    private static void Postfix(Cookable __instance, float __result) =>
        CookingDiagnostics.Observe(__instance.GetComponent<GearItem>(), "duration", __result);
}

[HarmonyPatch(typeof(CookingPotItem), nameof(CookingPotItem.StartCooking))]
internal static class ObserveCookingStart
{
    private static void Prefix(GearItem gearItemToCook) =>
        CookingDiagnostics.Observe(gearItemToCook, "start", float.NaN, force: true);
    private static void Postfix(CookingPotItem __instance) =>
        CookingDiagnostics.Observe(__instance.m_GearItemBeingCooked, "started", __instance.m_MinutesUntilCooked, force: true);
}
#endif
