namespace DesignPatterns.D22_Memento
{
    /// <summary>Copies the values it can reach from outside, which is not all of them.</summary>
    public sealed class NaiveCheckpoint
    {
        private readonly int[] health = new int[CheckpointKeeper.Slots];
        private readonly int[] position = new int[CheckpointKeeper.Slots];
        private readonly bool[] used = new bool[CheckpointKeeper.Slots];
        private int last;

        public void Save(NaiveHero hero, int slot = 0)
        {
            health[slot] = hero.Health;
            position[slot] = hero.Position;
            // Stamina has a private setter, so there is no way to put it back
            used[slot] = true;
            last = slot;
        }

        public bool Restore(NaiveHero hero, int slot)
        {
            if (!used[slot]) return false;
            hero.Health = health[slot];
            hero.Position = position[slot];
            return true;
        }

        public bool RestoreLast(NaiveHero hero) => Restore(hero, last);
    }
}
