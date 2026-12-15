# Building PeglinEggAutoDiscard

## Prerequisites

- .NET 8 SDK (`dotnet --version`).
- Peglin installed, with BepInEx 5 (the game's `BepInEx\core` folder must exist).
- The default game path is `C:\Program Files (x86)\Steam\steamapps\common\Peglin`. Pass another path with
  `-p:GamePath="D:\Games\Peglin"`.

## Commands

```powershell
dotnet test tests\PeglinEggAutoDiscard.Tests.csproj
dotnet build PeglinEggAutoDiscard.csproj -c Release   # player build, copies to BepInEx\plugins\PeglinEggAutoDiscard
powershell -ExecutionPolicy Bypass -File pack.ps1   # tests, Release build, dist\PierreMarais-PeglinEggAutoDiscard-<version>.zip
```

`pack.ps1` needs `README.md`, `CHANGELOG.md` and `icon.png`, which are written at release time.

## Layout

- `src/Core/EggDiscardRule.cs` — Unity-free decision: discard, wait, or warn that no discard is left.
- `src/Core/OncePerKey.cs` — makes sure each loaded orb gets at most one discard and one warning.
- `src/EggWatcher.cs` — reads the battle each frame and presses the game's discard.
- `src/Plugin.cs` — BepInEx entry point and config.

## How it works

A shot Egg cracks on its first normal peg hit (`PachinkoBall.OnCollisionEnter2D`, the `EggPachinko` check) and the
game removes it from the deck unless it is a Mirrorb copy or still has persistence charges.

`EggWatcher` checks `BattleController.Instance.activePachinkoBall` every frame. When it carries `EggPachinko`, the
battle is in `AWAITING_SHOT`, the orb is armed (its `TrajectorySimulation` is enabled, which `ArmBallForShot` does after the draw animation), the mod has not already discarded that same orb, and `NumShotsDiscarded < MaxDiscardedShots`, it invokes
`OrbDiscardButton.OnOrbDiscardButtonClicked` — the same event the discard button and the controller's Back button
fire — so `BattleController.AttemptOrbDiscard` runs with all its normal checks, costs and relic effects. No Harmony
patches are used.

It never presses discard when none are left, because the game would then flash the No-Discard relic.
