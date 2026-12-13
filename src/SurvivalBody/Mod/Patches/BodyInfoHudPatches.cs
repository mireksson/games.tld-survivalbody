using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.UI.Gameplay;

namespace SurvivalBody.Mod.Patches;

[HarmonyPatch(typeof(Panel_HUD), nameof(Panel_HUD.Update))]
internal static class RefreshStatsHudPatch
{
    private static void Postfix(Panel_HUD __instance) => BodyInfoHud.Refresh(__instance);
}

[HarmonyPatch(typeof(Panel_HUD), nameof(Panel_HUD.OnDestroy))]
internal static class DestroyStatsHudPatch
{
    private static void Prefix(Panel_HUD __instance) => BodyInfoHud.AfterDestroy(__instance);
}
