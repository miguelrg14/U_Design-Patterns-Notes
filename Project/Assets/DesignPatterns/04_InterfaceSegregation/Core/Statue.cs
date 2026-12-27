namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class Statue : IBreakable
    {
        public bool IsBroken { get; private set; }

        public void Break() => IsBroken = true;
    }
}
