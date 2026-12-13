using System.Globalization;
using Il2Cpp;
using Il2CppTLD.SaveState;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Game.UI.Gameplay;

// Read-only observations shared by the status panel and gameplay HUD.
internal static class BodyInfoStats
{
    internal const string BodyWarmthLabel = "BODY WARMTH MODIFIER";
    internal static readonly string[] Labels =
    {
        "BODY WEIGHT CHANGE", "AIR TEMPERATURE", "WINDCHILL",
        BodyWarmthLabel, "FEELS LIKE"
    };

    internal static string[] ReadValues()
    {
        var body = new BodyInfoReadout(SurvivalSession.Instance.BodyWeightChangeKg);
        var weather = GameManager.GetWeatherComponent();
        var freezing = GameManager.GetFreezingComponent();
        var warmth = SurvivalSession.Instance.GetBodyWarmthModifier();
        return new[]
        {
            body.WeightChangeText(CultureInfo.CurrentCulture),
            Temperature(weather.GetCurrentTemperature()), Temperature(weather.GetCurrentWindchill(), difference: true),
            ModOptions.Current.BodyThermoregulation
                ? Temperature(warmth, difference: true, showPlusSign: true) : "Off",
            Temperature(freezing.CalculateBodyTemperature())
        };
    }

    private static string Temperature(float value, bool difference = false, bool showPlusSign = false) =>
        TemperatureReadout.Format(value, SettingsState.Instance.m_Units == MeasurementUnits.Imperial,
            difference, showPlusSign, CultureInfo.CurrentCulture);
}
