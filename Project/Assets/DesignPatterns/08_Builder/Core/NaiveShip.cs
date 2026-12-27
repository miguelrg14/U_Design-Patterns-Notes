namespace DesignPatterns.D08_Builder
{
    /// <summary>Four ints in a row: the compiler accepts them in any order.</summary>
    public sealed class NaiveShip
    {
        public NaiveShip(int hull, int engines, int guns, int cargo)
        {
            Hull = hull;
            Engines = engines;
            Guns = guns;
            Cargo = cargo;
        }

        public int Hull { get; }
        public int Engines { get; }
        public int Guns { get; }
        public int Cargo { get; }

        public int Speed => Ship.SpeedFor(Engines, Guns, Cargo);
    }
}
