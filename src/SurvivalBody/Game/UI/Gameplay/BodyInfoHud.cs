using Il2Cpp;
using MelonLoader;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using UnityEngine;

namespace SurvivalBody.Game.UI.Gameplay;

// NGUI attachment and layout are isolated here, separate from the simulation.
internal static class BodyInfoHud
{
    private const float RefreshSeconds = 0.5f;
    private static Panel_HUD? owner;
    private static GameObject? root;
    private static UILabel[] values = Array.Empty<UILabel>();
    private static float nextRefresh;
    private static MelonLogger.Instance? logger;
    private static readonly HashSet<string> ReportedErrors = new();

    internal static void Initialize(MelonLogger.Instance log) => logger = log;

    internal static void Refresh(Panel_HUD hud)
    {
        var visible = ModOptions.Current.ShowStatsOnHud && SurvivalSession.HasInstance
            && hud.IsEnabled() && !hud.GetHideHudElements() && !GameManager.m_IsPaused
            && !InterfaceManager.GetInstance().AnyOverlayPanelEnabled()
            && !GameManager.GetPlayerManagerComponent().PlayerIsDead();
        if (!visible)
        {
            if (root) root!.SetActive(false);
            return;
        }
        if (Time.unscaledTime < nextRefresh && (owner == hud || !root)) return;
        nextRefresh = Time.unscaledTime + RefreshSeconds;
        try
        {
            if (owner != hud || !root) Create(hud);
            nextRefresh = Time.unscaledTime + RefreshSeconds;
            var readings = BodyInfoStats.ReadValues();
            for (var index = 0; index < values.Length; index++)
                values[index].text = readings[index];
            root!.SetActive(true);
        }
        catch (Exception exception)
        {
            Restore();
            nextRefresh = Time.unscaledTime + 1f;
            if (ReportedErrors.Add(exception.Message))
                logger?.Error($"Stats HUD unavailable; check the HUD mapping: {exception.Message}");
        }
    }

    private static void Create(Panel_HUD hud)
    {
        Restore();
        owner = hud;
        var parent = hud.m_NonEssentialHud;
        var template = hud.m_Label_FireTemp ? hud.m_Label_FireTemp : hud.m_Label_ItemProgressBar;
        if (!parent || !template)
            throw new InvalidOperationException("HUD parent or font template is not initialized.");
        var camera = NGUITools.FindCameraForLayer(parent.layer);
        if (!camera)
            throw new InvalidOperationException("HUD UI camera is not initialized.");

        root = NGUITools.AddChild(parent);
        root.name = "SurvivalBody_StatsHud";
        root!.SetActive(false);
        var anchor = root.AddComponent<UIAnchor>();
        anchor.uiCamera = camera;
        anchor.side = UIAnchor.Side.BottomLeft;
        anchor.pixelOffset = Vector2.zero;
        values = new UILabel[BodyInfoStats.Labels.Length];
        for (var index = 0; index < values.Length; index++)
        {
            // NGUI coordinates scale with the game's HUD. Leave room for the four
            // need circles and health bar to the left of this compact column.
            var y = 74f + (values.Length - 1) * 9f - index * 18f;
            var title = CreateLabel(root, template, "Title_" + index, 242, UIWidget.Pivot.TopLeft,
                new Vector3(304, y, 0));
            title.text = BodyInfoStats.Labels[index];
            title.color = new Color(0.75f, 0.8f, 0.78f, 1);
            if (index >= 1) ShowTemperatureIcon(title);
            values[index] = CreateLabel(root, template, "Value_" + index, 112, UIWidget.Pivot.TopRight,
                new Vector3(584, y, 0));
        }
    }

    private static void ShowTemperatureIcon(UILabel label)
    {
        // The native temperature label supplies the thermometer artwork. Its
        // original offset belongs to the fire HUD, so align it to our text here.
        if (label.transform.childCount == 0) return;
        var icon = label.transform.GetChild(0);
        var widget = icon.GetComponent<UIWidget>();
        if (!widget) return;
        widget.leftAnchor.target = null;
        widget.rightAnchor.target = null;
        widget.topAnchor.target = null;
        widget.bottomAnchor.target = null;
        widget.ResetAnchors();
        widget.pivot = UIWidget.Pivot.Center;
        icon.localPosition = new Vector3(-12, -8, 0);
        icon.gameObject.SetActive(true);
    }

    private static UILabel CreateLabel(GameObject parent, UILabel template, string name, int width,
        UIWidget.Pivot pivot, Vector3 position)
    {
        // Clone the initialized native label: assigning both font properties to a new
        // UILabel can clear its bitmap font and trigger native NGUI text processing.
        var child = NGUITools.AddChild(parent, template.gameObject);
        child.name = name;
        // The fire-temperature template also contains an icon; keep only its text.
        for (var index = 0; index < child.transform.childCount; index++)
            child.transform.GetChild(index).gameObject.SetActive(false);
        foreach (var localize in child.GetComponents<UILocalize>()) localize.enabled = false;
        foreach (var anchor in child.GetComponents<UIAnchor>()) anchor.enabled = false;
        foreach (var tween in child.GetComponents<UITweener>()) tween.enabled = false;
        var label = child.GetComponent<UILabel>();
        label.leftAnchor.target = null;
        label.rightAnchor.target = null;
        label.topAnchor.target = null;
        label.bottomAnchor.target = null;
        label.ResetAnchors();
        child.transform.localScale = Vector3.one;
        label.fontSize = 16;
        label.width = width;
        label.height = 18;
        label.pivot = pivot;
        label.depth = template.depth;
        label.color = Color.white;
        label.text = "--";
        // Setting the NGUI pivot can move the transform; apply layout last.
        child.transform.localPosition = position;
        child.SetActive(true);
        return label;
    }

    internal static void AfterDestroy(Panel_HUD hud)
    {
        if (owner == hud) Restore();
    }

    internal static void Restore()
    {
        if (root)
        {
            root!.SetActive(false);
            root!.transform.SetParent(null, false);
            UnityEngine.Object.Destroy(root);
        }
        root = null;
        owner = null;
        values = Array.Empty<UILabel>();
        nextRefresh = 0;
    }
}
