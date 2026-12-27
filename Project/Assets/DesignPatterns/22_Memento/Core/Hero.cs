using System;

namespace DesignPatterns.D22_Memento
{
    /// <summary>Originator: the only class that can read and write a saved state.</summary>
    public sealed class Hero
    {
        public const int LastStep = 4;

        public event Action Changed;

        public int Health { get; private set; } = 100;
        public int Position { get; private set; }
        public int Stamina { get; private set; } = 80;

        public void Fight()
        {
            Health = Math.Max(0, Health - 35);
            Stamina = Math.Max(0, Stamina - 35);
            Position = Math.Min(LastStep, Position + 1);
            Changed?.Invoke();
        }

        public IHeroMemento Save() => new Memento(this);

        public void Restore(IHeroMemento memento)
        {
            if (!(memento is Memento saved) || saved.Owner != this)
                throw new ArgumentException("This memento was not saved by this hero.", nameof(memento));
            Health = saved.Health;
            Position = saved.Position;
            Stamina = saved.Stamina;
            Changed?.Invoke();
        }

        // Private and nested: the caretaker can hold it, but cannot look inside
        private sealed class Memento : IHeroMemento
        {
            public readonly Hero Owner;
            public readonly int Health, Position, Stamina;

            public Memento(Hero hero)
            {
                Owner = hero;
                Health = hero.Health;
                Position = hero.Position;
                Stamina = hero.Stamina;
            }

            public string Label => "step " + Position + ", health " + Health;
        }
    }
}
