namespace DesignPatterns.D35_SpatialPartition
{
    public sealed class Mover
    {
        public float X, Z, VelocityX, VelocityZ;

        /// <summary>Another mover was within the radius in the last pass.</summary>
        public bool Near;

        public Mover(int index, float x, float z)
        {
            Index = index;
            X = x;
            Z = z;
        }

        public int Index { get; }
    }
}
