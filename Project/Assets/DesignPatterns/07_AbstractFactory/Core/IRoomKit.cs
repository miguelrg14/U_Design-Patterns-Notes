namespace DesignPatterns.D07_AbstractFactory
{
    /// <summary>Abstract factory: one create method per product of the family.</summary>
    public interface IRoomKit
    {
        IWall CreateWall();
        IDoor CreateDoor();
        IGuardian CreateGuardian();
    }
}
