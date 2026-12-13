namespace SurvivalBody.Mod;

// A parallel satiety indicator, measured in calorie-equivalent units, not stored energy.
public sealed class FullnessSimulation
{
    public float Spend(float fullness, float capacity, double expenditure,
        float depletionMultiplier = FullnessRules.DefaultDepletionMultiplier)
    {
        if (!float.IsFinite(fullness) || !float.IsFinite(capacity) || capacity <= 0
            || !double.IsFinite(expenditure) || expenditure < 0
            || !float.IsFinite(depletionMultiplier)
            || depletionMultiplier < FullnessRules.MinimumDepletionMultiplier
            || depletionMultiplier > FullnessRules.MaximumDepletionMultiplier)
            throw new ArgumentOutOfRangeException(nameof(expenditure));
        return (float)Math.Clamp(fullness - expenditure * depletionMultiplier, 0, capacity);
    }
}
