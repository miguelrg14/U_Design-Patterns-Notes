using System;

namespace DesignPatterns.D23_Observer
{
    /// <summary>Subject: announces every change and does not know who listens.</summary>
    public sealed class Boss
    {
        public const int MaxHealth = 100;

        public event Action<HealthChange> HealthChanged;

        public int Health { get; private set; } = MaxHealth;

        public void Hit(int damage) => SetHealth(Health - damage);

        public void Heal(int amount) => SetHealth(Health + amount);

        private void SetHealth(int value)
        {
            int previous = Health;
            Health = Math.Max(0, Math.Min(MaxHealth, value));
            if (Health != previous) HealthChanged?.Invoke(new HealthChange(previous, Health));
        }
    }
}
