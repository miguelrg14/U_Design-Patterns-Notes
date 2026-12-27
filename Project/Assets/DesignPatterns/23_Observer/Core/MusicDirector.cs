namespace DesignPatterns.D23_Observer
{
    public sealed class MusicDirector
    {
        public string Track { get; private set; } = "calm";

        public static string TrackFor(int health) => health > 60 ? "calm" : health > 25 ? "battle" : "frenzy";

        public void Follow(Boss boss)
        {
            Unfollow(boss);
            boss.HealthChanged += OnHealthChanged;
            Track = TrackFor(boss.Health);
        }

        public void Unfollow(Boss boss) => boss.HealthChanged -= OnHealthChanged;

        private void OnHealthChanged(HealthChange change) => Track = TrackFor(change.Current);
    }
}
