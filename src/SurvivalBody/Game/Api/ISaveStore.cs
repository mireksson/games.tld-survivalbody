namespace SurvivalBody.Game.Api;

internal interface ISaveStore
{
    string? Load();
    bool Save(string json);
}
