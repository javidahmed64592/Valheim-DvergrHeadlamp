using System.Collections.Generic;

using DvergrHeadlamp.Core;

using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// The brightness of a headlamp that isn't on a player: on an item stand, an armour stand or a pet (with Bonded
/// Companion). Looking at it and pressing the brightness key cycles its level, which is kept in the holder's network
/// data, so it's saved with the world and every player sees it. Only the data's owner writes it; anyone else asks the
/// owner with an RPC. When the headlamp is taken off, the holder goes back to normal brightness.
/// </summary>
internal static class HolderBrightness
{
    /// <summary>The patches that show the key on the hover text and listen for the RPC.</summary>
    public const string Feature = "Brightness on stands and pets";

    private const string SetRpc = "DvergrHeadlamp_SetBrightness";

    /// <summary>The player who bonded with a Bonded Companion pet; read by name, so that mod isn't needed.</summary>
    private static readonly int PetOwnerKey = "bondedcompanion_owner".GetStableHashCode();

    /// <summary>How long a level just asked for is shown before the owner's answer arrives.</summary>
    private const float PendingTime = 1f;

    /// <summary>Levels just asked for, so pressing again quickly moves on from them rather than the old level.</summary>
    private static readonly Dictionary<ZDOID, (HeadlampBrightness.Level Level, float Until)> Pending = [];

    /// <summary>Holders whose headlamp light went away; checked on the next frame, once any new one is in place.</summary>
    private static readonly List<ZNetView> MaybeEmptied = [];

    /// <summary>Listens for other players asking for a brightness on a holder this client owns.</summary>
    public static void RegisterRpc()
    {
        ZRoutedRpc.instance.Register<ZDOID, int>(SetRpc, RPC_SetBrightness);
    }

    /// <summary>The holder the player is looking at, if it has a headlamp whose brightness they may change.</summary>
    public static ZNetView Hovered(Player player)
    {
        if (player == null || !SafePatcher.IsOn(Feature))
        {
            return null;
        }

        GameObject hover = player.GetHoverObject();
        ZNetView holder = hover != null ? hover.GetComponentInParent<ZNetView>() : null;
        return holder != null && holder.IsValid() && HeadlampLight.IsOn(holder) && MayChange(player, holder) ? holder : null;
    }

    /// <summary>The level shown for a holder: one just asked for, or the one in its data.</summary>
    public static HeadlampBrightness.Level Current(ZNetView holder)
    {
        ZDO zdo = holder.GetZDO();
        if (Pending.TryGetValue(zdo.m_uid, out (HeadlampBrightness.Level Level, float Until) pending) && Time.time < pending.Until)
        {
            return pending.Level;
        }

        int level = zdo.GetInt(HeadlampBrightness.ZdoKey, (int)HeadlampBrightness.Level.Normal);
        return level is >= 0 and <= 3 ? (HeadlampBrightness.Level)level : HeadlampBrightness.Level.Normal;
    }

    /// <summary>Moves the holder's headlamp on to the next level and returns it.</summary>
    public static HeadlampBrightness.Level Cycle(ZNetView holder)
    {
        HeadlampBrightness.Level level = HeadlampBrightness.Next(Current(holder));
        ZDO zdo = holder.GetZDO();
        Pending[zdo.m_uid] = (level, Time.time + PendingTime);
        if (zdo.IsOwner() || !zdo.HasOwner())
        {
            if (!zdo.IsOwner())
            {
                zdo.SetOwner(ZDOMan.GetSessionID());
            }

            zdo.Set(HeadlampBrightness.ZdoKey, (int)level);
        }
        else
        {
            ZRoutedRpc.instance.InvokeRoutedRPC(zdo.GetOwner(), SetRpc, zdo.m_uid, (int)level);
        }

        return level;
    }

    /// <summary>What to call the holder in the message: the pet's or the stand's name.</summary>
    public static string NameOf(ZNetView holder)
    {
        if (holder.TryGetComponent(out Character character))
        {
            return character.GetHoverName();
        }

        ArmorStand armorStand = holder.GetComponentInChildren<ArmorStand>();
        if (armorStand != null)
        {
            return Localization.instance.Localize(armorStand.m_name);
        }

        Hoverable hoverable = holder.GetComponentInChildren<Hoverable>();
        return hoverable != null ? hoverable.GetHoverName() : "";
    }

    /// <summary>Called when a headlamp light goes away; its holder is checked on the next frame.</summary>
    public static void CheckEmptied(ZNetView holder)
    {
        MaybeEmptied.Add(holder);
    }

    /// <summary>
    /// Each frame: a holder this client owns that no longer has a headlamp goes back to normal brightness, so the
    /// next headlamp put on it lights up. A holder that was unloaded or destroyed is gone by now and is left alone,
    /// and a headlamp swapped for another in the same frame keeps its holder's level.
    /// </summary>
    public static void Update()
    {
        if (MaybeEmptied.Count == 0)
        {
            return;
        }

        foreach (ZNetView holder in MaybeEmptied)
        {
            if (holder == null || !holder.IsValid() || !holder.IsOwner() || holder.GetComponent<Player>() != null
                || HeadlampLight.IsOn(holder))
            {
                continue;
            }

            ZDO zdo = holder.GetZDO();
            if (zdo.GetInt(HeadlampBrightness.ZdoKey, (int)HeadlampBrightness.Level.Normal) != (int)HeadlampBrightness.Level.Normal)
            {
                zdo.Set(HeadlampBrightness.ZdoKey, (int)HeadlampBrightness.Level.Normal);
            }
        }

        MaybeEmptied.Clear();
    }

    /// <summary>
    /// Pets: only the player who bonded with it. Stands and other pieces: anyone a ward lets use them. Players have
    /// their own key, and a headlamp on the ground always shines at normal brightness.
    /// </summary>
    private static bool MayChange(Player player, ZNetView holder)
    {
        return holder.GetComponent<Player>() == null && holder.GetComponent<ItemDrop>() == null
            && holder.GetComponent<Ragdoll>() == null
            && (holder.TryGetComponent(out Character _)
                ? holder.GetZDO().GetLong(PetOwnerKey) == player.GetPlayerID()
                : PrivateArea.CheckAccess(holder.transform.position, 0f, flash: false));
    }

    /// <summary>On the holder's owner: sets the level another player asked for.</summary>
    private static void RPC_SetBrightness(long sender, ZDOID id, int level)
    {
        ZDO zdo = ZDOMan.instance.GetZDO(id);
        if (zdo != null && zdo.IsOwner() && level is >= 0 and <= 3)
        {
            zdo.Set(HeadlampBrightness.ZdoKey, level);
        }
    }
}
