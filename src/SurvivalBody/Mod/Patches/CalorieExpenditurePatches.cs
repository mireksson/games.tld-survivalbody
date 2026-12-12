using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.Api;

namespace SurvivalBody.Mod.Patches;

internal static class CalorieExpenditurePatches
{
    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.UpdateCalorieBurnRate))]
    private static class SupplyActivityRates
    {
        private static void Prefix() => CalorieExpenditureAdapter.Refresh();
        private static void Postfix()
        {
            if (!CalorieExpenditureAdapter.Enabled) return;
            var hunger = GameManager.GetHungerComponent();
            var activityAndTowing = (float)Math.Min(float.MaxValue,
                (double)hunger.GetCurrentCalorieBurnPerHour() + TravoisExpenditureAdapter.SampleRate());
            var cold = ColdThermogenesisAdapter.Calculate(activityAndTowing);
            hunger.SetCalorieBurnPerHour((float)Math.Min(float.MaxValue,
                (double)activityAndTowing + cold));
        }
    }

    [HarmonyPatch(typeof(ExperienceModeManager), nameof(ExperienceModeManager.GetCalorieBurnScale))]
    private static class NeutralizeDifficulty
    {
        private static bool Prefix(ref float __result)
        {
            if (!CalorieExpenditureAdapter.Enabled) return true;
            __result = 1;
            return false;
        }
    }
}
