using BepInEx;
using BepInEx.Logging;

using DvergrHeadlamp.Core;
using DvergrHeadlamp.Headlamps;
using DvergrHeadlamp.Prefabs;

using HarmonyLib;

using Jotunn.Managers;
using Jotunn.Utils;

namespace DvergrHeadlamp;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency(Jotunn.Main.ModGuid)]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
public class DvergrHeadlampPlugin : BaseUnityPlugin
{
    public const string PluginGUID = "javidahmed64592.dvergrheadlamp";
    public const string PluginName = "Dvergr Headlamp";
    public const string PluginVersion = "0.3.0";

    internal static ManualLogSource _log;

    private Harmony _harmony;
    private static bool _recipes;

    private void Awake()
    {
        _log = Logger;

        _harmony = new Harmony(PluginGUID);

        // The items are added even if the patches fail, so headlamps players already have aren't lost; only the
        // recipes, which need the patches to swap colours, are left out then.
        _recipes = SafePatcher.PatchAll(_harmony, Config, Logger);

        HeadlampBrightness.BindConfig(Config);
        Translations.Load();
        PrefabManager.OnVanillaPrefabsAvailable += RegisterItems;

        ConfigReload.Watch(this, Logger);
    }

    private static void RegisterItems()
    {
        PrefabManager.OnVanillaPrefabsAvailable -= RegisterItems;
        HeadlampPrefabs.Register(_recipes);
    }

    /// <summary>
    /// Reads the brightness key, and sets emptied stands and pets back to normal brightness. If a patch breaks while
    /// playing, the mod turns itself off; the colour recipes go with it, as they'd make a second headlamp without the
    /// swap.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822", Justification = "Unity message")]
    private void Update()
    {
        HeadlampBrightness.Update(Player.m_localPlayer);
        HolderBrightness.Update();

        if (_recipes && !SafePatcher.ModEnabled && ObjectDB.instance != null)
        {
            _recipes = false;
            foreach (Recipe recipe in ObjectDB.instance.m_recipes)
            {
                if (HeadlampColour.Of(recipe) != null)
                {
                    recipe.m_enabled = false;
                }
            }
        }
    }

    private void OnDestroy()
    {
        ConfigReload.Stop();
        _harmony?.UnpatchSelf();
    }
}
