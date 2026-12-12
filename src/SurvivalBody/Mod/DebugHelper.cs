
#nullable disable
using MelonLoader;
using MelonLoader.Utils;

namespace SurvivalBody.Mod;

internal static class DebugHelper
{
    private static bool _debugEnabled = false;
    internal static bool IsEnabled => _debugEnabled;
    private static readonly string DebugFile = Path.Combine(MelonEnvironment.UserDataDirectory, "survivalbody.debug");

    internal static void Init()
    {
        _debugEnabled = File.Exists(DebugFile);

        if (_debugEnabled)
            MelonLogger.Msg("[SurvivalBody] Debug ENABLED");
    }

    internal static void Log(string msg)
    {
        if (_debugEnabled)
            MelonLogger.Msg("[SurvivalBody DEBUG] " + msg);
    }
}
