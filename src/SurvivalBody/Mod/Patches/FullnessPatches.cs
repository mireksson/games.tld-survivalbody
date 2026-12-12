using HarmonyLib;
using Il2Cpp;
using SurvivalBody.Game.Api;

namespace SurvivalBody.Mod.Patches;

[HarmonyPatch(typeof(Hunger), nameof(Hunger.UpdateCalorieReserves))]
internal static class ApplyMealCapacity
{
    private static void Prefix(Hunger __instance, out BodyEnergyAdapter.NativeStep? __state)
    {
        FullnessAdapter.BeginNativeUpdate(__instance);
        __state = BodyEnergyAdapter.Begin(__instance);
    }
    private static void Postfix(Hunger __instance, BodyEnergyAdapter.NativeStep? __state) =>
        BodyEnergyAdapter.Complete(__instance, __state);
    private static void Finalizer(Hunger __instance, BodyEnergyAdapter.NativeStep? __state)
    {
        BodyEnergyAdapter.End(__instance, __state);
        FullnessAdapter.RestoreCapacity();
    }
}
