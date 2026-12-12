namespace SurvivalBody.Mod;

// The sole usable energy deposit. Fullness never contributes to body mass.
public sealed class BodyEnergySimulation
{
    private double calories;
    public double Calories
    {
        get => calories;
        set => calories = double.IsFinite(value) ? Math.Max(0, value)
            : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public BodyMassState BodyMass { get; private set; }
    public double CurrentMassKg => BodyMass.CurrentMassKg(Calories);

    public BodyEnergySimulation(double startingCalories)
    {
        Calories = startingCalories;
        BodyMass = new() { StartingMassKg = 75, ReferenceEnergyKcal = Calories, Composition = new() };
    }

    public void SetBodyMass(BodyMassState state)
    {
        if (!BodyMassState.IsValid(state)) throw new ArgumentException("Invalid body mass state.", nameof(state));
        BodyMass = state.UpgradeComposition();
    }

    public void AddFood(double amount)
    {
        ValidateAmount(amount);
        Calories += amount;
    }

    // Return the unpaid demand, used to determine starvation damage and fuel strain.
    public double Spend(double amount)
    {
        ValidateAmount(amount);
        var unpaid = Math.Max(0, amount - Calories);
        Calories = Math.Max(0, Calories - amount);
        return unpaid;
    }

    private static void ValidateAmount(double amount)
    {
        if (!double.IsFinite(amount) || amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
    }
}
