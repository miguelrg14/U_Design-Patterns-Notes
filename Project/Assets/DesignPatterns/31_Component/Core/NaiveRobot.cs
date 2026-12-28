namespace DesignPatterns.D31_Component
{
    /// <summary>Abilities come from the base class, and a class has only one.</summary>
    public abstract class NaiveRobot
    {
        public abstract bool Handles(Zone zone);
    }
}
