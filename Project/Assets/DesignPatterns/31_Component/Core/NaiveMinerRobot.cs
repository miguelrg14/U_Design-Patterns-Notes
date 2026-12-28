namespace DesignPatterns.D31_Component
{
    public sealed class NaiveMinerRobot : NaiveRobot
    {
        public override bool Handles(Zone zone) => zone == Zone.Tunnel;
    }
}
