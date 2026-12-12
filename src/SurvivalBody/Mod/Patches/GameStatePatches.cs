using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.Api;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Mod.Patches;

internal static class GameStatePatches
{
    [HarmonyPatch(typeof(Hunger), nameof(Hunger.Start))]
    private static class StartHunger
    {
        private static void Postfix(bool __state)
        {
            if (__state && SurvivalSession.HasInstance) SurvivalSession.Instance.InitializeBodyMass();
            CalorieExpenditureAdapter.RefreshCurrentRate();
        }
        private static void Prefix(Hunger __instance, out bool __state)
        {
            __state = !__instance.m_StartHasBeenCalled;
            FullnessAdapter.Reset();
            __instance.m_MaxReserveCalories = FullnessRules.HardLimit;
            __instance.m_StarvingCalorieThreshold = HungerRules.StarvationThreshold * HungerRules.MaximumHungerCalories;
            if (!__instance.m_StartHasBeenCalled)
            {
                SessionPersistence.Reset();
                SurvivalSession.Start(new TldGameApi(__instance), StartingStoredCalories());
            }
        }
    }

    [HarmonyPatch(typeof(Condition), "Start")]
    private static class DisableVanillaStarvationDamage
    {
        private static void Prefix(Condition __instance)
        {
            __instance.m_HPDecreasePerDayFromStarving = 0;
        }
    }

    [HarmonyPatch(typeof(Hunger), "Update")]
    private static class AdvanceBody
    {
        private static void Prefix()
        {
            // Sample activity before advancing both simulations, including when load
            // changes without switching activity. The adapter suppresses the native debit.
            if (CalorieExpenditureAdapter.Enabled) CalorieExpenditureAdapter.RefreshCurrentRate();
            BodyEnergyAdapter.RefreshStarvationThreshold();
        }
        private static void Postfix()
        {
            if (SurvivalSession.HasInstance) SurvivalSession.Instance.Update();
            BodyEnergyAdapter.RefreshStarvationThreshold();
            ExpenditureDiagnostics.Observe();
        }
    }

    [HarmonyPatch(typeof(Freezing), "CalculateBodyTemperature")]
    private static class ApplyWarmth
    {
        private static void Postfix(ref float __result)
        {
            if (SurvivalSession.HasInstance) __result += SurvivalSession.Instance.GetAdditionalBodyWarmthModifier();
        }
    }

    [HarmonyPatch(typeof(PlayerManager), "CalculateModifiedCalorieBurnRate", new[] { typeof(float) })]
    private static class ApplyBurnMultiplier
    {
        private static bool Prefix(float baseBurnRate, ref float __result)
        {
            if (!CalorieExpenditureAdapter.Enabled) return true;
            // Supplied rates are gross expenditure. Difficulty, buffs and the
            // inherited reserve multiplier must not scale them a second time.
            __result = baseBurnRate;
            return false;
        }
        private static void Postfix(ref float __result)
        {
            if (!CalorieExpenditureAdapter.Enabled && SurvivalSession.HasInstance)
                __result *= SurvivalSession.Instance.GetCalorieBurnRateMultiplier();
        }
    }

    // Disabled: let vanilla Well Fed control its activation, carry bonus and condition bonus.
    // [HarmonyPatch(typeof(WellFed), nameof(WellFed.Update))]
    // private static class ApplyWellFed
    // {
    //     private static bool Prefix(WellFed __instance)
    //     {
    //         if (!SurvivalSession.HasInstance) return true;
    //         __instance.m_MaxConditionBonusPercent = 0;
    //         if (GameManager.m_IsPaused) return false;
    //         var carryBonus = SurvivalSession.Instance.GetCarryBonus();
    //         __instance.m_CarryCapacityBonus = ItemWeight.FromKilograms(carryBonus);
    //         if (!__instance.HasWellFed() && carryBonus >= HungerRules.CarryBonusStart)
    //             __instance.WellFedStart(__instance.GetCauseLocalizationId(), true, false);
    //         else if (__instance.HasWellFed() && carryBonus < HungerRules.CarryBonusEnd)
    //             __instance.WellFedEnd();
    //         return false;
    //     }
    // }

    internal static double StartingStoredCalories() => ModOptions.Current.InitialStoredCalories;
}
