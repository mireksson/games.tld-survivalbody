using SurvivalBody.Mod;

#nullable disable
using Il2Cpp;
using UnityEngine;

namespace SurvivalBody.Game.UI.Gameplay;

/*
	 * Lots of very similar code here because Hinterland creates lots of almost identical GUIs - but all
	 * of them are just dissimilar enough that code can't be reused across different GUI classes...
	 */

internal static class ActivityPreviewViews
{

    // Panel_Rest

    internal static class PredictHungerAfterRest
    {
        private static HungerPrediction lastSimulation = new(0, 0);

        internal static void Postfix(Panel_Rest __instance)
        {
            if (!SurvivalSession.HasInstance) return;
            PlayerManager playerManager = GameManager.GetPlayerManagerComponent();
            Hunger hunger = GameManager.GetHungerComponent();

            float calorieBurnRate;
            if (__instance.m_ShowPassTime)
            {
                calorieBurnRate = playerManager.CalculateModifiedCalorieBurnRate(hunger.m_CalorieBurnPerHourStanding);
            }
            else
            {
                calorieBurnRate = playerManager.CalculateModifiedCalorieBurnRate(hunger.m_CalorieBurnPerHourSleeping);
            }

            if (!GameManager.GetPassTime().IsPassingTime())
                lastSimulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, __instance.m_SleepHours);
            var prediction = lastSimulation;

            UILabel storedCaloriesLabel = __instance.m_CalorieReservesLabel;
            double storedCalories = Math.Round(prediction.StoredCalories);
            storedCaloriesLabel.text = storedCalories.ToString();

            UILabel hungerPercentLabel = __instance.m_EstimatedCaloriesBurnedLabel.GetComponent<UILabel>();
            FullnessReadout.Set(hungerPercentLabel, prediction.HungerRatio);
            hungerPercentLabel.color = (prediction.HungerRatio >= HungerRules.StarvationThreshold) ? Color.white : __instance.m_NegativeTemperatureColor;
        }
    }

    internal static class ChangeRestHungerLabel
    {

        internal static void Postfix(Panel_Rest __instance)
        {
            if (!SurvivalSession.HasInstance) return;

            Transform parentTransform = __instance.m_EstimatedCaloriesBurnedLabel.transform.parent;
            GameObject gameObject = parentTransform.Find("Label_CaloriesBurned").gameObject;
            UILocalize localize = gameObject.GetComponent<UILocalize>();
            FullnessReadout.SetHeading(localize);
        }
    }

    // Panel_BodyHarvest

    internal static class PredictHungerAfterBodyHarvest
    {
        internal static bool Prefix(Panel_BodyHarvest __instance)
        {
            if (!SurvivalSession.HasInstance) return true;
            float origBurnRate = GameManager.GetHungerComponent().m_CalorieBurnPerHourHarvestingCarcass;
            float calorieBurnRate = GameManager.GetPlayerManagerComponent().CalculateModifiedCalorieBurnRate(origBurnRate);

            UILabel targetLabel = null;
            float hours = 0;

            if (__instance.IsTabHarvestSelected())
            {
                targetLabel = __instance.m_Label_EstimatedCalories;
                hours = __instance.GetHarvestDurationMinutes() / 60f;
            }
            else if (__instance.IsTabQuarterSelected())
            {
                targetLabel = __instance.m_Label_EstimatedCalories;
                hours = __instance.GetQuarterDurationMinutes() / 60f;
            }

            HungerPrediction simulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, hours);
            if (targetLabel != null)
                FullnessReadout.Set(targetLabel, simulation.HungerRatio, suffix: " FULLNESS");

            __instance.m_Label_CurrentCalories.text = Localization.Get("GAMEPLAY_CalorieStore");
            double storedCalories = Math.Round(simulation.StoredCalories);
            __instance.m_Label_CurrentCaloriesAmount.text = storedCalories.ToString();

            return false;
        }
    }

    // Panel_BreakDown

    private static void UpdateBreakDownPanel(Panel_BreakDown panel)
    {
        float hours = panel.m_DurationHours;
        float origBurnRate = GameManager.GetHungerComponent().m_CalorieBurnPerHourBreakingDown;
        float calorieBurnRate = GameManager.GetPlayerManagerComponent().CalculateModifiedCalorieBurnRate(origBurnRate);
        HungerPrediction simulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, hours);

        panel.m_CurrentCaloriesLabel.text = Localization.Get("GAMEPLAY_CalorieStore");
        UILabel calorieStoreLabel = panel.m_CurrentCaloriesValLabel;
        double storedCalories = Math.Round(simulation.StoredCalories);
        calorieStoreLabel.text = storedCalories.ToString();
        calorieStoreLabel.UpdateAnchors();

        FullnessReadout.Set(panel.m_BreakdownInfo.m_EstimatedCaloriesBurnedLabel, simulation.HungerRatio, suffix: " FULLNESS");
    }

    internal static class DisableBreakDownUpdateCurrentCaloriesLabel
    {
        internal static bool Prefix(Panel_BreakDown __instance)
        {
            if (!SurvivalSession.HasInstance) return true;
            UpdateBreakDownPanel(__instance);
            return false;
        }
    }

    internal static class DisableBreakDownUpdateEstimatedCaloriesBurnedLabel
    {
        internal static bool Prefix()
        {
            if (!SurvivalSession.HasInstance) return true;
            return false;
        }
    }

    // Panel_IceFishing

    private static void UpdateIceFishingPanel(Panel_IceFishing panel)
    {
        int hours = panel.m_HoursToFish;
        float origBurnRate = GameManager.GetHungerComponent().m_CalorieBurnPerHourStanding;
        float calorieBurnRate = GameManager.GetPlayerManagerComponent().CalculateModifiedCalorieBurnRate(origBurnRate);
        HungerPrediction simulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, hours);

        UILabel calorieStoreLabel = panel.m_CurrentCaloriesLabel.GetComponent<UILabel>();
        double storedCalories = Math.Round(simulation.StoredCalories);
        calorieStoreLabel.text = Localization.Get("GAMEPLAY_CalorieStore") + ": " + storedCalories.ToString();

        UILabel hungerLabel = panel.m_EstimatedCaloriesBurnedLabel.GetComponent<UILabel>();
        FullnessReadout.Set(hungerLabel, simulation.HungerRatio, prefix: "FULLNESS: ");
    }

    internal static class PredictHungerAfterIceFishingEnable
    {
        internal static void Postfix(Panel_IceFishing __instance, bool enable)
        {
            if (!SurvivalSession.HasInstance) return;
            if (enable)
            {
                UpdateIceFishingPanel(__instance);
            }
        }
    }

    internal static class DisableIceFishingUpdateCurrentCaloriesLabel
    {
        internal static bool Prefix(Panel_IceFishing __instance)
        {
            if (!SurvivalSession.HasInstance) return true;
            UpdateIceFishingPanel(__instance);
            return false;
        }
    }

    internal static class DisableIceFishingUpdateEstimatedCaloriesBurnedLabel
    {
        internal static bool Prefix()
        {
            if (!SurvivalSession.HasInstance) return true;
            return false;
        }
    }

    // Panel_SnowShelterBuild

    internal static class SetSnowShelterBuildLabels
    {

        internal static void Postfix(Panel_SnowShelterBuild __instance)
        {
            if (!SurvivalSession.HasInstance) return;

            UILocalize calorieStoreHeader = __instance.m_CurrentCaloriesLabel.GetComponent<UILocalize>();
            calorieStoreHeader.key = "GAMEPLAY_CalorieStore";

            Transform estimatedCaloriesHeader = __instance.m_EstimatedCaloriesBurnedLabel.transform.parent.Find("Header");
            UILocalize localize = estimatedCaloriesHeader.GetComponent<UILocalize>();
            FullnessReadout.SetHeading(localize);
        }
    }

    private static void UpdateSnowShelterBuildPanel(Panel_SnowShelterBuild panel)
    {
        float hours = panel.m_DurationHours;
        float origBurnRate = GameManager.GetHungerComponent().m_CalorieBurnPerHourBuildingSnowShelter;
        float calorieBurnRate = GameManager.GetPlayerManagerComponent().CalculateModifiedCalorieBurnRate(origBurnRate);
        HungerPrediction simulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, hours);

        UILabel calorieStoreLabel = panel.m_CurrentCaloriesValLabel.GetComponent<UILabel>();
        double storedCalories = Math.Round(simulation.StoredCalories);
        calorieStoreLabel.text = storedCalories.ToString();

        UILabel hungerLabel = panel.m_EstimatedCaloriesBurnedLabel.GetComponent<UILabel>();
        FullnessReadout.Set(hungerLabel, simulation.HungerRatio);
    }

    internal static class DisableSnowShelterBuildUpdateCurrentCaloriesLabel
    {
        internal static bool Prefix(Panel_SnowShelterBuild __instance)
        {
            if (!SurvivalSession.HasInstance) return true;
            UpdateSnowShelterBuildPanel(__instance);
            return false;
        }
    }

    internal static class DisableSnowShelterBuildUpdateEstimatedCaloriesBurnedLabel
    {
        internal static bool Prefix()
        {
            if (!SurvivalSession.HasInstance) return true;
            return false;
        }
    }

    // Panel_SnowShelterInteract

    internal static class SetSnowShelterInteractLabels
    {

        internal static void Postfix(Panel_SnowShelterInteract __instance)
        {
            if (!SurvivalSession.HasInstance) return;

            UILocalize calorieStoreHeader = __instance.m_CurrentCaloriesLabel.GetComponent<UILocalize>();
            calorieStoreHeader.key = "GAMEPLAY_CalorieStore";

            Transform estimatedCaloriesHeader = __instance.m_EstimatedCaloriesBurnedLabel.transform.parent.Find("Header");
            UILocalize localize = estimatedCaloriesHeader.GetComponent<UILocalize>();
            FullnessReadout.SetHeading(localize);
        }
    }

    private static void UpdateSnowShelterInteractPanel(Panel_SnowShelterInteract panel)
    {
        float hours = panel.GetTaskDurationInHours();
        float origBurnRate = panel.GetCalorieBurnRate();
        float calorieBurnRate = GameManager.GetPlayerManagerComponent().CalculateModifiedCalorieBurnRate(origBurnRate);
        HungerPrediction simulation = SurvivalSession.Instance.SimulateHungerBar(calorieBurnRate, hours);

        UILabel calorieStoreLabel = panel.m_CurrentCaloriesValLabel.GetComponent<UILabel>();
        double storedCalories = Math.Round(simulation.StoredCalories);
        calorieStoreLabel.text = storedCalories.ToString();

        UILabel hungerLabel = panel.m_EstimatedCaloriesBurnedLabel.GetComponent<UILabel>();
        FullnessReadout.Set(hungerLabel, simulation.HungerRatio);
    }

    internal static class DisableSnowShelterInteractUpdateCurrentCaloriesLabel
    {
        internal static bool Prefix(Panel_SnowShelterInteract __instance)
        {
            if (!SurvivalSession.HasInstance) return true;
            UpdateSnowShelterInteractPanel(__instance);
            return false;
        }
    }

    internal static class DisableSnowShelterInteractUpdateEstimatedCaloriesBurnedLabel
    {
        internal static bool Prefix()
        {
            if (!SurvivalSession.HasInstance) return true;
            return false;
        }
    }
}
