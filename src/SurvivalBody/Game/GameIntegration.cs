using System.Reflection;
using HarmonyLib;
using MelonLoader;

namespace SurvivalBody.Game;

internal static class GameIntegration
{
    internal static void Install(HarmonyLib.Harmony harmony, MelonLogger.Instance logger)
    {
        var resolved = new List<(GameHookMap.HookTarget Target, MethodInfo Method)>();
        var failures = new List<string>();

        foreach (var target in GameHookMap.Targets)
        {
            try
            {
                resolved.Add((target, target.Resolve()));
            }
            catch (Exception exception)
            {
                failures.Add(exception.Message);
            }
        }

        // Resolve the full map before attaching anything. A partial mapping is not a validated integration.
        if (failures.Count > 0)
        {
            foreach (var failure in failures)
                logger.Error(failure);
            logger.Error("Integration hooks were not installed. Update GameHookMap for this game build.");
            return;
        }

        var installed = new List<MethodInfo>();
        try
        {
            // Harmony annotations declare which adapters own each behavior. Bind them to the
            // prevalidated map instead of asking Harmony to independently resolve overloads.
            foreach (var patchType in typeof(GameIntegration).Assembly.GetTypes()
                .Where(type => type.Namespace == "SurvivalBody.Mod.Patches"))
            {
                var declarations = patchType.GetCustomAttributes<HarmonyPatch>().ToArray();
                if (declarations.Length == 0) continue;
                var declaration = declarations.FirstOrDefault(item => item.info.declaringType is not null)
                    ?? throw new InvalidOperationException($"No target declared for {patchType.FullName}.");
                var matches = resolved.Where(item => item.Target.Owner == declaration.info.declaringType
                    && item.Target.MethodName == declaration.info.methodName).ToArray();
                if (matches.Length != 1)
                    throw new InvalidOperationException($"Patch {patchType.FullName} is missing from GameHookMap.");
                var method = matches[0].Method;
                installed.Add(method);
                harmony.Patch(method, prefix: FindPatch(patchType, "Prefix"),
                    postfix: FindPatch(patchType, "Postfix"), finalizer: FindPatch(patchType, "Finalizer"));
            }
            logger.Msg($"Installed {installed.Count} patches. Hunger simulation is active during survival gameplay.");
        }
        catch (Exception exception)
        {
            foreach (var method in installed)
                harmony.Unpatch(method, HarmonyPatchType.All, harmony.Id);
            logger.Error($"Integration hooks were removed after an installation failure: {exception}");
        }
    }

    private static HarmonyMethod? FindPatch(Type type, string name)
        => type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static
            | BindingFlags.DeclaredOnly) is { } method ? new HarmonyMethod(method) : null;
}
