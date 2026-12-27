namespace DesignPatterns.D20_Iterator
{
    public sealed class Room
    {
        internal Room(int index) => Index = index;

        public int Index { get; }
    }
}
