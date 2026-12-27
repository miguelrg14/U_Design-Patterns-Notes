namespace DesignPatterns.D28_LanternKeep
{
    // The kinds are immutable, so surviving a Play session is harmless
#pragma warning disable UAL0010, UAL0013
    /// <summary>Shared read-only numbers. Enemy kinds differ in nothing else, so they need no subclasses.</summary>
    public sealed class EnemyKind
    {
        public static readonly EnemyKind Runner = new EnemyKind("Runner", 22, 1.4f, 1);
        public static readonly EnemyKind Shade = new EnemyKind("Shade", 38, 1f, 1);
        public static readonly EnemyKind Brute = new EnemyKind("Brute", 90, 0.6f, 3);

        public readonly string Name;
        public readonly int Health;
        /// <summary>Cells per second.</summary>
        public readonly float Speed;
        public readonly int LightCost;

        private EnemyKind(string name, int health, float speed, int lightCost)
        {
            Name = name;
            Health = health;
            Speed = speed;
            LightCost = lightCost;
        }
    }
}
