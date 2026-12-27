namespace DesignPatterns.D25_Strategy
{
    public sealed class Creep
    {
        public float X, Z;
        public int Health;
        public readonly float Speed;

        public Creep(float x, float z, int health, float speed)
        {
            X = x;
            Z = z;
            Health = health;
            Speed = speed;
        }
    }
}
