# Dvergr Headlamp: Design

What the mod is meant to be, how its parts fit together, and what was decided on the way. How each part works in detail is in the comments of its class.

## Aim

A light for your head early in the game, in a colour of your choice. It's for comfort and looks, not a rare reward: the plain headlamp and every colour are cheap.

## How It Works

1. **The items** (`Prefabs/`): one item per colour, each a copy of the game's Dvergr Circlet with its light and stone recoloured. The game has no visual variants for helmets, and with an item per colour every player sees the right light without any syncing of our own.
2. **Changing colour** (`HeadlampSwap`): a colour's recipe takes one material and swaps the headlamp you have for that colour. The slot, durability and maker stay, and the one you're wearing is swapped first. The recipes are learned after the plain headlamp's.
3. **Brightness** (`HeadlampBrightness`, `HolderBrightness`): one key goes through Dim, Normal, Bright and Off. `HeadlampLight` reads the level from whatever holds the headlamp: a player, a stand or a pet.

The circlet's light is called "Point light" in the game's files, but it's a spot light.

## Saved Data

All three use the key `dvergrheadlamp_brightness`.

| Where | What |
|---|---|
| The character | Their own brightness |
| The player's network data | The same, so that others see it |
| A stand or pet | The brightness of the headlamp on it |

Only the owner of a stand or pet writes to it. Anyone else asks the owner with the RPC `DvergrHeadlamp_SetBrightness`.

Everyone needs the mod (`EveryoneMustHaveMod`), as it adds items.

## Decisions

- **The plain headlamp costs 1 copper and 1 surtling core**, so it can be made early.
- **One easy material per colour:** Greydwarf Eye for blue, Guck for green, Amber for orange, Amber Pearl for pink and Ruby for red. Going back to plain is free.
- **The words are "materials", not "gems"**, as most of them aren't gems.
- **Stands need access to the ward's area. Pets only listen to their owner.**
- **A headlamp that is taken off a stand or pet leaves Normal behind**, and one on the ground always shines at Normal.
- **The items are always registered**, so headlamps in a world survive a game update that breaks part of the mod. If the swap breaks, its recipes turn off.

## Other Mods

- **Bonded Companion** lets pets wear a headlamp. This mod reads the pet's owner from its saved `bondedcompanion_owner`.
