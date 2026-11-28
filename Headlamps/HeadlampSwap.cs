using UnityEngine;

namespace DvergrHeadlamp.Headlamps;

/// <summary>
/// Changing a headlamp's colour at the workbench. Each colour's recipe takes one material and swaps the headlamp you have
/// for that colour, keeping its slot, durability and maker, and putting it back on if you were wearing it. The plain
/// headlamp's recipe is crafted new from copper and a surtling core, but while you have a coloured headlamp it's a
/// free swap back to plain instead.
/// </summary>
internal static class HeadlampSwap
{
    private static Recipe _neutralRecipe;
    private static Piece.Requirement[] _neutralCost;

    /// <summary>
    /// The headlamp to recolour for a colour: the one being worn, otherwise the first in the inventory, as long as
    /// it's a different colour. Null when there's none.
    /// </summary>
    public static ItemDrop.ItemData Source(Player player, HeadlampColour target)
    {
        ItemDrop.ItemData worn = player.m_helmetItem;
        HeadlampColour wornColour = HeadlampColour.Of(worn);
        if (wornColour != null && wornColour != target)
        {
            return worn;
        }

        foreach (ItemDrop.ItemData item in player.GetInventory().GetAllItems())
        {
            HeadlampColour colour = HeadlampColour.Of(item);
            if (colour != null && colour != target)
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>
    /// Whether crafting this recipe swaps a headlamp rather than making a new one: always for a colour, and for the
    /// plain headlamp while a coloured one is at hand.
    /// </summary>
    public static bool IsSwap(Player player, Recipe recipe)
    {
        HeadlampColour target = HeadlampColour.Of(recipe);
        if (target == null)
        {
            return false;
        }

        if (!target.IsNeutral)
        {
            return true;
        }

        ItemDrop.ItemData source = Source(player, target);
        return source != null && !HeadlampColour.Of(source).IsNeutral;
    }

    /// <summary>
    /// Each frame the inventory is open: the plain headlamp's recipe costs nothing while it would be a swap back from
    /// a coloured headlamp, and its usual copper and surtling core otherwise. The crafting panel shows this cost.
    /// </summary>
    public static void UpdateNeutralCost(Player player)
    {
        if (_neutralRecipe == null)
        {
            if (ObjectDB.instance == null)
            {
                return;
            }

            foreach (Recipe recipe in ObjectDB.instance.m_recipes)
            {
                if (HeadlampColour.Of(recipe) == HeadlampColour.Neutral)
                {
                    _neutralRecipe = recipe;
                    _neutralCost = recipe.m_resources;
                    break;
                }
            }

            if (_neutralRecipe == null)
            {
                return;
            }
        }

        Piece.Requirement[] cost = IsSwap(player, _neutralRecipe) ? [] : _neutralCost;
        if (_neutralRecipe.m_resources != cost)
        {
            _neutralRecipe.m_resources = cost;
        }
    }

    /// <summary>
    /// The colours are only learned once the plain Headlamp's recipe is, so the material alone doesn't reveal them.
    /// </summary>
    public static bool Unlocked(Player player, Recipe recipe)
    {
        HeadlampColour target = HeadlampColour.Of(recipe);
        return target == null || target.IsNeutral || player.IsRecipeKnown(HeadlampColour.Neutral.Token);
    }

    /// <summary>
    /// After the game checks a recipe's requirements: a colour's recipe also needs a headlamp of another colour to
    /// swap, so the material alone doesn't make one.
    /// </summary>
    public static bool HaveHeadlampFor(Player player, Recipe recipe)
    {
        HeadlampColour target = HeadlampColour.Of(recipe);
        return target == null || target.IsNeutral || Source(player, target) != null;
    }

    /// <summary>
    /// In place of the game's crafting, for a swap. Returns false when the recipe isn't a swap, so the game crafts
    /// as usual.
    /// </summary>
    public static bool TrySwap(InventoryGui gui, Player player, Recipe recipe)
    {
        if (!IsSwap(player, recipe))
        {
            return false;
        }

        HeadlampColour target = HeadlampColour.Of(recipe);
        ItemDrop.ItemData source = Source(player, target);
        bool free = player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoCraftCost);
        if (source == null || (!free && !player.HaveRequirements(recipe, discover: false, qualityLevel: 1)))
        {
            return true;
        }

        Inventory inventory = player.GetInventory();
        bool worn = player.IsItemEquiped(source);
        if (worn)
        {
            player.UnequipItem(source, triggerEquipEffects: false);
        }

        Vector2i slot = source.m_gridPos;
        _ = inventory.RemoveItem(source);
        ItemDrop.ItemData swapped = inventory.AddItem(target.Prefab, 1, source.m_quality, 0, source.m_crafterID,
            source.m_crafterName, slot, cheated: false, pickedUp: false, dropIfFullInv: false);
        if (swapped == null)
        {
            // Shouldn't happen, as the old headlamp's slot was just freed; put it back as it was.
            _ = inventory.AddItem(source, slot);
            if (worn)
            {
                _ = player.EquipItem(source, triggerEquipEffects: false);
            }

            return true;
        }

        swapped.m_durability = Mathf.Min(source.m_durability, swapped.GetMaxDurability());
        if (!free)
        {
            player.ConsumeResources(recipe.m_resources, 1);
        }

        if (worn)
        {
            _ = player.EquipItem(swapped);
        }

        CraftingStation station = player.GetCurrentCraftingStation();
        if (station != null)
        {
            _ = station.m_craftItemDoneEffects.Create(player.transform.position, Quaternion.identity);
        }

        gui.UpdateCraftingPanel();
        return true;
    }
}
