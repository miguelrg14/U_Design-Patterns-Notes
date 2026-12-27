using System;

namespace DesignPatterns.D02_OpenClosed
{
    public sealed class SquareArea : IAreaShape
    {
        private readonly int radius;

        public SquareArea(int radius) => this.radius = radius;

        public bool Covers(int dx, int dy) => Math.Max(Math.Abs(dx), Math.Abs(dy)) <= radius;
    }
}
