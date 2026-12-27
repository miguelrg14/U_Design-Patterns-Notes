namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>What a tower fires. Immutable, so commands and checkpoints can keep a reference.</summary>
    public interface IShot
    {
        int Damage { get; }
        float SlowSeconds { get; }
        /// <summary>How many Power layers it has: each one makes the next dearer.</summary>
        int PowerLayers { get; }
        /// <summary>The layers, outermost first: "Frost(Power(Basic))".</summary>
        string Layers { get; }
    }

    public sealed class BasicShot : IShot
    {
        public int Damage => 4;
        public float SlowSeconds => 0f;
        public int PowerLayers => 0;
        public string Layers => "Basic";
    }

    /// <summary>Decorator: more damage, everything else from the wrapped shot.</summary>
    public sealed class PowerShot : IShot
    {
        public const int Bonus = 7;

        private readonly IShot inner;

        public PowerShot(IShot inner) => this.inner = inner;

        public int Damage => inner.Damage + Bonus;
        public float SlowSeconds => inner.SlowSeconds;
        public int PowerLayers => inner.PowerLayers + 1;
        public string Layers => "Power(" + inner.Layers + ")";
    }

    /// <summary>Decorator: slows the target. Each layer makes the chill last longer.</summary>
    public sealed class FrostShot : IShot
    {
        private readonly IShot inner;

        public FrostShot(IShot inner) => this.inner = inner;

        public int Damage => inner.Damage;
        public float SlowSeconds => inner.SlowSeconds + 1f;
        public int PowerLayers => inner.PowerLayers;
        public string Layers => "Frost(" + inner.Layers + ")";
    }
}
