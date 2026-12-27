namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class WoodenDoor : IOpenable, IIgnitable, IBreakable
    {
        public bool IsOpen { get; private set; }
        public bool IsLit { get; private set; }
        public bool IsBroken { get; private set; }

        public void Open() => IsOpen = true;

        public void Ignite() => IsLit = true;

        public void Break() => IsBroken = true;
    }
}
