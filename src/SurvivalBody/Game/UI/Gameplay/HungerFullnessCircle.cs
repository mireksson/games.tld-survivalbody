using Il2Cpp;
using SurvivalBody.Mod;
using UnityEngine;

namespace SurvivalBody.Game.UI.Gameplay;

// Reuse the native radial artwork, sizing and orientation on every hunger status bar.
// The clone belongs to the native hierarchy and is destroyed with its status bar.
internal static class HungerFullnessCircle
{
    private const string OverlayName = "SurvivalBody_OverflowRing";
    internal static readonly Color OverflowColor = new(1f, 0.55f, 0.12f, 1f);

    internal static void Refresh(StatusBar bar, float calories)
    {
        var fill = bar.m_FillSprite;
        if (!fill) return;
        var normal = FullnessRules.NormalFill(calories);
        bar.SetSpriteColors(normal);
        bar.UpdateBacksplash(normal);
        fill.fillAmount = normal;

        var existing = fill.transform.parent.Find(OverlayName);
        var overflow = FullnessRules.OverflowFill(calories);
        if (!existing && overflow <= 0) return;
        UISprite overlay;
        if (!existing)
        {
            var child = NGUITools.AddChild(fill.transform.parent.gameObject, fill.gameObject);
            child.name = OverlayName;
            foreach (var tween in child.GetComponents<UITweener>()) tween.enabled = false;
            overlay = child.GetComponent<UISprite>();
            child.transform.localPosition = fill.transform.localPosition;
            child.transform.localRotation = fill.transform.localRotation;
            child.transform.localScale = fill.transform.localScale;
            overlay.depth = fill.depth + 1;
        }
        else overlay = existing.GetComponent<UISprite>();

        overlay.fillAmount = overflow;
        overlay.color = new Color(OverflowColor.r, OverflowColor.g, OverflowColor.b, fill.color.a);
        overlay.gameObject.SetActive(overflow > 0);
    }
}
