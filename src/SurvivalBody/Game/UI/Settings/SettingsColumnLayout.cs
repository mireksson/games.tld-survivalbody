namespace SurvivalBody.Game.UI.Settings;

// Positions are in NGUI units, measured from the menu's transform.
internal readonly record struct SettingsColumnLayout(float ScrollbarX, float DescriptionX, int DescriptionWidth)
{
    internal static SettingsColumnLayout Calculate(float controlsRight, float viewportRight)
    {
        var scrollbar = controlsRight + 40f;
        var description = scrollbar + 32f;
        var width = (int)Math.Clamp(Math.Floor(viewportRight - description - 32f), 1, 440);
        return new(scrollbar, description, width);
    }
}
