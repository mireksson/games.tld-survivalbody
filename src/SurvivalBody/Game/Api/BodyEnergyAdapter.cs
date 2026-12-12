using Il2Cpp;
using SurvivalBody.Mod;

namespace SurvivalBody.Game.Api;

// Observe the native food portion actually consumed, including interrupted meals.
// Preserve native eating, thirst, food effects and risks; replace only energy accounting.
internal static class BodyEnergyAdapter
{
    internal sealed record NativeStep(float BurnRate, float FoodRemaining);
    internal static bool IsUpdating { get; private set; }

    internal static NativeStep? Begin(Hunger hunger)
    {
        if (!SurvivalSession.HasInstance || GameManager.m_IsPaused) return null;
        var step = new NativeStep(hunger.m_CurrentCalorieBurnPerHour, Math.Max(0, hunger.m_CaloriesLeftToAdd));
        IsUpdating = true;
        // The engine debits both fullness and reserves using the restored rate afterwards.
        hunger.m_CurrentCalorieBurnPerHour = 0;
        return step;
    }

    internal static void Complete(Hunger hunger, NativeStep? step)
    {
        if (step is null) return;
        var consumed = Math.Max(0, step.FoodRemaining - Math.Max(0, hunger.m_CaloriesLeftToAdd));
        if (consumed > 0) SurvivalSession.Instance.Simulation.AddFoodEnergy(consumed);
    }

    internal static void End(Hunger hunger, NativeStep? step)
    {
        if (step is null) return;
        hunger.m_CurrentCalorieBurnPerHour = step.BurnRate;
        IsUpdating = false;
    }

    internal static void RefreshStarvationThreshold()
    {
        if (!SurvivalSession.HasInstance) return;
        // Also works for native callers with an inlined IsStarving check.
        GameManager.GetHungerComponent().m_StarvingCalorieThreshold =
            SurvivalSession.Instance.StoredCalories > 0 ? -1 : FullnessRules.HardLimit + 1;
    }
}
