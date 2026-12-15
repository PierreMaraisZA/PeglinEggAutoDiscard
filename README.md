# PeglinEggAutoDiscard

Never crack your Egg by accident. When the Egg orb is drawn in battle, PeglinEggAutoDiscard spends a discard on it for you.

## Features

- **The Egg is discarded as soon as it is ready.** Once the Egg is loaded and its aim line appears, the mod presses discard for you, so it is never fired by mistake.
- **It uses one of your normal discards.** The discard counter goes up exactly as if you pressed the button yourself.
- **Discard relics still trigger.** Relics that react to a discard work as usual, because the mod uses the game's own discard.
- **Each Egg is discarded once.** The mod never spends a second discard on the same Egg.
- **Menus come first.** Nothing happens while the game is paused, a window is open or you are inspecting orbs; the Egg is discarded when you return.
- **Only Eggs that can break.** Mirrorb copies and Eggs that stay in play after a shot are left alone.
- **One switch.** Turn the mod off in its config file without uninstalling it.

## Installation

**With a mod manager (recommended):**
1. Install r2modman or the Thunderstore Mod Manager.
2. Search for PeglinEggAutoDiscard and install it. BepInEx is installed for you.
3. Launch Peglin.

**Manually:**
1. Install [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).
2. Put `PeglinEggAutoDiscard.dll` in `Peglin/BepInEx/plugins/`.
3. Start the game once to create the config file.

## Settings

Change these in `BepInEx/config/PeglinEggAutoDiscard.cfg` (start the game once to create it). Restart the game after changing them.

| Setting | Default | What it does |
|---|---|---|
| `Enabled` | true | Spend a discard on the Egg automatically when it is drawn in battle |

## Compatibility

- Built for **Peglin v2.0.19**. On other versions the mod writes a warning to the log, as some features may not work.
- Requires [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).

## Good to know

- **With no discards left, the Egg stays loaded.** The mod does nothing and writes a warning to the log; shooting the Egg can still break it.
- **Works with any input.** Keyboard, mouse and controller all behave the same, because the mod never simulates a key press.
- **Saves are untouched.** The only file the mod writes is its own `BepInEx/config/PeglinEggAutoDiscard.cfg`.

## Some of my other mods

- [PeglinBalatroScore](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinBalatroScore/) — a Balatro-style pegs × damage score, with flames and a bomb chest.
- [PeglinFonts](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinFonts/) — change the font of every text in the game.
- [PeglinKeybinds](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinKeybinds/) — rebind keyboard and controller controls from inside the game.
- [PeglinMaxSpeed](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinMaxSpeed/) — play at up to 15× speed without physics bugs.
- [PeglinQuickRestart](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinQuickRestart/) — hold a button to restart your run.
- [PeglinRelicRerolls](https://thunderstore.io/c/peglin/p/PierreMarais/PeglinRelicRerolls/) — reroll the relics you're offered.

[Check out all my Peglin mods](https://old.thunderstore.io/c/peglin/p/PierreMarais/)

### [Please consider buying me a coffee ☕](https://ko-fi.com/pierremarais)
