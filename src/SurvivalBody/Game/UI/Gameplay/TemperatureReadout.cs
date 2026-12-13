using System.Globalization;

namespace SurvivalBody.Game.UI.Gameplay;

internal static class TemperatureReadout
{
    internal static string Format(float celsius, bool fahrenheit, bool difference,
        bool showPlusSign, CultureInfo culture)
    {
        if (!float.IsFinite(celsius)) return "--";
        double value = celsius;
        if (fahrenheit) value = value * 1.8 + (difference ? 0 : 32);
        value = Math.Round(value, 1, MidpointRounding.AwayFromZero);
        if (value == 0) value = 0; // Suppress negative zero after rounding.
        var sign = showPlusSign && value > 0 ? "+" : "";
        return sign + value.ToString("F1", culture) + (fahrenheit ? "°F" : "°C");
    }
}
