namespace DesignPatterns.D07_AbstractFactory
{
    public sealed class IceKit : IRoomKit
    {
        public IWall CreateWall() => new IceWall();
        public IDoor CreateDoor() => new IceDoor();
        public IGuardian CreateGuardian() => new IceGuardian();
    }
}
