namespace DesignPatterns.D22_Memento
{
    /// <summary>Caretaker: stores mementos in slots and hands them back untouched.</summary>
    public sealed class CheckpointKeeper
    {
        public const int Slots = 3;

        private readonly IHeroMemento[] slots = new IHeroMemento[Slots];
        private int last;

        public void Save(Hero hero, int slot = 0)
        {
            slots[slot] = hero.Save();
            last = slot;
        }

        public bool Restore(Hero hero, int slot)
        {
            if (slots[slot] == null) return false;
            hero.Restore(slots[slot]);
            return true;
        }

        public bool RestoreLast(Hero hero) => Restore(hero, last);
    }
}
