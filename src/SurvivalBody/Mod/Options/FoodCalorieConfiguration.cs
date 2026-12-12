using System.Reflection;
using MelonLoader;
using MelonLoader.Utils;

namespace SurvivalBody.Mod.Options;

internal static class FoodCalorieConfiguration
{
    internal static FoodCalorieTable Table { get; private set; } = null!;
    internal static string FilePath => Path.Combine(MelonEnvironment.ModsDirectory, "SurvivalBody", "FoodCalories.json");

    internal static void Initialize(MelonLogger.Instance logger)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SurvivalBody.FoodCalories.json")
            ?? throw new InvalidOperationException("Bundled food calorie table is missing.");
        using var reader = new StreamReader(stream);
        var defaults = reader.ReadToEnd();
        Table = FoodCalorieTable.Parse(defaults);
        try
        {
            if (!File.Exists(FilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, defaults);
            }
            Table = FoodCalorieTable.Parse(File.ReadAllText(FilePath));
            logger.Msg($"Loaded {Table.Foods.Count} food calorie definitions from {FilePath}.");
        }
        catch (Exception exception)
        {
            logger.Error($"FoodCalories.json could not be loaded; using bundled values without overwriting the file: {exception.Message}");
        }
    }
}
