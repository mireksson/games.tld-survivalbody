
#nullable disable
using HarmonyLib;
using UnityEngine;
using Il2Cpp;

namespace SurvivalBody.Mod.Patches;

internal static class DebugCommandPatches
{

    [HarmonyPatch(typeof(ConsoleManager), "RegisterCommands")]
    private static class AddConsoleCommands
    {
        private static void Postfix()
        {
            uConsole.RegisterCommand("get_stored_calories", LogReturn(GetStoredCalories));
            uConsole.RegisterCommand("set_stored_calories", new Action(SetStoredCalories));
            uConsole.RegisterCommand("get_calorie_burn", LogReturn(GetCalorieBurnRate));
            uConsole.RegisterCommand("get_body_energy_change", LogReturn(GetBodyEnergyChangeRate));
            uConsole.RegisterCommand("get_well_fed_hunger_score", LogReturn(GetWellFedHungerScore));
            uConsole.RegisterCommand("set_well_fed_hunger_score", new Action(SetWellFedHungerScore));
        }

        private static object GetStoredCalories()
        {
            return SurvivalSession.Instance.StoredCalories;
        }

        private static void SetStoredCalories()
        {
            if (!SurvivalSession.HasInstance || uConsole.GetNumParameters() == 0)
                return;

            float calories = uConsole.GetFloat();
            calories = Mathf.Max(calories, 0f);
            SurvivalSession.Instance.StoredCalories = calories;
        }

        private static object GetCalorieBurnRate()
        {
            return GameManager.GetHungerComponent().GetCurrentCalorieBurnPerHour();
        }

        private static object GetBodyEnergyChangeRate()
        {
            return SurvivalSession.Instance.GetStoredCaloriesChangePerHour();
        }

        private static object GetWellFedHungerScore()
        {
            return SurvivalSession.Instance.WellFedScore;
        }

        private static void SetWellFedHungerScore()
        {
            if (!SurvivalSession.HasInstance || uConsole.GetNumParameters() == 0)
                return;

            float hungerScore = uConsole.GetFloat();
            hungerScore = Mathf.Clamp(hungerScore, -1, 1);
            SurvivalSession.Instance.WellFedScore = hungerScore;
        }

        private static Action LogReturn(Func<object> commandReturn)
        {
            return () =>
            {
                object result = SurvivalSession.HasInstance ? commandReturn() : "No active survival session";
                uConsole.Log(result == null ? "(null)" : result.ToString());
            };
        }
    }
}

