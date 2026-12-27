namespace DesignPatterns.D06_FactoryMethod
{
    /// <summary>A creature of a camp. The position is in metres from the centre of the camp.</summary>
    public abstract class Enemy
    {
        public int Number { get; private set; }
        public float X { get; private set; }
        public float Z { get; private set; }

        internal void Place(int number, int slot)
        {
            Number = number;
            // Rows of three, filled from the back of the camp to the front
            X = (slot % 3 - 1) * 0.9f;
            Z = 1.35f - slot / 3 * 0.9f;
        }
    }
}
