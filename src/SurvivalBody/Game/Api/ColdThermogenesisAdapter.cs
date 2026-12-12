using Il2Cpp;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Game.Api;

internal static class ColdThermogenesisAdapter
{
    internal static float CurrentExtraRate { get; private set; }
    internal static void Reset() => CurrentExtraRate = 0;

    internal static float Calculate(float activityAndTowingRate)
    {
        Reset();
        if (!CalorieExpenditureAdapter.Enabled || !ModOptions.Current.ColdThermogenesis || GameManager.m_IsPaused)
            return 0;
        var freezing = GameManager.GetFreezingComponent();
        if (!freezing || !float.IsFinite(freezing.m_MaxFreezing) || freezing.m_MaxFreezing <= 0
            || !float.IsFinite(freezing.m_CurrentFreezing) || !float.IsFinite(activityAndTowingRate)) return 0;
        var session = SurvivalSession.Instance;
        // Remove metabolic warmth from this environmental input. Its production is
        // credited explicitly in the model, not credited twice through Feels Like.
        var environment = freezing.CalculateBodyTemperature() - session.GetMetabolicWarmthModifier();
        if (!float.IsFinite(environment) || !float.IsFinite(freezing.m_TemperatureFreezingStarts)) return 0;
        CurrentExtraRate = ColdThermogenesis.ExtraKcalPerHour(session.CurrentBodyMassKg,
            freezing.m_CurrentFreezing / freezing.m_MaxFreezing,
            freezing.m_TemperatureFreezingStarts - environment,
            activityAndTowingRate, CalorieExpenditureAdapter.StandingRate,
            CalorieExpenditureConfiguration.Profile.ColdThermogenesis);
        return CurrentExtraRate;
    }
}
