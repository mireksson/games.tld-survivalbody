namespace SurvivalBody.Mod;

public static class FullnessRules
{
    public const float ExtraCapacity = HungerRules.MaximumHungerCalories * 0.5f;
    public const float HardLimit = HungerRules.MaximumHungerCalories + ExtraCapacity;

    public static float NormalFill(float calories) =>
        Math.Clamp(calories / HungerRules.MaximumHungerCalories, 0, 1);

    public static float OverflowFill(float calories) =>
        Math.Clamp((calories - HungerRules.MaximumHungerCalories) / ExtraCapacity, 0, 1);
    // Allow a second helping despite the small expenditure between clicks.
    public const float SecondHelpingTolerance = 5f;
    public const float SecondHelpingResetCalories = 2400f;

    public static float MealLimit(float calories, bool finishedNormalMeal = false) =>
        calories >= HungerRules.MaximumHungerCalories - SecondHelpingTolerance
            || (finishedNormalMeal && calories >= SecondHelpingResetCalories)
            ? HardLimit : HungerRules.MaximumHungerCalories;
}
