using System;

namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class NaiveChest : INaiveProp
    {
        public void Open() { }
        public void Ignite() => throw new NotSupportedException();
        public void Break() { }
    }
}
