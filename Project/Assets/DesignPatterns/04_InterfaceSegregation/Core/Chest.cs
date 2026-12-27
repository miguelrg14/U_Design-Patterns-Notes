namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class Chest : IOpenable, IBreakable
    {
        public bool IsOpen { get; private set; }
        public bool IsBroken { get; private set; }

        public void Open() => IsOpen = true;

        public void Break() => IsBroken = true;
    }
}
