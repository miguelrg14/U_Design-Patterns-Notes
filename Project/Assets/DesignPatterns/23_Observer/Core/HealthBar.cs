namespace DesignPatterns.D23_Observer
{
    public sealed class HealthBar
    {
        public int Shown { get; private set; } = Boss.MaxHealth;

        public void Follow(Boss boss)
        {
            Unfollow(boss);
            boss.HealthChanged += OnHealthChanged;
            Shown = boss.Health;
        }

        public void Unfollow(Boss boss) => boss.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(HealthChange change) => Shown = change.Current;
    }
}
