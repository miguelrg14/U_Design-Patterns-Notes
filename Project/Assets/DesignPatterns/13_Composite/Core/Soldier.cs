namespace DesignPatterns.D13_Composite
{
    public sealed class Soldier : IArmyNode
    {
        public float X { get; }
        public float Z { get; private set; }

        public Soldier(float x, float z)
        {
            X = x;
            Z = z;
        }

        public int Count => 1;

        public void Advance(float metres) => Z += metres;
    }
}
