namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class Torch : IIgnitable
    {
        public bool IsLit { get; private set; }

        public void Ignite() => IsLit = true;
    }
}
