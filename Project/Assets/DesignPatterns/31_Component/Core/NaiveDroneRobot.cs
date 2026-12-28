namespace DesignPatterns.D31_Component
{
    public sealed class NaiveDroneRobot : NaiveRobot
    {
        // The pond line is copied from NaiveBoatRobot: it cannot inherit from both
        public override bool Handles(Zone zone) => zone == Zone.Pond || zone == Zone.Chasm;
    }
}
