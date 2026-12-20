using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace SetMoodTarget;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class SetMoodTargetPlugin : BaseUnityPlugin
{
    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);
    internal static ConfigFile PluginConfig;

    private void Awake()
    {
        PluginConfig = Config;
        Harmony.PatchAll();
    }

    private void OnDestroy()
    {
        Harmony.UnpatchSelf();
    }
}
