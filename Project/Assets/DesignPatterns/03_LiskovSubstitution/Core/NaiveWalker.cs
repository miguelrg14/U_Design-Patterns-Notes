using System;

namespace DesignPatterns.D03_LiskovSubstitution
{
    /// <summary>Base of every unit: all of them promise to walk.</summary>
    public class NaiveWalker
    {
        public float Position { get; private set; }

        public virtual void Advance(float metres)
        {
            if (metres > 0f) Position = Math.Min(Unit.TrackEnd, Position + metres);
        }
    }
}
