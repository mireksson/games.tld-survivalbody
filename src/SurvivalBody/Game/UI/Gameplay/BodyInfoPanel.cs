using System.Globalization;
using Il2Cpp;
using MelonLoader;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using UnityEngine;

namespace SurvivalBody.Game.UI.Gameplay;

// All NGUI hierarchy assumptions are isolated here. The template and child paths come from
// SurvivalBody.Reference/Patches/UIPanelPatches.cs, not from a new UI framework.
internal static class BodyInfoPanel
{
    private const string WeightRowName = "SurvivalBody_WeightChange";
    private const string DebugRowName = "SurvivalBody_DebugInfo";
    private const string WarmthRowName = "SurvivalBody_BodyWarmthModifier";
    private const string LabelPath = "Stat Label";
    private const string ValuePath = "Stat Value";
    private const string IconPath = "Stat Icon";
    private const string HungerSprite = "ico_status_hunger4";
    private const float FallbackRowSpacing = 26f;

    private static readonly List<PanelView> Views = new();
    private static readonly HashSet<string> ReportedErrors = new();
    private static MelonLogger.Instance? logger;

    internal static void Initialize(MelonLogger.Instance log) => logger = log;

    // Called after Enable, so vanilla has initialized the panel before we touch its controls.
    internal static void AfterEnable(Panel_FirstAid __instance, bool __0)
    {
        if (__0)
            Refresh(__instance);
    }

    // Runs after vanilla refreshes its labels. Hunger and temperature remain vanilla values.
    internal static void AfterRefresh(Panel_FirstAid __instance) => Refresh(__instance);

    private static void Refresh(Panel_FirstAid panel)
    {
        try
        {
            if (!ModOptions.Current.ShowBodyInformation)
            {
                for (var index = Views.Count - 1; index >= 0; index--)
                {
                    if (Views[index].Owner != panel) continue;
                    Views[index].Restore();
                    Views.RemoveAt(index);
                }
                return;
            }
            var view = GetOrCreate(panel);
            view.Render(SurvivalSession.HasInstance
                ? new BodyInfoReadout(SurvivalSession.Instance.BodyWeightChangeKg)
                : BodyInfoReadout.Unavailable);
        }
        catch (Exception exception)
        {
            // Roll back our view on failure so a broken mapping cannot hide the vanilla calorie box.
            for (var index = Views.Count - 1; index >= 0; index--)
            {
                if (Views[index].Owner == panel)
                {
                    Views[index].Restore();
                    Views.RemoveAt(index);
                }
            }
            if (ReportedErrors.Add(exception.Message))
                logger?.Error($"Body info UI unavailable; check the NGUI mapping: {exception.Message}");
        }
    }

    private static PanelView GetOrCreate(Panel_FirstAid panel)
    {
        for (var index = Views.Count - 1; index >= 0; index--)
        {
            var view = Views[index];
            if (!view.IsAlive)
            {
                view.Restore();
                Views.RemoveAt(index);
            }
            else if (view.Owner == panel)
            {
                return view;
            }
        }

        var created = PanelView.Create(panel);
        Views.Add(created);
        return created;
    }

    internal static void RestoreAll()
    {
        foreach (var view in Views)
            view.Restore();
        Views.Clear();
        ReportedErrors.Clear();
        DebugInfoReadout.Clear();
    }

    private sealed class PanelView
    {
        internal readonly Panel_FirstAid Owner;
        private readonly GameObject calorieBox;
        private readonly bool calorieBoxWasActive;
        private readonly GameObject weightRow;
        private readonly GameObject debugRow;
        private readonly GameObject warmthRow;
        private readonly UILabel warmthValue;
        private readonly Transform feelsLikeRow;
        private readonly Vector3 feelsLikePosition;
        private readonly float spacing;
        private readonly UILabel weightValue;
        private readonly UILabel debugTitle;
        private readonly UILabel debugValue;

        private PanelView(Panel_FirstAid owner, GameObject box, GameObject weight, GameObject debug,
            GameObject warmth, float rowSpacing)
        {
            Owner = owner;
            calorieBox = box;
            calorieBoxWasActive = box.activeSelf;
            weightRow = weight;
            debugRow = debug;
            warmthRow = warmth;
            warmthValue = RequireValue(warmth);
            feelsLikeRow = owner.m_FeelsLikeLabel.transform.parent;
            feelsLikePosition = feelsLikeRow.localPosition;
            spacing = rowSpacing;
            weightValue = RequireValue(weight);
            debugTitle = debug.transform.Find(LabelPath).GetComponent<UILabel>();
            debugValue = RequireValue(debug);
        }

        internal bool IsAlive => Owner && calorieBox && weightRow && debugRow
            && warmthRow && warmthValue && feelsLikeRow && weightValue && debugTitle && debugValue;

        internal static PanelView Create(Panel_FirstAid panel)
        {
            if (!panel || !panel.m_AirTempLabel || !panel.m_WindchillLabel || !panel.m_CalorieStoreLabel || !panel.m_FeelsLikeLabel)
                throw new InvalidOperationException("First-aid stat controls are not initialized.");

            var airRow = panel.m_AirTempLabel.transform.parent;
            var template = panel.m_WindchillLabel.transform.parent;
            var container = template.parent;
            var calorieBox = panel.m_CalorieStoreLabel.transform.parent.gameObject;

            // Refuse to hide a common ancestor of the panel if the game hierarchy has changed.
            if (airRow.parent != container || container.IsChildOf(calorieBox.transform)
                || template.IsChildOf(calorieBox.transform))
                throw new InvalidOperationException("Calorie box/stat-row hierarchy has changed.");

            var spacing = Mathf.Abs(airRow.localPosition.y - template.localPosition.y);
            if (spacing < 1f)
                spacing = FallbackRowSpacing;

            GameObject? weightRow = null;
            GameObject? debugRow = null;
            GameObject? warmthRow = null;
            try
            {
                // Fill the space above temperature stats previously occupied by the calorie tile.
                // Existing rows retain their positions; coordinates do not accumulate on reopening.
                weightRow = CreateRow(container, template.gameObject, WeightRowName, "BODY WEIGHT CHANGE",
                    airRow.localPosition + new Vector3(0, spacing, 0));
                debugRow = CreateRow(container, template.gameObject, DebugRowName, "DEBUG",
                    airRow.localPosition + new Vector3(0, 2 * spacing, 0));
                warmthRow = CreateRow(container, template.gameObject, WarmthRowName, BodyInfoStats.BodyWarmthLabel,
                    template.localPosition + new Vector3(0, -spacing, 0));
                return new PanelView(panel, calorieBox, weightRow, debugRow, warmthRow, spacing);
            }
            catch
            {
                DestroyRow(weightRow);
                DestroyRow(debugRow);
                DestroyRow(warmthRow);
                throw;
            }
        }

        internal void Render(BodyInfoReadout reading)
        {
            weightValue.text = reading.WeightChangeText(CultureInfo.CurrentCulture);
            debugTitle.text = DebugInfoReadout.Title;
            debugValue.text = DebugInfoReadout.Value;
            // Direction alone does not establish health, so both gains and losses use neutral colors.
            weightValue.color = Color.white;
            debugValue.color = Color.white;
            if (SurvivalSession.HasInstance)
            {
                var warmth = SurvivalSession.Instance.GetBodyWarmthModifier();
                var stats = BodyInfoStats.ReadValues();
                Owner.m_AirTempLabel.text = stats[1];
                Owner.m_WindchillLabel.text = stats[2];
                warmthValue.text = stats[3];
                Owner.m_FeelsLikeLabel.text = stats[4];
                warmthValue.color = warmth >= 0 ? Color.white : Owner.m_PoorHealthStatusColor;
            }
            else warmthValue.text = "--";
            feelsLikeRow.localPosition = feelsLikePosition + new Vector3(0, -spacing, 0);
            NGUITools.SetActive(weightRow, true);
            // Debug visibility is reserved for a future option.
            NGUITools.SetActive(debugRow, false);
            NGUITools.SetActive(warmthRow, true);
            NGUITools.SetActive(calorieBox, false);
        }

        internal void Restore()
        {
            DestroyRow(weightRow);
            DestroyRow(debugRow);
            DestroyRow(warmthRow);
            if (feelsLikeRow) feelsLikeRow.localPosition = feelsLikePosition;
            if (calorieBox)
                NGUITools.SetActive(calorieBox, calorieBoxWasActive);
        }
    }

    private static GameObject CreateRow(Transform parent, GameObject template, string name, string title, Vector3 position)
    {
        // Reuse an existing named row if initialization is retried during the same panel lifetime.
        var existing = parent.Find(name);
        var row = existing ? existing.gameObject : NGUITools.AddChild(parent.gameObject, template);
        try
        {
            row.name = name;
            row.transform.localPosition = position;

            var titleNode = row.transform.Find(LabelPath);
            if (!titleNode)
                throw new MissingMemberException($"Missing UI child '{LabelPath}'.");

            // A copied UILocalize would otherwise restore the template's WINDCHILL text.
            var localization = titleNode.GetComponent<UILocalize>();
            if (localization)
                localization.enabled = false;
            var label = titleNode.GetComponent<UILabel>();
            if (!label)
                throw new MissingMemberException($"Missing UILabel on '{LabelPath}'.");
            label.text = title;
            // Keep longer titles inside the label column, clear of the numeric value.
            label.width = 100;
            label.overflowMethod = UILabel.Overflow.ShrinkContent;

            var iconNode = row.transform.Find(IconPath);
            if (!iconNode || !iconNode.GetComponent<UISprite>())
                throw new MissingMemberException($"Missing UISprite on '{IconPath}'.");
            iconNode.GetComponent<UISprite>().spriteName = HungerSprite;

            RequireValue(row).text = "--";
            NGUITools.SetActive(row, true);
            return row;
        }
        catch
        {
            DestroyRow(row);
            throw;
        }
    }

    private static UILabel RequireValue(GameObject row)
    {
        var node = row.transform.Find(ValuePath);
        var label = node ? node.GetComponent<UILabel>() : null;
        if (!label)
            throw new MissingMemberException($"Missing UILabel on '{ValuePath}'.");
        return label!;
    }

    private static void DestroyRow(GameObject? row)
    {
        if (row is null || !row)
            return;
        // Destroy is deferred; detach immediately so a same-frame rebuild cannot find a stale row.
        NGUITools.SetActive(row, false);
        row.transform.SetParent(null, false);
        UnityEngine.Object.Destroy(row);
    }
}
