using Il2Cpp;
using UnityEngine;

namespace SurvivalBody.Game.Api;

internal sealed class TldGameApi : IGameApi
{
    private readonly Hunger hunger;
    private float standingBurnPerHour;
    internal TldGameApi(Hunger hunger)
    {
        this.hunger = hunger;
        standingBurnPerHour = hunger.m_CalorieBurnPerHourStanding;
    }
    public bool IsAvailable => hunger;
    public bool IsPaused => GameManager.m_IsPaused;
    public bool IsDead => GameManager.GetPlayerManagerComponent().PlayerIsDead();
    public float ElapsedGameHours => GameManager.GetTimeOfDayComponent().GetTODHours(Time.deltaTime);
    public float ColdThermogenesisPerHour => CalorieExpenditureAdapter.Enabled
        && Mod.Options.ModOptions.Current.ColdThermogenesis ? ColdThermogenesisAdapter.CurrentExtraRate : 0;
    public float StandingCalorieBurnPerHour
    {
        get
        {
            if (CalorieExpenditureAdapter.Enabled) return CalorieExpenditureAdapter.StandingRate;
            var player = GameManager.GetPlayerManagerComponent();
            // This native method includes movement-dependent load even when passed
            // the standing rate. Sample at rest and retain that baseline while moving
            // or doing a more demanding stationary task (harvesting, for example).
            if (!player.PlayerIsWalking() && !player.PlayerIsSprinting())
            {
                var candidate = player.CalculateModifiedCalorieBurnRate(hunger.m_CalorieBurnPerHourStanding);
                if (hunger.GetCurrentCalorieBurnPerHour() <= candidate + 0.5f)
                    standingBurnPerHour = candidate;
            }
            return standingBurnPerHour;
        }
    }
    public bool IsWalking => GameManager.GetPlayerManagerComponent().PlayerIsWalking();
    public bool IsSprinting => GameManager.GetPlayerManagerComponent().PlayerIsSprinting();
    public bool IsClimbing => GameManager.GetPlayerManagerComponent().PlayerIsClimbing();
    public bool IsTowing => TravoisExpenditureAdapter.IsTowing;
    // Use the game's effective clothing bonus, so its condition/wetness adjustments
    // feed retention without applying a second wetness penalty of our own.
    public float EffectiveClothingWarmth => GameManager.GetPlayerManagerComponent().m_WarmthBonusFromClothing;
    public float NativeRunningWarmth => GameManager.GetFreezingComponent().GetTemperatureBonusFromRunning();
    public HungerReading ReadHunger(float? burnRate = null) => new(hunger.m_CurrentReserveCalories,
        Mod.FullnessRules.HardLimit, burnRate ?? hunger.GetCurrentCalorieBurnPerHour());
    public void SetHungerCalories(float calories) => hunger.m_CurrentReserveCalories = calories;
    public void ApplyStarvationDamage(float conditionChange) =>
        GameManager.GetConditionComponent().AddHealth(conditionChange, DamageSource.Starving);
}
