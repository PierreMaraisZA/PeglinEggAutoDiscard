# Changelog

## 1.0.0

- First release, built for Peglin v2.0.19.
- When the Egg orb is drawn in battle and its aim line appears, a discard is spent on it automatically, through the game's own discard so discard relics still trigger.
- Each Egg is discarded at most once.
- Waits while the game is paused, a window is open or orbs are being inspected.
- Mirrorb copies and Eggs that persist after a shot are left alone.
- With no discards left the Egg stays loaded and a warning is written to the log.
- `Enabled` setting in `BepInEx/config/PeglinEggAutoDiscard.cfg`.
