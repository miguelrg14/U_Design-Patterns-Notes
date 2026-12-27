namespace DesignPatterns.D11_Adapter
{
    public sealed class Kart
    {
        public const float ForwardSpeed = 4f;
        public const float SideSpeed = 3f;

        /// <summary>Metres from the middle of the road, positive to the right.</summary>
        public float Offset { get; private set; }
        public float Distance { get; private set; }

        public Steering Drive(ISteeringInput input, float dt)
        {
            Steering steering = input.Read();
            Distance += steering.Throttle * ForwardSpeed * dt;
            Offset += steering.Turn * steering.Throttle * SideSpeed * dt;
            return steering;
        }
    }
}
