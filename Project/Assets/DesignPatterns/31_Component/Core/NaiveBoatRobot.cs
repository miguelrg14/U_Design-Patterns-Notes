namespace DesignPatterns.D31_Component
{
    public sealed class NaiveBoatRobot : NaiveRobot
    {
        public override bool Handles(Zone zone) => zone == Zone.Pond;
    }
}
