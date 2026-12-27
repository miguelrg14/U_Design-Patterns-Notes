namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class NaiveDoor : INaiveProp
    {
        public void Open() { }
        public void Ignite() { }
        public void Break() { }
    }
}
