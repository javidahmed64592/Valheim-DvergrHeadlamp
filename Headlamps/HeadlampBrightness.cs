using BepInEx.Configuration;

using DvergrHeadlamp.Core;

using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// How bright the headlamp shines, cycled with a key while wearing one. Each character remembers its own, and it's
/// shared through the player's network data so everyone sees the same light (HeadlampLight applies it).
/// </summary>
internal static class HeadlampBrightness
{
    public enum Level
    {
        Dim = 0,
        Normal = 1,
        Bright = 2,
        Off = 3,
    }

    /// <summary>The key in the player's network data; read by every player's copy of the headlamp.</summary>
    public static readonly int ZdoKey = "dvergrheadlamp_brightness".GetStableHashCode();

    /// <summary>Where the character keeps its choice between sessions.</summary>
    private const string SaveKey = "dvergrheadlamp_brightness";

    private static KeyBinding _key;

    public static void BindConfig(ConfigFile config)
    {
        _key = KeyBinding.Bind(config, "Keybinds", "Brightness", KeyCode.I, KeyModifier.None,
            "While wearing a headlamp, changes its brightness: dim, normal, bright or off. Other players see it too.");
    }

    /// <summary>How much brighter than the Dvergr Circlet's light each level is; 0 is off.</summary>
    public static float Factor(Level level)
    {
        return level switch
        {
            Level.Dim => 0.5f,
            Level.Bright => 1.75f,
            Level.Off => 0f,
            _ => 1f,
        };
    }

    /// <summary>Each frame: shares the character's brightness and reads the key.</summary>
    public static void Update(Player player)
    {
        if (player == null || player.m_nview == null || !player.m_nview.IsValid() || !player.m_nview.IsOwner())
        {
            return;
        }

        Level level = Saved(player);
        ZDO zdo = player.m_nview.GetZDO();
        if (zdo.GetInt(ZdoKey, (int)Level.Normal) != (int)level)
        {
            zdo.Set(ZdoKey, (int)level);
        }

        if (Blocked() || HeadlampColour.Of(player.m_helmetItem) == null || !_key.IsDown())
        {
            return;
        }

        level = (Level)(((int)level + 1) % 4);
        player.m_customData[SaveKey] = ((int)level).ToString(System.Globalization.CultureInfo.InvariantCulture);
        zdo.Set(ZdoKey, (int)level);
        player.Message(MessageHud.MessageType.TopLeft,
            Localization.instance.Localize("$dvergrheadlamp_brightness", "$dvergrheadlamp_level_" + level.ToString().ToLowerInvariant()));
    }

    private static Level Saved(Player player)
    {
        return player.m_customData.TryGetValue(SaveKey, out string text)
            && int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int value)
            && value is >= 0 and <= 3
            ? (Level)value
            : Level.Normal;
    }

    private static bool Blocked()
    {
        return Menu.IsVisible()
            || (Chat.instance != null && Chat.instance.HasFocus())
            || Console.IsVisible()
            || TextInput.IsVisible();
    }
}
