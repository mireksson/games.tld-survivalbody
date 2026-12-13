namespace SurvivalBody.Mod;

public static class FullnessRules
{
    public const float MinimumDepletionMultiplier = 0.75f;
    public const float MaximumDepletionMultiplier = 1.25f;
    public const float DefaultDepletionMultiplier = 1f;
    public const float ExtraCapacity = HungerRules.MaximumHungerCalories * 0.5f;
    public const float DefaultOvereatingFullnessCredit = 0.33f;
    public const float HardLimit = HungerRules.MaximumHungerCalories + ExtraCapacity;

    // Keep the displayed overflow band unchanged; only its food-to-fullness ratio varies.
    public static float AfterEating(float fullness, float foodCalories,
        float overeatingCredit = DefaultOvereatingFullnessCredit)
    {
        var normalFood = Math.Min(Math.Max(0, HungerRules.MaximumHungerCalories - fullness), Math.Max(0, foodCalories));
        var extraFood = Math.Max(0, foodCalories - normalFood);
        var credit = NormalizeCredit(overeatingCredit);
        return Math.Clamp(fullness + normalFood + extraFood * credit, 0, HardLimit);
    }

    // Native portion selection operates in food kcal, rather than satisfaction units.
    public static float NativeMealCapacity(float fullness, float fullnessLimit,
        float overeatingCredit = DefaultOvereatingFullnessCredit)
    {
        var credit = NormalizeCredit(overeatingCredit);
        // Zero means no fullness limit on second helpings. Keep native arithmetic
        // finite rather than dividing by zero or injecting infinity into Hunger.
        if (credit == 0 && fullnessLimit > HungerRules.MaximumHungerCalories) return float.MaxValue;
        var normalRoom = Math.Max(0, Math.Min(fullnessLimit, HungerRules.MaximumHungerCalories) - fullness);
        var extraRoom = Math.Max(0, fullnessLimit - Math.Max(fullness, HungerRules.MaximumHungerCalories));
        return fullness + normalRoom + (extraRoom > 0 ? extraRoom / credit : 0);
    }

    private static float NormalizeCredit(float credit) => float.IsFinite(credit)
        ? Math.Clamp(credit, 0, 1) : DefaultOvereatingFullnessCredit;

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
