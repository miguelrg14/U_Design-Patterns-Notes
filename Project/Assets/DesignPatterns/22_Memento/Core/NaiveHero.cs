using System;

namespace DesignPatterns.D22_Memento
{
    /// <summary>A hero whose checkpoint is taken from outside. Only it can write its stamina.</summary>
    public sealed class NaiveHero
    {
        public int Health { get; set; } = 100;
        public int Position { get; set; }
        public int Stamina { get; private set; } = 80;

        public void Fight()
        {
            Health = Math.Max(0, Health - 35);
            Stamina = Math.Max(0, Stamina - 35);
            Position = Math.Min(Hero.LastStep, Position + 1);
        }
    }
}
