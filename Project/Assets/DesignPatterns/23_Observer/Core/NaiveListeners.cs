namespace DesignPatterns.D23_Observer
{
    // Each of these asks the boss on a timer, so whatever happens between two questions is lost

    public sealed class NaiveHealthBar
    {
        public int Shown { get; private set; } = Boss.MaxHealth;

        public void Poll(Boss boss) => Shown = boss.Health;
    }

    public sealed class NaiveMusicDirector
    {
        public string Track { get; private set; } = "calm";

        public void Poll(Boss boss) => Track = MusicDirector.TrackFor(boss.Health);
    }

    public sealed class NaiveTrophyTracker
    {
        public bool Earned { get; private set; }

        public void Poll(Boss boss) => Earned |= boss.Health <= TrophyTracker.Threshold;
    }
}
