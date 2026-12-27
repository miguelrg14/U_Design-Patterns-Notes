using System;

namespace DesignPatterns.D02_OpenClosed
{
    public sealed class CrossArea : IAreaShape
    {
        private readonly int radius;

        public CrossArea(int radius) => this.radius = radius;

        public bool Covers(int dx, int dy) => (dx == 0 || dy == 0) && Math.Abs(dx + dy) <= radius;
    }
}
