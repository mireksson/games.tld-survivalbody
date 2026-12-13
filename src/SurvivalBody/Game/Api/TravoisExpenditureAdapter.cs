using Il2Cpp;
using Il2CppTLD.BigCarry;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using UnityEngine;

namespace SurvivalBody.Game.Api;

internal static class TravoisExpenditureAdapter
{
    private static TravoisBigCarryItem? previousItem;
    private static Vector3 previousPosition;
    private static int previousFrame = -1;
    internal static float CurrentExtraRate { get; private set; }
    internal static double CurrentLoadKg { get; private set; }

    // Activity classification must work even when realistic expenditure is disabled,
    // and before the first distance sample produces a towing calorie rate.
    internal static bool IsTowing
    {
        get
        {
            var system = BigCarrySystem.Instance;
            return system && system.CarriedItem?.TryCast<TravoisBigCarryItem>() != null;
        }
    }

    internal static void Reset()
    {
        previousItem = null;
        previousFrame = -1;
        CurrentExtraRate = 0;
        CurrentLoadKg = 0;
    }

    internal static float SampleRate()
    {
        var player = GameManager.GetPlayerManagerComponent();
        var system = BigCarrySystem.Instance;
        var item = system ? system.CarriedItem?.TryCast<TravoisBigCarryItem>() : null;
        if (!CalorieExpenditureAdapter.Enabled || GameManager.m_IsPaused || !player || !item
            || player.PlayerIsSleeping() || player.PlayerIsClimbing()
            || (!player.PlayerIsWalking() && !player.PlayerIsSprinting()))
        {
            Reset();
            return 0;
        }
        if (previousFrame == Time.frameCount && previousItem == item) return CurrentExtraRate;

        var position = item!.GetPlayerPosition();
        var delta = position - previousPosition;
        var continuous = previousItem == item && previousFrame == Time.frameCount - 1;
        previousPosition = position;
        previousItem = item;
        previousFrame = Time.frameCount;
        CurrentExtraRate = 0;
        // Deployed gear can be absent until PrepareGearItem runs. Its standard folded
        // game weight is 1 kg; use the live native weight whenever it is available.
        var gear = item.m_TravoisGearItem;
        var container = item.Container;
        CurrentLoadKg = container ? (gear ? gear.WeightKG.ToQuantity(1) : 1)
            + container.GetTotalWeightKG().ToQuantity(1) : 0;
        var hours = GameManager.GetTimeOfDayComponent().GetTODHours(Time.deltaTime);
        // Discontinuous movement is a load/transition/teleport, not towing work.
        if (!continuous || hours <= 0 || hours > 1f / 60 || Time.deltaTime <= 0
            || delta.magnitude > 10 * Time.deltaTime || CurrentLoadKg <= 0) return 0;
        var horizontal = Math.Sqrt(delta.x * delta.x + delta.z * delta.z);
        var calories = TowingExpenditure.Calories(CurrentLoadKg, horizontal, delta.y,
            CalorieExpenditureConfiguration.Profile.Towing);
        // Convert distance-based work to kcal per GAME hour, so native time integration
        // spends this work once. Accelerated time must not multiply the energy per metre.
        CurrentExtraRate = (float)Math.Min(float.MaxValue, calories / hours);
        return CurrentExtraRate;
    }
}
