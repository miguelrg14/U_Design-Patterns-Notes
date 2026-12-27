using System.Collections.Generic;

namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>The five waves. A token is a kind (R, S, B) and a lane.</summary>
    internal static class Waves
    {
        private static readonly string[] waves =
        {
            "R1 R0 R2 R1 R2",
            "R2 R0 S0 S2 R1 R0 S1 S2",
            "R1 S0 R1 S2 B2 R0 S1 R1 S0 B2 R1 S2",
            "R2 R0 S1 S1 B0 R2 R1 S2 S0 B0 R2 R1 S0 S1 B2 R2",
            "R0 S2 B1 S2 R0 B0 R2 S1 B0 S1 R2 B2 R0 S1 B1 S0 R2 B1 R2 S0 B0 S2"
        };

        // Steps between two spawns: each wave comes faster than the one before
        private static readonly int[] gaps = { 28, 26, 24, 22, 20 };

        public static int Count => waves.Length;

        public static int Gap(int wave) => gaps[wave];

        public static IReadOnlyList<(EnemyKind kind, int lane)> Get(int wave)
        {
            var spawns = new List<(EnemyKind, int)>();
            foreach (string token in waves[wave].Split(' '))
            {
                EnemyKind kind = token[0] == 'R' ? EnemyKind.Runner : token[0] == 'S' ? EnemyKind.Shade : EnemyKind.Brute;
                spawns.Add((kind, token[1] - '0'));
            }
            return spawns;
        }
    }
}
