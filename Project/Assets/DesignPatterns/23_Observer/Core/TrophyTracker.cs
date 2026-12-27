namespace DesignPatterns.D23_Observer
{
    /// <summary>Gives the trophy the first time the boss drops to a quarter or less.</summary>
    public sealed class TrophyTracker
    {
        public const int Threshold = Boss.MaxHealth / 4;

        public bool Earned { get; private set; }

        public void Follow(Boss boss)
        {
            Unfollow(boss);
            boss.HealthChanged += OnHealthChanged;
            Check(boss.Health);
        }

        public void Unfollow(Boss boss) => boss.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(HealthChange change) => Check(change.Current);

        private void Check(int health) => Earned |= health <= Threshold;
    }
}
