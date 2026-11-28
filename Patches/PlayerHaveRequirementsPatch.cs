using DvergrHeadlamp.Headlamps;

using HarmonyLib;

namespace DvergrHeadlamp.Patches;

/// <summary>
/// A headlamp colour's recipe is only learned once the plain Headlamp's is, and also needs a headlamp of another
/// colour to swap.
/// </summary>
[HarmonyPatch(typeof(Player), nameof(Player.HaveRequirements), [typeof(Recipe), typeof(bool), typeof(int), typeof(int)])]
internal static class Player_HaveRequirements_Patch
{
    private static void Postfix(Player __instance, Recipe recipe, bool discover, ref bool __result)
    {
        if (__result && !(discover ? HeadlampSwap.Unlocked(__instance, recipe) : HeadlampSwap.HaveHeadlampFor(__instance, recipe)))
        {
            __result = false;
        }
    }
}
