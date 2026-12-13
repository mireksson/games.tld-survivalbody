using Il2Cpp;
using SurvivalBody.Mod.Options;
using UnityEngine;

namespace SurvivalBody.Game.UI.Settings;

// ModSettings exposes visibility, but no per-field interactability API.
// Keep the NGUI mapping here; disabled settings remain visible with their saved values.
internal static class ThermoregulationSettingsView
{
    private static readonly List<SliderView> Sliders = new();
    private static float nextRefresh;

    internal static void Refresh()
    {
        if (ModOptions.Current is not { } options || !options.IsVisible()
            || Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + 0.1f;
        Sliders.RemoveAll(view => !view.Slider);
        foreach (var slider in Resources.FindObjectsOfTypeAll<ConsoleSlider>())
        {
            if (slider.name is not ("Custom Setting (Walking warmth multiplier)"
                or "Custom Setting (Effort warmth multiplier)")) continue;
            if (!Sliders.Any(view => view.Slider == slider)) Sliders.Add(new(slider));
        }
        foreach (var view in Sliders) view.SetEnabled(options.BodyThermoregulation);
    }

    private sealed class SliderView
    {
        internal ConsoleSlider Slider { get; }
        private readonly UISlider input;
        private readonly (Collider Component, bool Enabled)[] colliders;
        private readonly (UIWidget Widget, float Alpha)[] widgets;
        private readonly bool sliderEnabled;
        private readonly bool inputEnabled;

        internal SliderView(ConsoleSlider slider)
        {
            Slider = slider;
            input = slider.m_SliderObject.GetComponentInChildren<UISlider>(true);
            sliderEnabled = slider.enabled;
            inputEnabled = input.enabled;
            colliders = slider.GetComponentsInChildren<Collider>(true)
                .Select(component => (component, component.enabled)).ToArray();
            widgets = slider.GetComponentsInChildren<UIWidget>(true)
                .Select(widget => (widget, widget.alpha)).ToArray();
        }

        internal void SetEnabled(bool enabled)
        {
            Slider.enabled = enabled && sliderEnabled;
            input.enabled = enabled && inputEnabled;
            foreach (var item in colliders)
                if (item.Component) item.Component.enabled = enabled && item.Enabled;
            foreach (var item in widgets)
                if (item.Widget) item.Widget.alpha = item.Alpha * (enabled ? 1f : 0.35f);
        }
    }
}
