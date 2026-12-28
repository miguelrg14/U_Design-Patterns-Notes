namespace DesignPatterns.D33_DirtyFlag
{
    public sealed class WorkCounter
    {
        public int Recalculations { get; private set; }

        public void Add() => Recalculations++;
    }
}
