namespace PeglinEggAutoDiscard.Core
{
    /// <summary>What the watcher should do with the orb that is currently loaded.</summary>
    public enum EggDiscardAction
    {
        /// <summary>Not an Egg that could break, or the game isn't ready for a discard yet: do nothing this frame.</summary>
        None,

        /// <summary>Press the game's discard for the player.</summary>
        Discard,

        /// <summary>A breakable Egg is loaded but every discard this battle is used up; the player must deal with it.</summary>
        NoDiscardLeft,
    }

    /// <summary>A snapshot of the battle, read from the game each frame.</summary>
    public struct EggDiscardState
    {
        public bool Enabled;
        public bool BattleActive;

        /// <summary>The battle is waiting for the player to aim and shoot.</summary>
        public bool AwaitingShot;

        /// <summary>The loaded orb is an Egg.</summary>
        public bool IsEgg;

        /// <summary>
        /// Cracking this Egg would remove it from the deck. False for a Mirrorb copy or an orb that still has
        /// persistence charges: the game keeps those, so spending a discard on them would be a waste.
        /// </summary>
        public bool CanBeLost;

        /// <summary>The loaded orb is still being aimed (not fired).</summary>
        public bool OrbAvailable;

        /// <summary>The draw animation has finished and the orb is armed for a shot.</summary>
        public bool Armed;

        /// <summary>
        /// The mod already pressed discard for this exact orb. If the game kept it loaded (the last enemy died from
        /// a discard effect, or enemies were still acting), pressing again would only spend another discard.
        /// </summary>
        public bool AlreadyDiscarded;

        /// <summary>A pause menu, blocking window, orb inspection or orb-display animation is in the way.</summary>
        public bool Blocked;

        public int DiscardsUsed;
        public int MaxDiscards;
    }

    public static class EggDiscardRule
    {
        public static EggDiscardAction Decide(EggDiscardState s)
        {
            if (!s.Enabled || !s.BattleActive || !s.IsEgg || !s.CanBeLost)
            {
                return EggDiscardAction.None;
            }
            if (!s.AwaitingShot || !s.OrbAvailable || !s.Armed || s.AlreadyDiscarded)
            {
                return EggDiscardAction.None;
            }
            // Checked before Blocked so the warning still appears while, say, the pause menu is open.
            // Pressing discard with none left also makes the game flash its No-Discard relic, so never do that.
            if (s.DiscardsUsed >= s.MaxDiscards)
            {
                return EggDiscardAction.NoDiscardLeft;
            }
            return s.Blocked ? EggDiscardAction.None : EggDiscardAction.Discard;
        }
    }
}
