namespace PeglinEggAutoDiscard.Core
{
    /// <summary>
    /// Says yes the first time it sees a key and no while the key stays the same, so something about one loaded orb
    /// happens once, not every frame. A new key (the next orb) allows it again. Unity never reuses an instance ID
    /// within a session, so every new orb is a new key.
    /// </summary>
    public sealed class OncePerKey
    {
        private bool _hasKey;
        private int _key;

        /// <summary>True when <paramref name="key"/> is the last key passed to <see cref="First"/>. Changes nothing.</summary>
        public bool Seen(int key)
        {
            return _hasKey && _key == key;
        }

        public bool First(int key)
        {
            if (Seen(key))
            {
                return false;
            }
            _hasKey = true;
            _key = key;
            return true;
        }
    }
}
