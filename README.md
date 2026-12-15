[![CI](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-dvergrheadlamp/ci.yml?branch=main&style=flat-square&label=CI&logo=github)](https://github.com/javidahmed64592/valheim-dvergrheadlamp/actions/workflows/ci.yml)
[![Package](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-dvergrheadlamp/package.yml?branch=main&style=flat-square&label=Package&logo=github)](https://github.com/javidahmed64592/valheim-dvergrheadlamp/actions/workflows/package.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# DvergrHeadlamp

Craft a Dvergr headlamp early on and change its light colour at a workbench with one easy-to-find material.

![Headlamps](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/headlamps.png)

The **Headlamp** looks like the Dvergr Circlet that Haldor sells and lights your way the same, but you can make it yourself once you have copper, and give its light a colour of your choice.

| Without a headlamp | With the Headlamp |
| :---: | :---: |
| ![No Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_no_lamp.png) | ![Plain Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_neutral_lamp.png) |

## Crafting It

Craft the Headlamp at a **Workbench**. It has the same armour and durability as the Dvergr Circlet, with soft white light.

| Material      | Amount |
| ------------- | ------ |
| Copper        | 1      |
| Surtling core | 1      |

![Headlamp Recipe](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/craft_menu_headlamp.png)

## Changing the Colour

At a Workbench, each colour has its own recipe. Crafting one swaps the headlamp you have for that colour, so you never end up with two. It keeps its inventory slot and durability, and stays on your head if you were wearing it.

| Colour | Cost              |
| ------ | ----------------- |
| Plain  | Free              |
| Blue   | 1 Greydwarf Eye   |
| Green  | 1 Guck            |
| Orange | 1 Amber           |
| Pink   | 1 Amber Pearl     |
| Red    | 1 Ruby            |

- The colours show up once you've learned the plain Headlamp's recipe. Each headlamp's icon shows its colour.
- Switch between colours as often as you like; each switch costs the material for the new colour.
- While you have a coloured headlamp, the plain Headlamp's recipe costs nothing and turns it back to white light.
- With several headlamps, the one you're wearing is changed first.
- Other players see your light's colour.

![Colour Recipes](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/craft_menu_colours.png)

### The Colours

| Colour | Worn | At night |
| :---: | :---: | :---: |
| Plain | ![Plain Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_neutral_lamp.png) | ![Plain Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_neutral_lamp.png) |
| Blue | ![Blue Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_blue_lamp.png) | ![Blue Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_blue_lamp.png) |
| Green | ![Green Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_green_lamp.png) | ![Green Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_green_lamp.png) |
| Orange | ![Orange Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_orange_lamp.png) | ![Orange Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_orange_lamp.png) |
| Pink | ![Pink Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_pink_lamp.png) | ![Pink Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_pink_lamp.png) |
| Red | ![Red Headlamp](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/model_red_lamp.png) | ![Red Light](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/raw/main/images/outside_red_lamp.png) |

## Brightness

While wearing a headlamp, press `I` to change its brightness: **Dim**, **Normal**, **Bright** or **Off**. A message shows the new level. Your character remembers it, and other players see it too.

Headlamps on an **item stand**, an **armour stand** or a **pet** (worn in its head slot with [Bonded Companion](https://thunderstore.io/c/valheim/p/Aestelwen/BondedCompanion/)) have their own brightness. Look at one and press `I`; the hover text shows the key and the current level.

- Each stand or pet keeps its level, saved with the world, and every player sees it.
- Anyone a ward lets use a stand can change its headlamp; only a pet's owner can change the pet's.
- When the headlamp is taken off, the stand or pet goes back to Normal for the next one.
- A headlamp on the ground always shines at Normal.

## Configuration

Settings are in the BepInEx config file `javidahmed64592.dvergrheadlamp.cfg`.
The brightness keybind has a key and a `Modifier` (`None`, `Shift`, `Ctrl` or `Alt`), both picked from a list, so combos like Shift + I can be bound.
Changes saved to the file apply straight away.

## Compatibility

- The headlamps are built from the vanilla Dvergr Circlet, so mods that change the circlet may change them too.
- Every player on a server needs the mod, as it adds new items.
- If a game update breaks the colour swap, the mod turns its recipes off and the log says so; headlamps you already have are kept.
- This mod has not been tested with a gamepad, only with keyboard and mouse.

## Uninstalling

Headlamps disappear from your inventory when the mod is removed. Nothing is saved to your world.

## License

This project is licensed under the MIT License - see the [LICENSE](https://github.com/javidahmed64592/Valheim-DvergrHeadlamp/blob/main/LICENSE) file for details.
