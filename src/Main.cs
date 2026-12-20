using System;
using BepInEx;
using HarmonyLib;

namespace SetMoodTarget;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class SetMoodTargetPlugin : BaseUnityPlugin
{
    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);
    private KokiDebug _kokiDebugComponent;

    private void Awake()
    {
        Harmony.PatchAll();

        if (Environment.CommandLine.Contains("--koki-debug"))
            _kokiDebugComponent = gameObject.AddComponent<KokiDebug>();
    }

    private void OnDestroy()
    {
        Destroy(_kokiDebugComponent);
        Harmony.UnpatchSelf();
    }
}