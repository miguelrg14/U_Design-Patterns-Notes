namespace DesignPatterns.D05_DependencyInversion
{
    public sealed class SoundSensor : ITargetSensor
    {
        private readonly int threshold;

        public SoundSensor(int threshold) => this.threshold = threshold;

        public bool Detects(Intruder intruder) => intruder.Noise >= threshold;
    }
}
