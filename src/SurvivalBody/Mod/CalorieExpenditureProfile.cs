using System.Text.Json;

namespace SurvivalBody.Mod;

internal enum MetabolicActivity
{
    Sleeping, Standing, Walking, Sprinting, BreakingDown, BuildingSnowShelter,
    RepairingSnowShelter, DismantlingSnowShelter, HarvestingCarcass, Climbing
}

// Gross energy expenditure: MET already includes resting metabolism.
// No Unity objects, difficulty settings or second calorie debit belong here.
internal sealed class CalorieExpenditureProfile
{
    public int Version { get; init; }
    public double StartingBodyMassKg { get; init; }
    public AdiposeComposition? AdiposeComposition { get; init; }
    public Dictionary<string, ActivityMet> Activities { get; init; } = new();
    public Dictionary<string, string> Sources { get; init; } = new();
    public TowingParameters Towing { get; init; } = new();
    public ColdThermogenesisParameters ColdThermogenesis { get; init; } = new();

    internal const double ReferenceMassKg = 75;

    internal static float ScaleRate(double referenceKcalPerHour, double currentMassKg)
    {
        if (!double.IsFinite(referenceKcalPerHour) || referenceKcalPerHour < 0
            || !double.IsFinite(currentMassKg) || currentMassKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(referenceKcalPerHour));
        return (float)Math.Min(float.MaxValue, referenceKcalPerHour * (currentMassKg / ReferenceMassKg));
    }

    internal float KcalPerHour(MetabolicActivity activity, double currentMassKg)
    {
        if (!double.IsFinite(currentMassKg) || currentMassKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(currentMassKg));
        // Keep the native float API finite even with extreme, unlimited reserves.
        return (float)Math.Min(float.MaxValue, currentMassKg * Activities[activity.ToString()].Met);
    }

    internal static CalorieExpenditureProfile Parse(string json)
    {
        var profile = JsonSerializer.Deserialize<CalorieExpenditureProfile>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        }) ?? throw new JsonException("Missing calorie expenditure profile.");
        if (profile.Version != 1 || !double.IsFinite(profile.StartingBodyMassKg)
            || profile.StartingBodyMassKg <= 0 || profile.StartingBodyMassKg > 1000 || profile.Activities is null
            || !Mod.AdiposeComposition.IsValid(profile.AdiposeComposition) || profile.Towing is null || !profile.Towing.IsValid
            || profile.ColdThermogenesis is null || !profile.ColdThermogenesis.IsValid)
            throw new JsonException("Expected version 1, positive starting mass up to 1000 kg, valid adipose composition (lipid + water = 100%), and valid towing/cold-thermogenesis parameters.");
        foreach (var activity in Enum.GetValues<MetabolicActivity>())
        {
            if (!profile.Activities.TryGetValue(activity.ToString(), out var entry) || entry is null
                || !double.IsFinite(entry.Met) || entry.Met <= 0 || entry.Met > 100
                || string.IsNullOrWhiteSpace(entry.Source) || profile.Sources is null
                || !profile.Sources.ContainsKey(entry.Source))
                throw new JsonException($"Missing or invalid MET/source for {activity}.");
        }
        if (profile.Activities.Keys.Any(key => !Enum.GetNames<MetabolicActivity>().Contains(key)))
            throw new JsonException("Unrecognized activity name in calorie expenditure profile.");
        return profile;
    }
}

internal sealed record ActivityMet(double Met, string Source, string Notes);
