namespace DesignPatterns.D05_DependencyInversion
{
    public sealed class Intruder
    {
        /// <summary>From 0, silent, to 10.</summary>
        public readonly int Noise;

        public Intruder(int noise) => Noise = noise;
    }
}
