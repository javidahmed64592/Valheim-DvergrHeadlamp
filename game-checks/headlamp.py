"""The headlamp's colours and brightness.

    devharness --profile Dev check game-checks/headlamp.py --use bin/Release/DvergrHeadlamp.dll
"""

import math
import time

MODS = ["DvergrHeadlamp"]

# Flat, open ground in the test world.
SITE = (-283, 283)
LEFTOVERS = ("piece_workbench", "itemstandh")
BRIGHTNESS = "dvergrheadlamp_brightness"
LEVELS = ("Dim", "Normal", "Bright", "Off")


def before_each(game):
    """Start at noon on open ground, unnoticed, with a plain headlamp on."""
    game.console("tod 0.5")
    game.console("env Clear")
    game.cheat("god", True)
    game.cheat("ghost", True)
    if not game.state()["takesInput"]:
        game.press("Escape")
    game.wait_until(lambda: game.state()["takesInput"], "the windows to close")
    if math.dist(game.state()["position"][::2], SITE) > 50:
        game.console(f"goto {SITE[0]} {SITE[1]}")
        game.wait_until(lambda: arrived(game), "the character to arrive", timeout=60)
        # The ground takes a moment to load around it.
        time.sleep(5)
    for prefab in LEFTOVERS:
        for left in game.find(prefab, radius=60):
            game.remove(left)
    game.move([SITE[0], 600, SITE[1]])
    if not lamp(game):
        game.give("DvergrHeadlamp", equip=True)
    game.expect(lamp(game)["equipped"], "the headlamp to be on")


def arrived(game):
    """Whether the character is standing still at the site, after the teleport."""
    before = game.state()["position"]
    time.sleep(0.5)
    after = game.state()["position"]
    return math.dist(after[::2], SITE) < 5 and math.dist(before, after) < 0.01 and after[1] > 31


def lamp(game):
    """The headlamp in the inventory, of any colour, or None."""
    return next((item for item in game.state()["inventory"] if item["prefab"].startswith("DvergrHeadlamp")), None)


def check_brightness(game):
    """I goes through bright, off, dim and normal, and saves each where other players can see it."""
    for level in ("Bright", "Off", "Dim", "Normal"):
        since = game.now()
        game.press("I")
        game.wait_for_message(f"Headlamp: {level}", since)
        saved = game.saved(game.state(), **{BRIGHTNESS: "int"})[BRIGHTNESS]
        game.expect(saved == LEVELS.index(level), f"{level} to be saved, not {saved}")


def check_colour_swap(game):
    """Crafting the blue headlamp at a workbench swaps the one that's worn, and crafting the plain one swaps it back."""
    game.console("nocost on")
    game.console("filtercraft headlamp")
    # From further than 2 m it says "Too far".
    game.stand_by(game.spawn("piece_workbench"), distance=0.9)
    game.press("E")
    game.wait_until(lambda: not game.state()["takesInput"], "the workbench to open")
    slot = lamp(game)["slot"]
    for colour, prefab in (("Blue Headlamp", "DvergrHeadlamp_Blue"), ("Headlamp", "DvergrHeadlamp")):
        game.click_on(colour)
        time.sleep(0.5)
        game.click_on("Craft")
        game.wait_until(lambda prefab=prefab: lamp(game)["prefab"] == prefab, f"the {colour}", timeout=10)
        lamps = [item for item in game.state()["inventory"] if item["prefab"].startswith("DvergrHeadlamp")]
        game.expect(len(lamps) == 1, f"one headlamp, not {len(lamps)}")
        game.expect(lamps[0]["equipped"] and lamps[0]["slot"] == slot, f"it to be worn and in its slot: {lamps[0]}")


def check_brightness_on_a_stand(game):
    """I while looking at a stand with a headlamp changes the stand's, and saves it there."""
    stand = game.spawn("itemstandh")
    game.save_on(stand, "item", "int", stable_hash("DvergrHeadlamp"))
    time.sleep(5)
    game.stand_by(stand)
    since = game.now()
    game.press("I")
    game.wait_for_message(": Bright", since)
    saved = game.saved(stand, **{BRIGHTNESS: "int"})[BRIGHTNESS]
    game.expect(saved == LEVELS.index("Bright"), f"bright to be saved on the stand, not {saved}")


def stable_hash(text):
    """The number the game saves for a prefab's name."""
    even = odd = 5381
    for i in range(0, len(text), 2):
        even = ((even << 5) + even ^ ord(text[i])) & 0xFFFFFFFF
        if i + 1 < len(text):
            odd = ((odd << 5) + odd ^ ord(text[i + 1])) & 0xFFFFFFFF
    number = (even + odd * 1566083941) & 0xFFFFFFFF
    return number - (1 << 32) if number >= 1 << 31 else number
