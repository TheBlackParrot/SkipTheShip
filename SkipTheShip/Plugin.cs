using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SkipTheShip;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private static readonly Harmony HarmonyInstance = new(MyPluginInfo.PLUGIN_GUID);
    private static ManualLogSource _logger = null!;

    private void Awake()
    {
        _logger = Logger;
        
        HarmonyInstance.PatchAll();
        
        _logger.LogInfo("Plugin loaded");
    }

    private void OnDestroy()
    {
        HarmonyInstance.UnpatchSelf();
    }

    [HarmonyPatch]
    public class ThePatch
    {
        [HarmonyPatch(typeof(XDMenuPlay.LaunchToGameTransitionTimeline), nameof(XDMenuPlay.LaunchToGameTransitionTimeline.IsComplete))]
        [HarmonyPrefix]
        // ReSharper disable once InconsistentNaming
        private static bool SkipTheShip(ref bool __result)
        {
            __result = true;
            return false;
        }
    }
}