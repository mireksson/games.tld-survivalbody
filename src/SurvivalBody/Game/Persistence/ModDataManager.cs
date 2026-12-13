#nullable disable warnings // Preserve upstream nullable assumptions during source integration.
// Adapted from ModData (MIT), STBlade & MonsieurMeh; see THIRD_PARTY_NOTICES.md.
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Utils;
using System.IO.Compression;
namespace SurvivalBody.Game.Persistence;

public class ModDataManager
{
	private string? currentModName = null;
	internal bool debugMode { get; private set; } = true;

	public ModDataManager(string modName, bool debug = true)
	{
		currentModName = modName;
		debugMode = debug;
	}

	public bool Save(string data)
	{
		return Save(data, null);
	}

	public bool Save(string data, string? suffix)
	{
		if (currentModName == null)
		{
			throw new ArgumentNullException(nameof(currentModName));
		}
		bool saved = ModDataCore.WriteEntry(currentModName, data, suffix);
		return saved;
	}

    public bool SaveToProfile(string data, string? suffix = null)
    {
        if (currentModName == null)
        {
            throw new ArgumentNullException(nameof(currentModName));
        }
        return ModDataCore.WriteEntryProfile(currentModName, data, suffix);
    }

	public string? Load()
	{
		return Load(null);
	}

	public string? Load(string? suffix)
	{
		if (currentModName == null)
		{
			throw new ArgumentNullException(nameof(currentModName));
		}
		return ModDataCore.ReadEntry(currentModName, suffix);
	}


    public string? LoadFromProfile(string? suffix = null)
    {
        if (currentModName == null)
        {
            throw new ArgumentNullException(nameof(currentModName));
        }
        return ModDataCore.ReadFromProfile(currentModName, suffix);
    }
}