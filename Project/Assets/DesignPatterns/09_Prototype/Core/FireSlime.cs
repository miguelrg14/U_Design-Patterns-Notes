namespace DesignPatterns.D09_Prototype
{
    public sealed class FireSlime : Slime
    {
        public FireSlime(int size, int heat) : base(size) => Heat = heat;

        private FireSlime(FireSlime source) : base(source) => Heat = source.Heat;

        public int Heat { get; }

        public override Slime Clone() => new FireSlime(this);
    }
}
