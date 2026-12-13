namespace SurvivalBody.Mod;

// Gameplay rule for usable energy at consumption, not a change to the food item.
public static class FoodEnergyRules
{
    public static float ConditionFactor(float normalizedCondition) =>
        float.IsFinite(normalizedCondition) ? Math.Clamp(normalizedCondition, 0.1f, 1f) : 1f;
}
