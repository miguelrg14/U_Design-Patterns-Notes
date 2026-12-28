namespace DesignPatterns.D31_Component
{
    public sealed class Hull : IRobotPart
    {
        public bool Handles(Zone zone) => zone == Zone.Pond;
    }
}
