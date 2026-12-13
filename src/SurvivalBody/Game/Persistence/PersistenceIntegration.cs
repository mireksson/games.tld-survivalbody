using HarmonyLib;
using MelonLoader;
using MelonLoader.Utils;
using System.IO.Compression;

namespace SurvivalBody.Game.Persistence;

internal static class PersistenceIntegration
{
    internal static void Install(HarmonyLib.Harmony harmony)
    {
        foreach (var type in typeof(PersistenceIntegration).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(PersistenceIntegration).Namespace
                && type.IsDefined(typeof(HarmonyPatch), false)))
            harmony.CreateClassProcessor(type).Patch();
    }

    internal static void LoadProfile() => ModDataCore.LoadProfile();
    internal static void SaveProfile() => ModDataCore.SaveProfile();

    // Import only our entry. Never write to the shared ModData archive: another
    // mod may still use the standalone dependency and its independent cache.
    internal static void ImportLegacySlot(string slotName, string destination)
    {
        if (File.Exists(destination)) return;
        var source = Path.Combine(MelonEnvironment.ModsDirectory, "ModData", slotName + ".moddata");
        if (!File.Exists(source)) return;
        using var archive = ZipFile.OpenRead(source);
        var entry = archive.GetEntry("SurvivalBody");
        if (entry is null) return;
        using var reader = new StreamReader(entry.Open());
        ZipUtils.WriteEntries(destination, new Dictionary<string, string>
        {
            ["SurvivalBody"] = reader.ReadToEnd()
        });
        MelonLogger.Msg($"Imported SurvivalBody save data for {slotName}; original archive retained.");
    }
}
