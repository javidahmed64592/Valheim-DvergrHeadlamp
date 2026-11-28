using DvergrHeadlamp.Headlamps;

using HarmonyLib;

namespace DvergrHeadlamp.Patches;

/// <summary>Crafting a headlamp colour swaps the headlamp you have instead of making a new one.</summary>
[HarmonyPatch(typeof(InventoryGui), "DoCrafting")]
internal static class InventoryGui_DoCrafting_Patch
{
    private static bool Prefix(InventoryGui __instance, Player player)
    {
        return !HeadlampSwap.TrySwap(__instance, player, __instance.m_craftRecipe);
    }
}
