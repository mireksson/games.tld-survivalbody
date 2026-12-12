using MelonLoader;
using SurvivalBody.Game;
using SurvivalBody.Game.UI;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using SurvivalBody.Mod.Patches;

[assembly: MelonInfo(typeof(SurvivalBody.ModEntry), "SurvivalBody", "0.9.261212", "Mirek Marcinkowski (mireksson)")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: HarmonyDontPatchAll]

namespace SurvivalBody;

internal sealed class ModEntry : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("Initializing SurvivalBody hunger simulation and game integration.");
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
