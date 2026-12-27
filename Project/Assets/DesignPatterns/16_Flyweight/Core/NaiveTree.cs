namespace DesignPatterns.D16_Flyweight
{
    /// <summary>A tree that carries everything about itself, shared or not.</summary>
    public sealed class NaiveTree
    {
        public readonly string Name;
        public readonly int ColourCode;
        public readonly float[] Outline;
        public readonly float X, Z, Scale;

        public NaiveTree(string name, float x, float z, float scale)
        {
            Name = name;
            ColourCode = SpeciesCatalog.ColourOf(name);
            Outline = Outlines.Build(name);
            X = x;
            Z = z;
            Scale = scale;
        }
    }
}
