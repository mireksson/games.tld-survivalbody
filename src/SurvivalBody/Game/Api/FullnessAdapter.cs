using Il2Cpp;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;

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
        BodyEnergyAdapter.EndFoodConsumption();
    }

    internal static void BeginMeal()
    {
        var hunger = GameManager.GetHungerComponent();
        if (hunger.m_CurrentReserveCalories < FullnessRules.SecondHelpingResetCalories)
            finishedNormalMeal = false;
        mealLimit = FullnessRules.MealLimit(hunger.m_CurrentReserveCalories, finishedNormalMeal);
        hunger.m_MaxReserveCalories = FullnessRules.NativeMealCapacity(hunger.m_CurrentReserveCalories,
            mealLimit.Value, ModOptions.Current.OvereatingFullnessFactor);
        DebugHelper.Log($"Fullness meal: start={hunger.m_CurrentReserveCalories:F3}, target={mealLimit:F3} kcal.");
    }

    internal static void RestoreCapacity()
    {
        var hunger = GameManager.GetHungerComponent();
        hunger.m_MaxReserveCalories = ModOptions.Current.OvereatingFullnessFactor == 0
            ? float.MaxValue : FullnessRules.HardLimit;
    }

    internal static void EndMeal()
    {
        var hunger = GameManager.GetHungerComponent();
        DebugHelper.Log($"Fullness meal ended: calories={hunger.m_CurrentReserveCalories:F3}, target={mealLimit:F3} kcal.");
        finishedNormalMeal = hunger.m_CurrentReserveCalories >=
            HungerRules.MaximumHungerCalories - FullnessRules.SecondHelpingTolerance;
        mealLimit = null;
        RestoreCapacity();
        BodyEnergyAdapter.EndFoodConsumption();
    }

    internal static void BeginNativeUpdate(Hunger hunger)
    {
        if (mealLimit.HasValue && hunger.IsEatingInProgress())
            hunger.m_MaxReserveCalories = FullnessRules.NativeMealCapacity(hunger.m_CurrentReserveCalories,
                mealLimit.Value, ModOptions.Current.OvereatingFullnessFactor);
    }
}
