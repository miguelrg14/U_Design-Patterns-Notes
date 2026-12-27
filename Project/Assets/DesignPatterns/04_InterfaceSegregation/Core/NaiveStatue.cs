using System;

namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class NaiveStatue : INaiveProp
    {
        public void Open() => throw new NotSupportedException();
        public void Ignite() => throw new NotSupportedException();
        public void Break() { }
    }
}
