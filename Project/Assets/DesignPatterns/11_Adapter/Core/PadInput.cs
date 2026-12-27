namespace DesignPatterns.D11_Adapter
{
    public sealed class PadInput : ISteeringInput
    {
        public float StickX { get; set; }
        public float Trigger { get; set; }

        public Steering Read() => new Steering(StickX, Trigger);
    }
}
