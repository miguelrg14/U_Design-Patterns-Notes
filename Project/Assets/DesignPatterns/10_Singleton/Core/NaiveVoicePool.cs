namespace DesignPatterns.D10_Singleton
{
    /// <summary>Enforces the limit, but only on itself.</summary>
    public sealed class NaiveVoicePool
    {
        public int InUse { get; private set; }

        public bool TryPlay(string clip)
        {
            if (InUse >= VoicePool.Capacity) return false;
            InUse++;
            return true;
        }

        public void Stop() => InUse = 0;
    }
}
