using System.Globalization;

namespace SurvivalBody.Game.UI.Gameplay;

// Presentation data only; the engine supplies the calorie-to-weight result.
internal readonly record struct BodyInfoReadout(double? WeightChangeKg)
{
    internal static BodyInfoReadout Unavailable => new(null);

    internal string WeightChangeText(CultureInfo culture)
    {
        if (WeightChangeKg is not double kilograms || !double.IsFinite(kilograms))
            return "--";

        var rounded = Math.Round(kilograms, 1, MidpointRounding.AwayFromZero);
        // Avoid displaying '-0.0' for a small loss which rounds to zero.
        if (rounded == 0)
            rounded = 0;
        return rounded.ToString("+0.0;-0.0;0.0", culture) + " kg";
    }

}
