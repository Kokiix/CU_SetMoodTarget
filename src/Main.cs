using BepInEx;
using HarmonyLib;

namespace SetMoodTarget;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class SetMoodTargetPlugin : BaseUnityPlugin
{
    private static readonly Harmony Harmony = new(MyPluginInfo.PLUGIN_GUID);

    private void Awake()
    {
        Harmony.PatchAll();
    }

    private void OnDestroy()
    {
        Harmony.UnpatchSelf();
    }
}
