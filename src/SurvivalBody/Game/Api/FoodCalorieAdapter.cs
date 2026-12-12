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

    // Food serialization also runs outside GearItem.Serialize (e.g. scene persistence).
    internal static GearItem? BeginSerialize(FoodItem food)
    {
        var gear = food.GetComponent<GearItem>();
        if (!gear || !Mappings.ContainsKey(food.GetInstanceID())) return null;
        RestoreGameUnits(gear);
        return gear;
    }
}
