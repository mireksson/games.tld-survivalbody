using Il2Cpp;
using SurvivalBody.Mod;

namespace SurvivalBody.Game.UI.Gameplay;

// Text follows the same two independent scales as the white and orange rings.
internal static class FullnessReadout
{
    internal static void Set(UILabel label, float normalRatio, string prefix = "", string suffix = "")
    {
        var calories = normalRatio * HungerRules.MaximumHungerCalories;
        var normalPercent = (int)MathF.Floor(FullnessRules.NormalFill(calories) * 100);
        var extraPercent = (int)MathF.Floor(FullnessRules.OverflowFill(calories) * 100);
        var value = $"{normalPercent + extraPercent}%";
        label.text = prefix + value + suffix;
        label.overflowMethod = UILabel.Overflow.ShrinkContent;
    }

    internal static void SetHeading(UILocalize localize)
    {
        localize.enabled = false;
        localize.GetComponent<UILabel>().text = "FULLNESS";
    }
}
