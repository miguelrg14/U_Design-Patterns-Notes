namespace DesignPatterns.D16_Flyweight
{
    /// <summary>What differs from tree to tree, plus a reference to the shared part.</summary>
    public readonly struct PlantedTree
    {
        public readonly float X, Z, Scale;
        public readonly TreeSpecies Species;

        public PlantedTree(float x, float z, float scale, TreeSpecies species)
        {
            X = x;
            Z = z;
            Scale = scale;
            Species = species;
        }
    }
}
