namespace DesignPatterns.D16_Flyweight
{
    /// <summary>Stands for the heavy shared data of a species: 256 floats, 1 KB.</summary>
    public static class Outlines
    {
        public const int Points = 256;

        public static float[] Build(string species)
        {
            var random = new System.Random(species.Length * 31 + species[0]);
            var outline = new float[Points];
            for (int i = 0; i < Points; i++) outline[i] = 0.8f + 0.4f * (float)random.NextDouble();
            return outline;
        }
    }
}
