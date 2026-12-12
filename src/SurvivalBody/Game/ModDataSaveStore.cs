using ModData;
using SurvivalBody.Game.Api;

namespace SurvivalBody.Game;

internal sealed class ModDataSaveStore : ISaveStore
{
    private readonly ModDataManager data;
    internal ModDataSaveStore(string modName) => data = new ModDataManager(modName);
    public string? Load() => data.Load(null);
    public bool Save(string json) => data.Save(json, null);
}
