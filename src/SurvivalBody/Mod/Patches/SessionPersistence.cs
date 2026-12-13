using System.Text.Json;
using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game;
using SurvivalBody.Game.Api;

namespace SurvivalBody.Mod.Patches;

internal static class SessionPersistence
{
    private static readonly ISaveStore Data = new ModDataStateStore("SurvivalBody");
    // Unknown/corrupt state must not be overwritten with a new default on the next autosave.
    private static bool maySave = true;
    internal static void Reset() => maySave = true;

    [HarmonyPatch(typeof(SaveGameSystem), nameof(SaveGameSystem.RestoreGlobalData))]
    private static class Restore
    {
        private static void Postfix()
        {
            maySave = false;
            FullnessAdapter.Reset();
            FullnessAdapter.RestoreCapacity();
            GameManager.GetHungerComponent().m_StarvingCalorieThreshold =
                HungerRules.StarvationThreshold * HungerRules.MaximumHungerCalories;
            // Recreate even if the same Unity components survive a switch between save slots.
            SurvivalSession.Start(new TldGameApi(GameManager.GetHungerComponent()), GameStatePatches.StartingStoredCalories());
            try
            {
                var json = Data.Load();
                if (!string.IsNullOrEmpty(json))
                {
                    var state = JsonSerializer.Deserialize<BodyState>(json)
                        ?? throw new JsonException("SurvivalBody state was null.");
                    SurvivalSession.Instance.Simulation.Restore(state,
                        Math.Max(0, GameManager.GetHungerComponent().m_CurrentReserveCalories));
                    var hunger = GameManager.GetHungerComponent();
                    hunger.m_CurrentReserveCalories = Math.Min(hunger.m_CurrentReserveCalories, hunger.m_MaxReserveCalories);
                    // Legacy saves have no weight reference/history. Begin their
                    // configured starting weight now, then persist it in v4.
                    if (state.Version < 4) SurvivalSession.Instance.InitializeBodyMass();
                }
                CalorieExpenditureAdapter.RefreshCurrentRate();
                BodyEnergyAdapter.RefreshStarvationThreshold();
                maySave = true;
            }
            catch (Exception exception)
            {
                MelonLoader.MelonLogger.Error($"SurvivalBody state could not be restored; save writes are disabled for this load: {exception.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(SaveGameSystem), nameof(SaveGameSystem.SaveGlobalData))]
    private static class Save
    {
        private static void Postfix()
        {
            if (!maySave || !SurvivalSession.HasInstance) return;
            try
            {
                var json = JsonSerializer.Serialize(SurvivalSession.Instance.Simulation.Capture());
                if (!Data.Save(json)) MelonLoader.MelonLogger.Error("SurvivalBody state could not be saved.");
            }
            catch (Exception exception)
            {
                MelonLoader.MelonLogger.Error($"SurvivalBody state could not be saved: {exception.Message}");
            }
        }
    }
}
