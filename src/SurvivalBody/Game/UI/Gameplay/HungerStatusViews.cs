using SurvivalBody.Mod;

#nullable disable
using Il2Cpp;

namespace SurvivalBody.Game.UI.Gameplay;

internal static class HungerStatusViews
{
    internal static void RefreshFirstAid(Panel_FirstAid panel)
    {
        if (!SurvivalSession.HasInstance) return;
        var hunger = GameManager.GetHungerComponent();
        var ratio = Math.Clamp(hunger.m_CurrentReserveCalories / HungerRules.MaximumHungerCalories, 0, 1);
        FullnessReadout.Set(panel.m_HungerPercentLabel, hunger.m_CurrentReserveCalories / HungerRules.MaximumHungerCalories);
        var starving = SurvivalSession.Instance.StoredCalories <= 0;
        panel.m_HungerPercentLabel.color = starving ? panel.m_PoorHealthStatusColor : UnityEngine.Color.white;
        panel.m_HungerStatusLabel.color = starving ? panel.m_PoorHealthStatusColor : InterfaceManager.m_FirstAidBuffColor;
        var thresholds = new[] { HungerRules.StarvationThreshold, HungerRules.MalnourishedThreshold,
            HungerRules.PeckishThreshold, HungerRules.WellFedThreshold };
        var level = starving ? 0 : Math.Max(1, thresholds.Count(threshold => ratio >= threshold));
        panel.m_HungerStatusLabel.text = Localization.Get(panel.m_HungerStatusLocIDs[level]);
    }

    internal static class SetRedLevelAndSprites
    {
        internal static void Postfix(GenericStatusBarSpawner __instance)
        {
            StatusBar statusBar = __instance.m_SpawnedObject.GetComponent<StatusBar>();
            if (statusBar.m_StatusBarType != StatusBar.StatusBarType.Hunger) return;

            statusBar.m_ThresholdCritical = HungerRules.StarvationWarningThreshold;

            UISprite buff = statusBar.m_BuffObject.GetComponent<UISprite>();
            buff.color = new UnityEngine.Color(0f, 0.429f, 0.276f); // Same green as carry weight buff

            UISprite debuff = statusBar.m_DebuffObject.GetComponent<UISprite>();
            debuff.spriteName = "inv_statBack";
            debuff.height = (int)(buff.height * 0.2);
            debuff.width = (int)(buff.width * 0.45);
            debuff.transform.localPosition = buff.transform.localPosition;
            debuff.color = new UnityEngine.Color(0.64f, 0.2f, 0.23f); // m_StatusMainSpriteBelowThresholdColor
        }
    }

    internal static class SetStatusBarVisuals
    {
        internal static void Postfix(StatusBar __instance)
        {
            if (!SurvivalSession.HasInstance) return;
            if (__instance.m_StatusBarType != StatusBar.StatusBarType.Hunger) return;

            var ratio = GameManager.GetHungerComponent().m_CurrentReserveCalories / HungerRules.MaximumHungerCalories;
            HungerFullnessCircle.Refresh(__instance, GameManager.GetHungerComponent().m_CurrentReserveCalories);
            double storedCalories = SurvivalSession.Instance.StoredCalories;

            // Energy depletion and normal fullness are independent signals.
            Utils.SetActive(__instance.m_DebuffObject, storedCalories <= 0);
            Utils.SetActive(__instance.m_BuffObject,
                ratio >= 1 - FullnessRules.SecondHelpingTolerance / HungerRules.MaximumHungerCalories);
            __instance.m_BuffObject.GetComponent<UISprite>().color = new UnityEngine.Color(0f, 0.429f, 0.276f);

            // Starving Hunger bar colors
            if (storedCalories <= 0)
            {
                __instance.m_OuterBoxSprite.color = InterfaceManager.GetInstance().m_StatusOuterBoxEmptyColor;
                Utils.SetActive(__instance.m_SpriteWhenEmpty.gameObject, true);
                __instance.SetActiveBacksplash(__instance.m_BacksplashDepleted);
            }
        }
    }

    internal static class FixHungerStatusArrows
    {
        internal static bool Prefix(StatusBar __instance, ref float __result)
        {
            if (!SurvivalSession.HasInstance) return true;
            if (__instance.m_StatusBarType != StatusBar.StatusBarType.Hunger) return true;

            SurvivalSession session = SurvivalSession.Instance;
            Hunger Hunger = GameManager.GetHungerComponent();

            float hungerFraction = Hunger.m_CurrentReserveCalories / Hunger.m_MaxReserveCalories;
            if (hungerFraction < 0.005f || hungerFraction > 0.999f)
            {
                __result = 0f;
            }
            else
            {
                if (Hunger.IsAddingCaloriesOverTime())
                {
                    __result = -Hunger.GetCaloriesToAddOverTime();
                }
                else
                {
                    __result = 0.8f * Hunger.GetCurrentCalorieBurnPerHour();
                }
            }

            return false;
        }
    }
}
