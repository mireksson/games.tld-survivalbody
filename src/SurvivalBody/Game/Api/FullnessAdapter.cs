using Il2Cpp;
using SurvivalBody.Mod;

namespace SurvivalBody.Game.Api;

// Keep native eligibility checks, portion accounting, drinking effects and eating risks.
// Only the capacity used for this eating action changes.
internal static class FullnessAdapter
{
    private static float? mealLimit;
    private static bool finishedNormalMeal;
    internal static void Reset()
    {
        mealLimit = null;
        finishedNormalMeal = false;
    }

    internal static void BeginMeal()
    {
        var hunger = GameManager.GetHungerComponent();
        if (hunger.m_CurrentReserveCalories < FullnessRules.SecondHelpingResetCalories)
            finishedNormalMeal = false;
        mealLimit = FullnessRules.MealLimit(hunger.m_CurrentReserveCalories, finishedNormalMeal);
        hunger.m_MaxReserveCalories = mealLimit.Value;
        DebugHelper.Log($"Fullness meal: start={hunger.m_CurrentReserveCalories:F3}, target={mealLimit:F3} kcal.");
    }

    internal static void RestoreCapacity() =>
        GameManager.GetHungerComponent().m_MaxReserveCalories = FullnessRules.HardLimit;

    internal static void EndMeal()
    {
        var hunger = GameManager.GetHungerComponent();
        DebugHelper.Log($"Fullness meal ended: calories={hunger.m_CurrentReserveCalories:F3}, target={mealLimit:F3} kcal.");
        finishedNormalMeal = hunger.m_CurrentReserveCalories >=
            HungerRules.MaximumHungerCalories - FullnessRules.SecondHelpingTolerance;
        mealLimit = null;
        RestoreCapacity();
    }

    internal static void BeginNativeUpdate(Hunger hunger)
    {
        if (mealLimit.HasValue && hunger.IsEatingInProgress())
            hunger.m_MaxReserveCalories = mealLimit.Value;
    }
}
