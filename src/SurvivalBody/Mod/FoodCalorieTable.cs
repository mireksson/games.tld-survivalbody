using System.Text.Json;

namespace SurvivalBody.Mod;

// Plain nutrition definitions; no Unity objects or consumption hooks.
public sealed record FoodCalorieDefinition
{
    public double? KcalPer100g { get; init; }
    public double? KcalPerItem { get; init; }
    public bool UseGameCalories { get; init; }
    public string Source { get; init; } = "";
    public string Notes { get; init; } = "";

    public double FullItemCalories(double baseMassKg) => KcalPerItem ?? KcalPer100g!.Value * baseMassKg * 10;
}

public sealed class FoodCalorieTable
{
    public int Version { get; init; }
    public Dictionary<string, string> Sources { get; init; } = new();
    public Dictionary<string, FoodCalorieDefinition> Foods { get; init; } = new();

    public static FoodCalorieTable Parse(string json)
    {
        var table = JsonSerializer.Deserialize<FoodCalorieTable>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip })
            ?? throw new JsonException("Food calorie table is empty.");
        if (table.Version != 1 || table.Foods is null || table.Foods.Count == 0 || table.Sources is null)
            throw new JsonException("Unsupported or empty food calorie table.");
        foreach (var (id, food) in table.Foods)
        {
            if (!id.StartsWith("GEAR_", StringComparison.Ordinal) || food is null
                || (food.UseGameCalories ? food.KcalPer100g is not null || food.KcalPerItem is not null
                    : (food.KcalPer100g is null) == (food.KcalPerItem is null))
                || (food.KcalPer100g is double density && (!double.IsFinite(density) || density <= 0 || density > 1000))
                || (food.KcalPerItem is double calories && (!double.IsFinite(calories) || calories <= 0 || calories > 100000))
                || !table.Sources.ContainsKey(food.Source))
                throw new JsonException($"Invalid food calorie definition: {id}.");
        }
        return table;
    }

    public static string GearId(string name)
    {
        var clone = name.IndexOf("(Clone)", StringComparison.Ordinal);
        return (clone < 0 ? name : name[..clone]).Trim();
    }

    // Both totals describe the same physical full portion. Preserve the remaining portion,
    // including weights greater than the prefab's base portion (large pieces of meat).
    public static float RebaseRemaining(float remaining, float oldTotal, float newTotal)
    {
        if (!float.IsFinite(remaining) || remaining < 0 || !float.IsFinite(oldTotal) || oldTotal <= 0
            || !float.IsFinite(newTotal) || newTotal <= 0)
            throw new ArgumentOutOfRangeException(nameof(remaining));
        var result = (double)remaining / oldTotal * newTotal;
        return double.IsFinite(result) && result <= float.MaxValue ? (float)result
            : throw new ArgumentOutOfRangeException(nameof(newTotal));
    }

    // Legacy bug multiplied full portions by the conversion ratio on every reload.
    // Restrict recovery to large, near-exact powers; otherwise preserve the portion.
    public static bool TryRepairRepeatedConversion(float remaining, float nativeTotal,
        float conversionRatio, out float repaired)
    {
        repaired = remaining;
        if (!float.IsFinite(remaining) || !float.IsFinite(nativeTotal) || nativeTotal <= 0
            || !float.IsFinite(conversionRatio) || conversionRatio <= 1.01f) return false;
        var inflation = (double)remaining / nativeTotal;
        if (inflation < 8) return false;
        var exponent = Math.Round(Math.Log(inflation) / Math.Log(conversionRatio));
        if (exponent < 2 || exponent > 64) return false;
        var expected = Math.Pow(conversionRatio, exponent);
        if (!double.IsFinite(expected) || Math.Abs(inflation / expected - 1) > 0.00001) return false;
        repaired = nativeTotal;
        return true;
    }
}
