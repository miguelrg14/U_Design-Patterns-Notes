namespace DesignPatterns.D31_Component
{
    public sealed class Lamp : IRobotPart
    {
        public bool Handles(Zone zone) => zone == Zone.Tunnel;
    }
}
