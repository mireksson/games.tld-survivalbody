using MelonLoader;
using SurvivalBody.Game;
using SurvivalBody.Game.UI.Gameplay;
using SurvivalBody.Game.UI.Settings;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using SurvivalBody.Mod.Patches;

[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: HarmonyDontPatchAll]

namespace SurvivalBody;

internal sealed class ModEntry : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("Initializing SurvivalBody hunger simulation and game integration.");
        Game.Persistence.PersistenceIntegration.Install(HarmonyInstance);
        Game.UI.Settings.SettingsIntegration.Install(HarmonyInstance);
        FoodCalorieConfiguration.Initialize(LoggerInstance);
        CalorieExpenditureConfiguration.Initialize(LoggerInstance);
        ModOptions.Initialize();
        DebugHelper.Init();
        BodyInfoPanel.Initialize(LoggerInstance);
        BodyInfoHud.Initialize(LoggerInstance);
        GameIntegration.Install(HarmonyInstance, LoggerInstance);
    }

    public override void OnDeinitializeMelon()
    {
        HarmonyInstance.UnpatchSelf();
        Game.Api.CalorieExpenditureAdapter.Restore();
        BodyInfoPanel.RestoreAll();
        BodyInfoHud.Restore();
        SurvivalSession.Reset();
    }

    public override void OnUpdate() => ThermoregulationSettingsView.Refresh();

    public override void OnLateInitializeMelon() => Game.Persistence.PersistenceIntegration.LoadProfile();

    public override void OnApplicationQuit() => Game.Persistence.PersistenceIntegration.SaveProfile();

    public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        => Game.UI.Settings.SettingsIntegration.OnSceneInitialized(sceneName);

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Game.Api.TravoisExpenditureAdapter.Reset();
        Game.Api.ColdThermogenesisAdapter.Reset();
        if (sceneName.Contains("MainMenu", StringComparison.OrdinalIgnoreCase))
        {
            Game.Api.CalorieExpenditureAdapter.Restore();
            BodyInfoHud.Restore();
            SurvivalSession.Reset();
            SessionPersistence.Reset();
            DebugInfoReadout.Clear();
        }
    }
}

internal static class ModIdentity
{
    internal const string ModName = "SurvivalBody";
}
