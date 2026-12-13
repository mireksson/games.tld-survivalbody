using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.UI.Gameplay;

namespace SurvivalBody.Mod.Patches;

[HarmonyPatch(typeof(Panel_Rest), "UpdateButtonLegend")]
internal static class PredictHungerAfterRest
{
    private static void Postfix(Panel_Rest __instance) => ActivityPreviewViews.PredictHungerAfterRest.Postfix(__instance);
}

[HarmonyPatch(typeof(Panel_Rest), "Enable", new Type[] { typeof(bool) })]
internal static class ChangeRestHungerLabel
{
    private static void Postfix(Panel_Rest __instance) => ActivityPreviewViews.ChangeRestHungerLabel.Postfix(__instance);
}

[HarmonyPatch(typeof(Panel_BodyHarvest), "RefreshCalorieLabels")]
internal static class PredictHungerAfterBodyHarvest
{
    private static bool Prefix(Panel_BodyHarvest __instance) => ActivityPreviewViews.PredictHungerAfterBodyHarvest.Prefix(__instance);
}

[HarmonyPatch(typeof(Panel_BreakDown), "UpdateCurrentCaloriesLabel")]
internal static class DisableBreakDownUpdateCurrentCaloriesLabel
{
    private static bool Prefix(Panel_BreakDown __instance) => ActivityPreviewViews.DisableBreakDownUpdateCurrentCaloriesLabel.Prefix(__instance);
}

[HarmonyPatch(typeof(Panel_BreakDown), "UpdateEstimatedCaloriesBurnedLabel")]
internal static class DisableBreakDownUpdateEstimatedCaloriesBurnedLabel
{
    private static bool Prefix() => ActivityPreviewViews.DisableBreakDownUpdateEstimatedCaloriesBurnedLabel.Prefix();
}

[HarmonyPatch(typeof(Panel_IceFishing), "Enable")]
internal static class PredictHungerAfterIceFishingEnable
{
    private static void Postfix(Panel_IceFishing __instance, bool enable) => ActivityPreviewViews.PredictHungerAfterIceFishingEnable.Postfix(__instance, enable);
}

[HarmonyPatch(typeof(Panel_IceFishing), "UpdateCurrentCaloriesLabel")]
internal static class DisableIceFishingUpdateCurrentCaloriesLabel
{
    private static bool Prefix(Panel_IceFishing __instance) => ActivityPreviewViews.DisableIceFishingUpdateCurrentCaloriesLabel.Prefix(__instance);
}

[HarmonyPatch(typeof(Panel_IceFishing), "UpdateEstimatedCaloriesBurnedLabel")]
internal static class DisableIceFishingUpdateEstimatedCaloriesBurnedLabel
{
    private static bool Prefix() => ActivityPreviewViews.DisableIceFishingUpdateEstimatedCaloriesBurnedLabel.Prefix();
}

[HarmonyPatch(typeof(Panel_SnowShelterBuild), "Enable", new Type[] { typeof(bool) })]
internal static class SetSnowShelterBuildLabels
{
    private static void Postfix(Panel_SnowShelterBuild __instance) => ActivityPreviewViews.SetSnowShelterBuildLabels.Postfix(__instance);
}

[HarmonyPatch(typeof(Panel_SnowShelterBuild), "UpdateCurrentCaloriesLabel")]
internal static class DisableSnowShelterBuildUpdateCurrentCaloriesLabel
{
    private static bool Prefix(Panel_SnowShelterBuild __instance) => ActivityPreviewViews.DisableSnowShelterBuildUpdateCurrentCaloriesLabel.Prefix(__instance);
}

[HarmonyPatch(typeof(Panel_SnowShelterBuild), "UpdateEstimatedCaloriesBurnedLabel")]
internal static class DisableSnowShelterBuildUpdateEstimatedCaloriesBurnedLabel
{
    private static bool Prefix() => ActivityPreviewViews.DisableSnowShelterBuildUpdateEstimatedCaloriesBurnedLabel.Prefix();
}

[HarmonyPatch(typeof(Panel_SnowShelterInteract), "Enable", new Type[] { typeof(bool) })]
internal static class SetSnowShelterInteractLabels
{
    private static void Postfix(Panel_SnowShelterInteract __instance) => ActivityPreviewViews.SetSnowShelterInteractLabels.Postfix(__instance);
}

[HarmonyPatch(typeof(Panel_SnowShelterInteract), "UpdateCurrentCaloriesLabel")]
internal static class DisableSnowShelterInteractUpdateCurrentCaloriesLabel
{
    private static bool Prefix(Panel_SnowShelterInteract __instance) => ActivityPreviewViews.DisableSnowShelterInteractUpdateCurrentCaloriesLabel.Prefix(__instance);
}

[HarmonyPatch(typeof(Panel_SnowShelterInteract), "UpdateEstimatedCaloriesBurnedLabel")]
internal static class DisableSnowShelterInteractUpdateEstimatedCaloriesBurnedLabel
{
    private static bool Prefix() => ActivityPreviewViews.DisableSnowShelterInteractUpdateEstimatedCaloriesBurnedLabel.Prefix();
}
