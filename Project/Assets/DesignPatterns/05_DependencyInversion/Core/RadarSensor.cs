namespace DesignPatterns.D05_DependencyInversion
{
    public sealed class RadarSensor : ITargetSensor
    {
        public bool Fog { get; set; }

        public bool Detects(Intruder intruder) => !Fog;
    }
}
