using DvergrHeadlamp.Headlamps;

using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;

using UnityEngine;

namespace DvergrHeadlamp.Prefabs;

/// <summary>
/// The headlamps: one item per colour, each a clone of the vanilla Dvergr Circlet with its light and glowing stone
/// recoloured. The plain one is crafted new at a workbench; the coloured ones swap the headlamp you have for that
/// colour (HeadlampSwap).
/// </summary>
internal static class HeadlampPrefabs
{
    private const string CircletPrefab = "HelmetDverger";
    private const string Workbench = "piece_workbench";
    private const string StoneMaterial = "dvergerhat_stone";

    /// <summary>
    /// Adds the items, and their recipes when the mod's patches are in. Without the patches a colour recipe would
    /// make a second headlamp instead of swapping, so then only the items are added, which keeps the headlamps
    /// players already have.
    /// </summary>
    public static void Register(bool withRecipes)
    {
        foreach (HeadlampColour colour in HeadlampColour.All)
        {
            ItemConfig config = new()
            {
                Name = colour.Token,
                Description = "$item_dvergrheadlamp_description",
                Enabled = withRecipes,
                CraftingStation = Workbench,
                MinStationLevel = 1,
                Requirements = colour.IsNeutral
                    ?
                    [
                        new RequirementConfig("Copper", 1),
                        new RequirementConfig("SurtlingCore", 1),
                    ]
                    : [new RequirementConfig(colour.Ingredient, 1)],
            };

            CustomItem item = new(colour.Prefab, CircletPrefab, config);
            Recolour(item.ItemPrefab, colour.Light);
            ItemDrop.ItemData.SharedData shared = item.ItemDrop.m_itemData.m_shared;
            if (shared.m_icons is { Length: > 0 })
            {
                shared.m_icons = [HeadlampIcons.Recolour(shared.m_icons[0], colour)];
            }

            _ = ItemManager.Instance.AddItem(item);
        }
    }

    /// <summary>The lamp's light and the stone that glows above it take the colour.</summary>
    private static void Recolour(GameObject prefab, Color colour)
    {
        foreach (Light light in prefab.GetComponentsInChildren<Light>(includeInactive: true))
        {
            light.color = colour;

            // Sets the brightness the wearer chose (HeadlampBrightness).
            HeadlampLight brightness = light.gameObject.AddComponent<HeadlampLight>();
            brightness.BaseIntensity = light.intensity;
            brightness.BaseRange = light.range;
        }

        foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(includeInactive: true))
        {
            Material[] materials = renderer.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null || !materials[i].name.StartsWith(StoneMaterial, System.StringComparison.Ordinal))
                {
                    continue;
                }

                // A copy, so the vanilla circlet keeps its own colour.
                Material stone = new(materials[i]) { name = StoneMaterial + "_" + prefab.name };
                Color tint = stone.GetColor("_Color");
                stone.SetColor("_Color", new Color(colour.r, colour.g, colour.b, tint.a));
                stone.SetColor("_EmissionColor", colour * 0.95f);
                materials[i] = stone;
                changed = true;
            }

            if (changed)
            {
                renderer.sharedMaterials = materials;
            }
        }
    }
}
