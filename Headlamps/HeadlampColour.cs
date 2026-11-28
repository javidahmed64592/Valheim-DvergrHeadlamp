using System.Collections.Generic;

using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// One colour of headlamp. Each is its own item, so other players see its light without any syncing of our own.
/// </summary>
internal sealed class HeadlampColour(string prefab, string token, string ingredient, Color light)
{
    /// <summary>The item's prefab name.</summary>
    public string Prefab { get; } = prefab;

    /// <summary>The translation token of the item's name.</summary>
    public string Token { get; } = token;

    /// <summary>The item that gives this colour, or null for the plain headlamp.</summary>
    public string Ingredient { get; } = ingredient;

    /// <summary>The colour of the lamp's light and of its glowing stone.</summary>
    public Color Light { get; } = light;

    public bool IsNeutral => Ingredient == null;

    /// <summary>The plain headlamp, crafted new, then every colour.</summary>
    public static readonly HeadlampColour Neutral =
        new("DvergrHeadlamp", "$item_dvergrheadlamp", null, new Color(1f, 0.93f, 0.82f));

    public static readonly IReadOnlyList<HeadlampColour> All =
    [
        Neutral,
        new("DvergrHeadlamp_Blue", "$item_dvergrheadlamp_blue", "GreydwarfEye", new Color(0.35f, 0.6f, 1f)),
        new("DvergrHeadlamp_Green", "$item_dvergrheadlamp_green", "Guck", new Color(0.45f, 1f, 0.35f)),
        new("DvergrHeadlamp_Orange", "$item_dvergrheadlamp_orange", "Amber", new Color(1f, 0.6f, 0.18f)),
        new("DvergrHeadlamp_Pink", "$item_dvergrheadlamp_pink", "AmberPearl", new Color(1f, 0.68f, 0.84f)),
        new("DvergrHeadlamp_Red", "$item_dvergrheadlamp_red", "Ruby", new Color(1f, 0.28f, 0.22f)),
    ];

    private static Dictionary<string, HeadlampColour> _byPrefab;

    /// <summary>The headlamp colour with this prefab name, or null when it isn't a headlamp.</summary>
    public static HeadlampColour Of(string prefab)
    {
        if (_byPrefab == null)
        {
            _byPrefab = [];
            foreach (HeadlampColour colour in All)
            {
                _byPrefab[colour.Prefab] = colour;
            }
        }

        return prefab != null && _byPrefab.TryGetValue(prefab, out HeadlampColour found) ? found : null;
    }

    /// <summary>The headlamp colour an item is, or null when it isn't a headlamp.</summary>
    public static HeadlampColour Of(ItemDrop.ItemData item)
    {
        return item?.m_dropPrefab != null ? Of(item.m_dropPrefab.name) : null;
    }

    /// <summary>The headlamp colour a recipe makes, or null when it isn't a headlamp recipe.</summary>
    public static HeadlampColour Of(Recipe recipe)
    {
        return recipe?.m_item != null ? Of(recipe.m_item.gameObject.name) : null;
    }
}
