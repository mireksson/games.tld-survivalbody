using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SurvivalBody.Game.UI.Settings;

internal static class SettingsIntegration
{
    internal static void Install(HarmonyLib.Harmony harmony)
    {
        foreach (var type in typeof(SettingsIntegration).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(SettingsIntegration).Namespace
                && type.IsDefined(typeof(HarmonyPatch), false)))
            harmony.CreateClassProcessor(type).Patch();
    }

    // Adapted from ModSettingsMain: NGUI input fields require Unity's event system.
    internal static void OnSceneInitialized(string sceneName)
    {
        if (!sceneName.Contains("MainMenu", StringComparison.OrdinalIgnoreCase)) return;
        var camera = GameManager.GetMainCamera();
        if (!camera) return;
        if (!camera.gameObject.GetComponent<EventSystem>())
            camera.gameObject.AddComponent<EventSystem>();
        if (!camera.gameObject.GetComponent<StandaloneInputModule>())
            camera.gameObject.AddComponent<StandaloneInputModule>();
    }
}
