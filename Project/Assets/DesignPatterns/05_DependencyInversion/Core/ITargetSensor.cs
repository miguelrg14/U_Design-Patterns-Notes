namespace DesignPatterns.D05_DependencyInversion
{
    /// <summary>What the tower needs, in the tower's words. Sensors adapt to it.</summary>
    public interface ITargetSensor
    {
        bool Detects(Intruder intruder);
    }
}
