namespace DesignPatterns.D31_Component
{
    public sealed class Rotor : IRobotPart
    {
        public bool Handles(Zone zone) => zone == Zone.Chasm;
    }
}
