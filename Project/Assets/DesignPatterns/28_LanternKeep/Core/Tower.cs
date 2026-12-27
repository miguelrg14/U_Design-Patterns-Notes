namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>A tower on a cell. Its shot and its targeting are objects that can be swapped.</summary>
    public sealed class Tower
    {
        public const int Cost = 40;
        public const float Range = 2.5f;

        public readonly Cell Cell;

        internal Tower(Cell cell, IShot shot, ITargeting targeting)
        {
            Cell = cell;
            Shot = shot;
            Targeting = targeting;
        }

        public IShot Shot { get; internal set; }
        public ITargeting Targeting { get; internal set; }

        /// <summary>Steps until it can fire again.</summary>
        internal int Cooldown;

        public bool Reaches(Enemy enemy)
        {
            float along = enemy.Position - Cell.Position;
            float across = enemy.Lane - Cell.Lane;
            return along * along + across * across <= Range * Range;
        }
    }
}
