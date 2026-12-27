using System;

namespace DesignPatterns.D03_LiskovSubstitution
{
    public sealed class Wagon : Unit, IMovable
    {
        public void Advance(float metres)
        {
            if (metres > 0f) Position = Math.Min(TrackEnd, Position + metres);
        }
    }
}
