using Il2Cpp;
using SurvivalBody.Mod;
using SurvivalBody.Mod.Options;
using UnityEngine;

namespace SurvivalBody.Game.Api;

// Owns native calorie/weight mapping. Saves remain in the game's original units,
// so toggling this feature, editing JSON, or removing the mod cannot rescale food twice.
internal static class FoodCalorieAdapter
{
    private sealed record Mapping(FoodItem Food, float GameTotal, float GameDensity, float RealTotal, float RealDensity);
    private static readonly Dictionary<int, Mapping> Mappings = new();

#if DEBUG
    internal static string DescribeMapping(FoodItem food) => Mappings.TryGetValue(food.GetInstanceID(), out var mapping)
        ? FormattableString.Invariant($"mapped=true nativeTotal={mapping.GameTotal:R} nativeDensity={mapping.GameDensity:R} realTotal={mapping.RealTotal:R} realDensity={mapping.RealDensity:R}")
        : "mapped=false";
#endif

    internal static void Apply(GearItem gear)
    {
        // Never mutate prefab assets: clones must begin with the native definition.
        if (!gear || !gear.gameObject.scene.IsValid() || FoodCalorieConfiguration.Table is null) return;
        var food = gear.m_FoodItem ? gear.m_FoodItem : gear.GetComponent<FoodItem>();
        if (!food || Mappings.ContainsKey(food.GetInstanceID()) || !ModOptions.Current.RealisticFoodCalories) return;
        var id = FoodCalorieTable.GearId(gear.name);
        if (!FoodCalorieConfiguration.Table.Foods.TryGetValue(id, out var definition) || definition.UseGameCalories) return;
        var oldTotal = food.m_CaloriesTotal;
        var mass = gear.WeightKG.ToQuantity(1);
        var total = (float)definition.FullItemCalories(mass);
        if (!float.IsFinite(oldTotal) || oldTotal <= 0 || !float.IsFinite(total) || total <= 0
            || !float.IsFinite(food.m_CaloriesRemaining) || food.m_CaloriesRemaining < 0) return;
        var weight = gear.m_FoodWeight;
        var density = weight ? weight.m_CaloriesPerKG : 0;
        // Repair only the measured whole-fish corruption signature. Arbitrary
        // large meat portions and partially consumed food must not be clamped.
        if (weight && FoodCalorieTable.TryRepairRepeatedConversion(food.m_CaloriesRemaining,
            oldTotal, total / oldTotal, out var repaired))
        {
            DebugHelper.Log(FormattableString.Invariant($"Repaired repeated food conversion: {gear.name}, remaining={food.m_CaloriesRemaining:R} -> {repaired:R} native kcal."));
            food.m_CaloriesRemaining = repaired;
        }
        // Fish have a separate calorie-to-weight component. Use the same change of
        // units for both fields to preserve their physical weight and portion size.
        var realDensity = density * (total / oldTotal);
        var mapping = new Mapping(food, oldTotal, density, total, realDensity);
        food.m_CaloriesRemaining = FoodCalorieTable.RebaseRemaining(food.m_CaloriesRemaining, oldTotal, total);
        food.m_CaloriesTotal = total;
        if (weight) weight.m_CaloriesPerKG = realDensity;
        Mappings.Add(food.GetInstanceID(), mapping);
    }

    internal static void RestoreGameUnits(GearItem gear)
    {
        if (!gear) return;
        var food = gear.m_FoodItem ? gear.m_FoodItem : gear.GetComponent<FoodItem>();
        if (!food || !Mappings.Remove(food.GetInstanceID(), out var mapping)) return;
        food.m_CaloriesRemaining = FoodCalorieTable.RebaseRemaining(food.m_CaloriesRemaining, food.m_CaloriesTotal, mapping.GameTotal);
        food.m_CaloriesTotal = mapping.GameTotal;
        if (gear.m_FoodWeight) gear.m_FoodWeight.m_CaloriesPerKG = mapping.GameDensity;
    }

    internal static void RefreshAll()
    {
        foreach (var gear in Resources.FindObjectsOfTypeAll<GearItem>())
        {
            RestoreGameUnits(gear);
            Apply(gear);
        }
        foreach (var key in Mappings.Where(pair => !pair.Value.Food).Select(pair => pair.Key).ToArray()) Mappings.Remove(key);
    }

    // Shared by BOTH GearItem.Serialize and FoodItem.Serialize. Native inlining
    // means neither hook can replace the other (see SaveGearFood's regression note).
    // Only the call that removes an active mapping owns runtime restoration.
    // A nested component save sees native units and returns null; its finalizer
    // must not Apply early while the outer save may still be copying fields.
    internal static GearItem? BeginSerialize(FoodItem food)
    {
        if (!food) return null;
        var gear = food.GetComponent<GearItem>();
        if (!gear || !Mappings.ContainsKey(food.GetInstanceID())) return null;
        RestoreGameUnits(gear);
        return gear;
    }
}
