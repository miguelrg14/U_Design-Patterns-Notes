using System;

namespace DesignPatterns.D04_InterfaceSegregation
{
    public sealed class NaiveTorch : INaiveProp
    {
        public void Open() => throw new NotSupportedException();
        public void Ignite() { }
        public void Break() => throw new NotSupportedException();
    }
}
