namespace DesignPatterns.D25_Strategy
{
    /// <summary>Result of one shot.</summary>
    public sealed class Shot
    {
        public readonly Creep Target;
        public readonly int Damage;

        public Shot(Creep target, int damage)
        {
            Target = target;
            Damage = damage;
        }

        public bool Killed => Target.Health <= 0;
    }
}
