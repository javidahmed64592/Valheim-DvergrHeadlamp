using DvergrHeadlamp.Core;
using DvergrHeadlamp.Headlamps;

using HarmonyLib;

namespace DvergrHeadlamp.Patches;

/// <summary>When a world starts: listens for other players changing the brightness of a stand's or pet's headlamp.</summary>
[HarmonyPatch(typeof(Game), nameof(Game.Start))]
[Feature(HolderBrightness.Feature)]
internal static class Game_Start_Patch
{
    private static void Postfix()
    {
        HolderBrightness.RegisterRpc();
    }
}

/// <summary>
/// Looking at a stand or pet with a headlamp you may change: the hover text shows the brightness key and the current
/// level. Added after the hover text is built, so it follows whatever other mods show there.
/// </summary>
[HarmonyPatch(typeof(Hud), "UpdateCrosshair")]
[Feature(HolderBrightness.Feature)]
internal static class Hud_UpdateCrosshair_Patch
{
    private static void Postfix(Hud __instance, Player player)
    {
        ZNetView holder = HolderBrightness.Hovered(player);
        if (holder != null && __instance.m_hoverName != null)
        {
            __instance.m_hoverName.text += HeadlampBrightness.HoverLine(holder);
        }
    }
}
