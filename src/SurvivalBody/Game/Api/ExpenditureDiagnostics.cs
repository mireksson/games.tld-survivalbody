using Il2Cpp;
using SurvivalBody.Mod;

namespace SurvivalBody.Game.Api;

// Optional live diagnostics, enabled by the existing survivalbody.debug marker.
// Observations only: never advance time or alter energy, mass, activity or controls.
internal static class ExpenditureDiagnostics
{
    private static SurvivalSession? session;
    private static double hours;
    private static double lastReport;
    private static double initialEnergy;
    private static double integratedBurn;
    private static string? previousActivity;

    internal static void Observe()
    {
        if (!DebugHelper.IsEnabled || !SurvivalSession.HasInstance || GameManager.m_IsPaused) return;
        var current = SurvivalSession.Instance;
        var hunger = GameManager.GetHungerComponent();
        var player = GameManager.GetPlayerManagerComponent();
        var energy = current.StoredCalories;
        var activity = player.PlayerIsSleeping() ? "sleeping" : player.PlayerIsClimbing() ? "climbing"
            : player.PlayerIsSprinting() ? "running" : player.PlayerIsWalking() ? "walking" : "standing/task";
        var deltaHours = GameManager.GetTimeOfDayComponent().GetTODHours(UnityEngine.Time.deltaTime);
        if (session != current)
        {
            session = current;
            hours = lastReport = integratedBurn = 0;
            initialEnergy = energy;
            previousActivity = null;
            deltaHours = 0;
        }
        hours += deltaHours;
        var rate = hunger.GetCurrentCalorieBurnPerHour();
        integratedBurn += rate * deltaHours;
        if (activity == previousActivity && hours - lastReport < 1d / 60) return;
        DebugHelper.Log(FormattableString.Invariant(
            $"Expenditure: activity={activity}, hours={hours:F6}, burn={rate:F6} kcal/h, totalEnergy={energy:F6} kcal, fullness={hunger.m_CurrentReserveCalories:F6}, spent={initialEnergy - energy:F6} kcal, integratedBurn={integratedBurn:F6} kcal, mass={current.CurrentBodyMassKg:F9} kg, weightChange={current.BodyWeightChangeKg:F9} kg, accumulator={hunger.m_ReserveCaloriesAccumulator:F6} kcal, towLoad={TravoisExpenditureAdapter.CurrentLoadKg:F3} kg, towBurn={TravoisExpenditureAdapter.CurrentExtraRate:F3} kcal/h, coldBurn={ColdThermogenesisAdapter.CurrentExtraRate:F3} kcal/h, enabled={CalorieExpenditureAdapter.Enabled}."));
        previousActivity = activity;
        lastReport = hours;
    }
}

