namespace DesignPatterns.D07_AbstractFactory
{
    public sealed class LavaKit : IRoomKit
    {
        public IWall CreateWall() => new LavaWall();
        public IDoor CreateDoor() => new LavaDoor();
        public IGuardian CreateGuardian() => new LavaGuardian();
    }
}
