namespace DesignPatterns.D11_Adapter
{
    /// <summary>Makes the wheel speak the kart's interface. The only place that knows its units.</summary>
    public sealed class WheelAdapter : ISteeringInput
    {
        private readonly RetroWheel wheel;

        public WheelAdapter(RetroWheel wheel) => this.wheel = wheel;

        public Steering Read() => new Steering(
            (wheel.Angle - 450) / 450f,
            (255 - wheel.Pedal) / 255f);
    }
}
