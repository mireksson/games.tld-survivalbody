namespace SurvivalBody.Game.Api;

internal readonly record struct HungerReading(float Calories, float Capacity, float BurnPerHour);

// Plain observations and operations. No Unity, IL2CPP, Harmony or MelonLoader types cross this contract.
internal interface IGameApi
{
    bool IsAvailable { get; }
    bool IsPaused { get; }
    bool IsDead { get; }
    float ElapsedGameHours { get; }
    float StandingCalorieBurnPerHour { get; }
    float ColdThermogenesisPerHour { get; }
    bool IsWalking { get; }
    bool IsSprinting { get; }
    bool IsClimbing { get; }
    bool IsTowing { get; }
    float NativeRunningWarmth { get; }
    float EffectiveClothingWarmth { get; }
    HungerReading ReadHunger(float? burnRate = null);
    void SetHungerCalories(float calories);
    void ApplyStarvationDamage(float conditionChange);
}
