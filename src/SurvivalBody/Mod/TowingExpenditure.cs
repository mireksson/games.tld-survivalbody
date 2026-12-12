namespace SurvivalBody.Mod;

// Effective snow resistance includes the unsupported geometry of a dragged travois.
// These are calibration assumptions, not measurements of the game's snow surface.
internal sealed record TowingParameters
{
    public double ResistanceCoefficient { get; init; } = 0.20;
    public double MuscleEfficiency { get; init; } = 0.25;
    internal bool IsValid => double.IsFinite(ResistanceCoefficient) && ResistanceCoefficient >= 0
        && ResistanceCoefficient <= 2 && double.IsFinite(MuscleEfficiency)
        && MuscleEfficiency > 0 && MuscleEfficiency <= 1;
}

internal static class TowingExpenditure
{
    internal static double Calories(double totalMassKg, double horizontalMetres, double riseMetres, TowingParameters parameters)
    {
        if (!parameters.IsValid || !double.IsFinite(totalMassKg) || totalMassKg < 0
            || !double.IsFinite(horizontalMetres) || horizontalMetres < 0 || !double.IsFinite(riseMetres))
            throw new ArgumentOutOfRangeException(nameof(totalMassKg));
        // Descents never give calorie credits. Level resistance remains as a conservative braking proxy.
        var workJoules = totalMassKg * 9.80665
            * (parameters.ResistanceCoefficient * horizontalMetres + Math.Max(0, riseMetres));
        return workJoules / (4184 * parameters.MuscleEfficiency);
    }
}
