using System.Collections.Generic;

namespace DesignPatterns.D08_Builder
{
    public sealed class Ship
    {
        internal Ship(int hull, int engines, int guns, int cargo, IReadOnlyList<ShipPart> parts)
        {
            Hull = hull;
            Engines = engines;
            Guns = guns;
            Cargo = cargo;
            Parts = parts;
        }

        public int Hull { get; }
        public int Engines { get; }
        public int Guns { get; }
        public int Cargo { get; }

        /// <summary>In the order they were added.</summary>
        public IReadOnlyList<ShipPart> Parts { get; }

        public int Speed => SpeedFor(Engines, Guns, Cargo);

        public static int SpeedFor(int engines, int guns, int cargo) => 60 * engines / (1 + guns + cargo);
    }
}
