using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.UI.Gameplay;

namespace SurvivalBody.Mod.Patches;

[HarmonyPatch(typeof(Panel_FirstAid), nameof(Panel_FirstAid.Enable), new[] { typeof(bool) })]
internal static class EnableBodyInfoPatch
{
    private static void Postfix(Panel_FirstAid __instance, bool __0) => BodyInfoPanel.AfterEnable(__instance, __0);
}

[HarmonyPatch(typeof(Panel_FirstAid), "RefreshStatusLabels")]
internal static class RefreshBodyInfoPatch
{
    private static void Postfix(Panel_FirstAid __instance)
    {
        HungerStatusViews.RefreshFirstAid(__instance);
        BodyInfoPanel.AfterRefresh(__instance);
    }
}
