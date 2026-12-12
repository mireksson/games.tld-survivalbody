using Il2Cpp;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;

namespace SurvivalBody.Game.Api;

// Game update remapping stays here. Native activity selection and time integration
// remain responsible for spending calories; this adapter supplies their base rates.
internal static class CalorieExpenditureAdapter
{
    private sealed record RateField(MetabolicActivity Activity, Func<Hunger, float> Read, Action<Hunger, float> Write);
    private static readonly RateField[] Fields =
    {
        new(MetabolicActivity.Sleeping, h => h.m_CalorieBurnPerHourSleeping, (h, v) => h.m_CalorieBurnPerHourSleeping = v),
        new(MetabolicActivity.Standing, h => h.m_CalorieBurnPerHourStanding, (h, v) => h.m_CalorieBurnPerHourStanding = v),
        new(MetabolicActivity.Walking, h => h.m_CalorieBurnPerHourWalking, (h, v) => h.m_CalorieBurnPerHourWalking = v),
        new(MetabolicActivity.Sprinting, h => h.m_CalorieBurnPerHourSprinting, (h, v) => h.m_CalorieBurnPerHourSprinting = v),
        new(MetabolicActivity.BreakingDown, h => h.m_CalorieBurnPerHourBreakingDown, (h, v) => h.m_CalorieBurnPerHourBreakingDown = v),
        new(MetabolicActivity.BuildingSnowShelter, h => h.m_CalorieBurnPerHourBuildingSnowShelter, (h, v) => h.m_CalorieBurnPerHourBuildingSnowShelter = v),
        new(MetabolicActivity.RepairingSnowShelter, h => h.m_CalorieBurnPerHourRepairingSnowShelter, (h, v) => h.m_CalorieBurnPerHourRepairingSnowShelter = v),
        new(MetabolicActivity.DismantlingSnowShelter, h => h.m_CalorieBurnPerHourDismantlingSnowShelter, (h, v) => h.m_CalorieBurnPerHourDismantlingSnowShelter = v),
        new(MetabolicActivity.HarvestingCarcass, h => h.m_CalorieBurnPerHourHarvestingCarcass, (h, v) => h.m_CalorieBurnPerHourHarvestingCarcass = v),
        new(MetabolicActivity.Climbing, h => h.m_CalorieBurnPerHourClimbing, (h, v) => h.m_CalorieBurnPerHourClimbing = v)
    };
    private static Hunger? mappedHunger;
    private static float[]? originalRates;
    internal static bool Enabled => ModOptions.Current is not null
        && ModOptions.Current.RealisticCalorieExpenditure && SurvivalSession.HasInstance;

    internal static void Refresh()
    {
        if (!Enabled) { Restore(); return; }
        var hunger = GameManager.GetHungerComponent();
        if (!hunger) return;
        if (mappedHunger != hunger || originalRates is null)
        {
            Restore();
            mappedHunger = hunger;
            originalRates = Fields.Select(field => field.Read(hunger)).ToArray();
        }
        foreach (var field in Fields)
            field.Write(hunger, Rate(field.Activity));
    }

    internal static void Restore()
    {
        if (mappedHunger && originalRates is not null)
            for (var index = 0; index < Fields.Length; index++) Fields[index].Write(mappedHunger!, originalRates[index]);
        mappedHunger = null;
        originalRates = null;
        TravoisExpenditureAdapter.Reset();
        ColdThermogenesisAdapter.Reset();
    }

    internal static void RefreshCurrentRate()
    {
        Refresh();
        if (SurvivalSession.HasInstance) GameManager.GetPlayerManagerComponent().UpdateCalorieBurnRate();
    }

    internal static float Rate(MetabolicActivity activity) => CalorieExpenditureProfile.ScaleRate(
        ModOptions.Current.RateAt75Kg(activity), SurvivalSession.Instance.CurrentBodyMassKg);

    internal static float StandingRate => Rate(MetabolicActivity.Standing);
}
