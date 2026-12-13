using SurvivalBody.Game.Persistence;
using SurvivalBody.Game.Api;

namespace SurvivalBody.Game;

internal sealed class ModDataStateStore : ISaveStore
{
    private readonly ModDataManager data;
    internal ModDataStateStore(string modName) => data = new ModDataManager(modName);
    public string? Load() => data.Load(null);
    public bool Save(string json) => data.Save(json, null);
}
