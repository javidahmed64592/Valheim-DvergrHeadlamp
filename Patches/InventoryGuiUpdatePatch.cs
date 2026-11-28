using DvergrHeadlamp.Headlamps;

using HarmonyLib;

namespace DvergrHeadlamp.Patches;

/// <summary>Before the inventory updates: sets what the plain headlamp's recipe costs right now.</summary>
[HarmonyPatch(typeof(InventoryGui), "Update")]
internal static class InventoryGui_Update_Patch
{
    private static void Prefix()
    {
        if (Player.m_localPlayer != null && InventoryGui.IsVisible())
        {
            HeadlampSwap.UpdateNeutralCost(Player.m_localPlayer);
        }
    }
}
