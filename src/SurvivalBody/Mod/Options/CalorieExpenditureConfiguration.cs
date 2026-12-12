using System.Reflection;
using MelonLoader;
using MelonLoader.Utils;

namespace SurvivalBody.Mod.Options;

internal static class CalorieExpenditureConfiguration
{
    internal static CalorieExpenditureProfile Profile { get; private set; } = null!;
    internal static string FilePath => Path.Combine(MelonEnvironment.ModsDirectory, "SurvivalBody", "CalorieExpenditure.json");

    internal static void Initialize(MelonLogger.Instance logger)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SurvivalBody.CalorieExpenditure.json")
            ?? throw new InvalidOperationException("Bundled calorie expenditure profile is missing.");
        using var reader = new StreamReader(stream);
        var defaults = reader.ReadToEnd();
        Profile = CalorieExpenditureProfile.Parse(defaults);
        try
        {
            if (!File.Exists(FilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, defaults);
            }
            Profile = CalorieExpenditureProfile.Parse(File.ReadAllText(FilePath));
            logger.Msg($"Loaded calorie expenditure profile (starting mass {Profile.StartingBodyMassKg} kg) from {FilePath}.");
        }
        catch (Exception exception)
        {
            logger.Error($"CalorieExpenditure.json could not be loaded; using bundled values without overwriting the file: {exception.Message}");
        }
    }
}
