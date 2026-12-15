using System;
using Battle;
using Battle.Pachinko;
using PeglinEggAutoDiscard.Core;
using PeglinUI;
using UI.OrbDisplay;
using UnityEngine;

namespace PeglinEggAutoDiscard
{
    /// <summary>
    /// Watches the loaded orb during battle. When it is an Egg that would break, it presses the game's own discard,
    /// exactly as the discard button or the controller's Back button does, so the game spends a discard and runs its
    /// normal discard effects. All the decisions live in <see cref="EggDiscardRule"/>.
    /// </summary>
    internal sealed class EggWatcher : MonoBehaviour
    {
        private readonly OncePerKey _noDiscardWarned = new OncePerKey();
        private readonly OncePerKey _discarded = new OncePerKey();
        private bool _errorLogged;

        private void Update()
        {
            try
            {
                Tick();
            }
            catch (Exception e)
            {
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    Plugin.Log.LogError($"Egg check failed; the mod will keep trying but may not work on this game version: {e}");
                }
            }
        }

        private void Tick()
        {
            if (!Plugin.Active || !BattleController.BattleActive)
            {
                return;
            }
            BattleController battle = BattleController.Instance;
            GameObject orb = battle == null ? null : battle.activePachinkoBall;
            if (orb == null)
            {
                return;
            }

            bool isEgg = orb.GetComponent<EggPachinko>() != null;
            PachinkoBall ball = orb.GetComponent<PachinkoBall>();
            PersistentOrb persist = orb.GetComponent<PersistentOrb>();
            TrajectorySimulation aim = orb.GetComponent<TrajectorySimulation>();
            int key = orb.GetInstanceID();

            EggDiscardState state = new EggDiscardState
            {
                Enabled = Plugin.Active,
                BattleActive = BattleController.BattleActive,
                AwaitingShot = BattleController.CurrentBattleState == BattleController.BattleState.AWAITING_SHOT,
                IsEgg = isEgg,
                // Mirrors the game's own check before it removes a cracked Egg from the deck.
                CanBeLost = ball != null && !ball.isMirrorb && (persist == null || !persist.shouldPersist),
                OrbAvailable = ball != null && ball.available,
                // The game turns the aim line on in ArmBallForShot, once the draw animation ends.
                Armed = aim != null && aim.enabled,
                AlreadyDiscarded = _discarded.Seen(key),
                Blocked = PauseMenu.Paused || GameBlockingWindow.windowOpen || ControllerInspection.CurrentlyInspecting ||
                          DeckInfoManager.populatingDisplayOrb,
                DiscardsUsed = battle.NumShotsDiscarded,
                MaxDiscards = battle.MaxDiscardedShots,
            };

            switch (EggDiscardRule.Decide(state))
            {
                case EggDiscardAction.Discard:
                    _discarded.First(key);
                    Plugin.Log.LogInfo($"Egg drawn; discarding it ({state.DiscardsUsed + 1}/{state.MaxDiscards}).");
                    OrbDiscardButton.OnOrbDiscardButtonClicked?.Invoke();
                    break;
                case EggDiscardAction.NoDiscardLeft:
                    if (_noDiscardWarned.First(key))
                    {
                        Plugin.Log.LogWarning("Egg drawn but no discards are left this battle. Shooting it will break it.");
                    }
                    break;
            }
        }
    }
}
