namespace SurvivalBody.Game.UI.Gameplay;

// Latest raw diagnostic only; not a body-engine API or a gameplay event history.
internal static class DebugInfoReadout
{
    internal static string Key { get; private set; } = "";
    internal static string Value { get; private set; } = "--";
    internal static string Title => Key.Length == 0 ? "DEBUG" : "DEBUG / " + Key;

    // Call on the game thread. The next panel refresh displays the latest pair.
    internal static void Set(string key, string value)
    {
        Key = SingleLine(key);
        Value = SingleLine(value);
        if (Value.Length == 0)
            Value = "--";
    }

    internal static void Clear()
    {
        Key = "";
        Value = "--";
    }

    private static string SingleLine(string text) => text.Replace('\r', ' ').Replace('\n', ' ').Trim();
}
