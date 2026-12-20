using System.Collections.Generic;
using System.Reflection.Emit;
using BepInEx.Configuration;
using HarmonyLib;

namespace SetMoodTarget.Patches;

[HarmonyPatch]
public class PatchBody
{
    private static ConfigEntry<float> _moodTarget;

    private static void Prepare()
    {
        _moodTarget = SetMoodTargetPlugin.PluginConfig.Bind("Default", "Default Mood Target", defaultValue: 0f,
            "Mood trends toward this value at all times");
    }

    [HarmonyTranspiler]
    [HarmonyPatch(typeof(Body), nameof(Body.HandleBody))]
    [HarmonyPatch(typeof(Body), nameof(Body.HandlePeriodicChecks))]
    private static IEnumerable<CodeInstruction> SetHappinessTarget(IEnumerable<CodeInstruction> instructions)
    {
        var happiness = AccessTools.Field(typeof(Body), nameof(Body.happiness));
        var moodTarget = Transpilers.EmitDelegate(() => _moodTarget.Value);

        // assumes something like "CLASS_FIELD = happiness 0f ... ;" i think
        return new CodeMatcher(instructions)
            .MatchForward(useEnd: true,
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld, happiness),
                new CodeMatch(OpCodes.Ldc_R4, operand: 0f))
            .ThrowIfInvalid("happiness pattern not found")
            .Set(moodTarget.opcode, moodTarget.operand)
            .InstructionEnumeration();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Body), nameof(Body.Awake))]
    private static void ReloadConfig()
    {
        SetMoodTargetPlugin.PluginConfig.Reload();
    }
}