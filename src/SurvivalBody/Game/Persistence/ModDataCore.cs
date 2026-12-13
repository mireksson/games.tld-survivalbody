#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModData (MIT), STBlade & MonsieurMeh; see THIRD_PARTY_NOTICES.md.
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Utils;
using System.IO.Compression;
using System.Diagnostics;

namespace SurvivalBody.Game.Persistence;

internal class ModDataCore
{
	internal static string modDataFolderName { get; } = Path.Combine("SurvivalBody", "Saves");
	internal static string modDataFileExt { get; } = ".moddata";
	internal static string profileDataFilePrefix { get; } = "profile";
	internal static string modDataRoot { get; private set; } = "";

	internal static string? modDataSaveSlotName { get; private set; } = null;
	internal static string? modDataSaveSlotFile { get; private set; } = null;
	internal static string? profileDataFile { get; private set; } = null;

	internal static Dictionary<string, string> dataCache = new();
	internal static Dictionary<string, string> profileCache = new();

	internal static bool initComplete = false;
	internal static bool cacheLoaded = false;
	internal static bool cacheChanged = false;

	internal static bool profileLoaded = false;
	internal static bool profileChanged = false;

	internal static void InitModDataCore(string saveName)
	{
		if (initComplete && cacheLoaded && modDataSaveSlotName == saveName)
		{
			return;
		}
		if (initComplete)
		{
			SaveCache();
			CloseModDataSaveSlot();
		}
		InitModDataRoot();
		DebugMsg($"Init ModData: {saveName}");
		modDataSaveSlotName = saveName;
		InitModDataSaveSlot();
		initComplete = true;
		LoadCache();
		cacheLoaded = true;


	}

	internal static void InitModDataRoot()
	{
		modDataRoot = Path.Combine(MelonEnvironment.ModsDirectory, modDataFolderName);
		if (!Directory.Exists(modDataRoot))
		{
			Directory.CreateDirectory(modDataRoot);
//			DebugMsg($"InitModDataRoot: {modDataRoot}");
		}
	}

	internal static void InitModDataSaveSlot()
	{
		if (modDataSaveSlotName == null)
		{
			//DebugMsg("No SaveSlot loaded.");
			return;
		}
		modDataSaveSlotFile = Path.Combine(modDataRoot, modDataSaveSlotName + modDataFileExt);
		PersistenceIntegration.ImportLegacySlot(modDataSaveSlotName, modDataSaveSlotFile);
//		DebugMsg($"InitModDataSaveSlot: {modDataSaveSlotFile}");
	}

	internal static void DeleteModDataSaveSlot(string slotName)
	{
		InitModDataRoot();

		modDataSaveSlotFile = Path.Combine(modDataRoot, slotName + modDataFileExt);

		if (File.Exists(modDataSaveSlotFile))
		{
			DebugMsg($"Delete: {modDataSaveSlotFile}");
			File.Delete(modDataSaveSlotFile);
		}

	}

	internal static void CloseModDataSaveSlot()
	{
		if (initComplete)
		{
			modDataSaveSlotName = null;
			modDataSaveSlotFile = null;
			dataCache.Clear();
			initComplete = false;
			cacheLoaded = false;
//			DebugMsg($"CloseModDataSaveSlot: {modDataSaveSlotFile}");
		}
	}


	internal static bool WriteEntry(string entryName, string entryData, string? entrySuffix = null)
	{
		if (entrySuffix != null)
		{
			entryName += "_" + entrySuffix;
		}
		if (!cacheLoaded)
		{
//			DebugMsg($"WriteEntry: No Cache. {entryName}");
			return false;
		}


		if (dataCache.ContainsKey(entryName) && dataCache[entryName] == entryData)
		{
//			DebugMsg($"WriteEntry: {entryName} {entryData.Length} NO CHANGE");
			return true;
		}

		if (dataCache.ContainsKey(entryName))
		{
			dataCache.Remove(entryName);
		}

		dataCache.Add(entryName, entryData);
//		DebugMsg($"WriteEntry: {entryName} {entryData.Length} {entryData.Trim().Length}");

		cacheChanged = true;
		return true;
	}


	internal static bool WriteEntryProfile(string entryName, string entryData, string? entrySuffix = null)
    {
        if (entrySuffix != null)
        {
            entryName += "_" + entrySuffix;
        }
        if (!profileLoaded)
        {
            LoadProfile();
        }

        if (profileCache.ContainsKey(entryName) && profileCache[entryName] == entryData)
        {
//			DebugMsg($"WriteEntry: {entryName} {entryData.Length} NO CHANGE");
            return true;
        }

        if (profileCache.ContainsKey(entryName))
        {
            profileCache.Remove(entryName);
        }

        profileCache.Add(entryName, entryData);
//		DebugMsg($"WriteEntry: {entryName} {entryData.Length} {entryData.Trim().Length}");

        profileChanged = true;
        return true;
    }


	internal static string? ReadEntry(string entryName, string? entrySuffix = null)
	{
		if (entrySuffix != null)
		{
			entryName += "_" + entrySuffix;
		}
		if (!cacheLoaded)
		{
//			DebugMsg($"ReadEntry: No Cache. {entryName}");
			return null;
		}

		if (dataCache.ContainsKey(entryName))
		{
			return dataCache[entryName];
		}

		return null;
	}


    internal static string? ReadFromProfile(string entryName, string? entrySuffix = null)
    {
        if (entrySuffix != null)
        {
            entryName += "_" + entrySuffix;
        }
        if (!profileLoaded)
        {
            LoadProfile();
        }

        if (profileCache.ContainsKey(entryName))
        {
            return profileCache[entryName];
        }

        return null;
    }

    internal static void LoadProfile()
    {
        if (profileLoaded)
        {
            return;
        }
        InitModDataRoot();
        profileDataFile = Path.Combine(modDataRoot, profileDataFilePrefix + modDataFileExt);

		Stopwatch sw = new Stopwatch();
        sw.Start();

        try
        {
            Dictionary<string, string> profileEntries = ZipUtils.ReadEntries(profileDataFile);
            foreach (var entry in profileEntries)
            {
                //			DebugMsg("Profile Cache Loaded (" + entry.Key + ")");
                if (entry.Value != null)
                {
                    profileCache.Add(entry.Key, entry.Value);
                }
            }
            DebugMsg($"Profile Loaded ({profileEntries.Count}) ({sw.ElapsedMilliseconds}ms)");
        }
        catch (Exception e)
        {
            ZipUtils.CloseArchive();
            profileCache.Clear();
            string aside = profileDataFile + ".unreadable";
            try
            {
                File.Move(profileDataFile, aside, true);
            }
            catch (Exception moveException)
            {
                MelonLoader.MelonLogger.Warning($"Profile: could not move the unreadable profile aside: {moveException.Message}");
            }
            MelonLoader.MelonLogger.Warning($"Profile: {Path.GetFileName(profileDataFile)} could not be read ({e.GetType().Name}: {e.Message}), kept as {Path.GetFileName(aside)}; starting an empty profile");
        }

        profileLoaded = true;
        sw.Stop();
    }

    internal static void LoadCache()
	{
		Stopwatch sw = new Stopwatch();
		sw.Start();

		Dictionary<string, string> entries = ZipUtils.ReadEntries(modDataSaveSlotFile);
		foreach (var entry in entries)
		{
//			DebugMsg("Cache Loaded (" + entry.Key + ")");
			if (entry.Value != null)
			{
				dataCache.Add(entry.Key, entry.Value);
			}
		}

        cacheLoaded = true;
		sw.Stop();
		DebugMsg($"Cache Loaded ({entries.Count}) ({sw.ElapsedMilliseconds}ms)");
	}

	internal static void SaveCache()
	{
		SaveProfile();
		if (!cacheLoaded)
		{
//			DebugMsg("SaveCache: No Cache.");
			return;
		}
		if (!cacheChanged)
		{
			return;
		}
		Stopwatch sw = new Stopwatch();
		sw.Start();
		if (dataCache != null && dataCache.Count > 0)
		{
			ZipUtils.WriteEntries(modDataSaveSlotFile, dataCache);
        }
        sw.Stop();
		DebugMsg($"Cache Saved ({dataCache.Count}) ({sw.ElapsedMilliseconds}ms)");
		cacheChanged = false;
	}

	internal static void SaveProfile()
	{
		if (!profileLoaded || !profileChanged || profileDataFile == null)
		{
			return;
		}
		Stopwatch sw = new Stopwatch();
		sw.Start();
		try
		{
			if (profileCache.Count > 0)
			{
				ZipUtils.WriteEntries(profileDataFile, profileCache);
			}
			profileChanged = false;
			sw.Stop();
			DebugMsg($"Profile Saved ({profileCache.Count}) ({sw.ElapsedMilliseconds}ms)");
		}
		catch (Exception e)
		{
			ZipUtils.CloseArchive();
			MelonLoader.MelonLogger.Warning($"Profile: could not save {Path.GetFileName(profileDataFile)} ({e.GetType().Name}: {e.Message})");
		}
	}

	internal static void DebugMsg(string msg)
	{
		//if (msg != null && ModDataManager.debugMode == true)
		//{
		MelonLoader.MelonLogger.Msg(ConsoleColor.Yellow, msg);
		//}
	}

}
