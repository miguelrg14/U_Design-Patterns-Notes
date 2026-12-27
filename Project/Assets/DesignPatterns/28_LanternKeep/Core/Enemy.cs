namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>An enemy walking along its lane towards the lantern.</summary>
    public sealed class Enemy
    {
        public readonly EnemyKind Kind;
        public readonly int Lane;

        internal Enemy(EnemyKind kind, int lane)
        {
            Kind = kind;
            Lane = lane;
            Health = kind.Health;
            Position = Cell.Columns;
        }

        public int Health { get; internal set; }
        /// <summary>Cells left to the lantern.</summary>
        public float Position { get; internal set; }
        public bool Slowed => SlowSteps > 0;

        internal int SlowSteps;
    }
}
