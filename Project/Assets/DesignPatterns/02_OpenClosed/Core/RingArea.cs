using System;

namespace DesignPatterns.D02_OpenClosed
{
    /// <summary>Added after the others: a new file, and nothing else changes.</summary>
    public sealed class RingArea : IAreaShape
    {
        private readonly int radius;

        public RingArea(int radius) => this.radius = radius;

        public bool Covers(int dx, int dy) => Math.Max(Math.Abs(dx), Math.Abs(dy)) == radius;
    }
}
