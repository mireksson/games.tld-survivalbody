using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.UI.Gameplay;

namespace SurvivalBody.Mod.Patches;

[HarmonyPatch(typeof(GenericStatusBarSpawner), nameof(GenericStatusBarSpawner.Awake))]
internal static class SetRedLevelAndSprites
{
    private static void Postfix(GenericStatusBarSpawner __instance) => HungerStatusViews.SetRedLevelAndSprites.Postfix(__instance);
}

[HarmonyPatch(typeof(StatusBar), nameof(StatusBar.Update))]
internal static class SetStatusBarVisuals
{
    private static void Postfix(StatusBar __instance) => HungerStatusViews.SetStatusBarVisuals.Postfix(__instance);
}

[HarmonyPatch(typeof(StatusBar), nameof(StatusBar.GetRateOfChange))]
internal static class FixHungerStatusArrows
{
    private static bool Prefix(StatusBar __instance, ref float __result) => HungerStatusViews.FixHungerStatusArrows.Prefix(__instance, ref __result);
}

