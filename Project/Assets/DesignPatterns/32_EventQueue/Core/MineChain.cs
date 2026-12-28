using System;
using System.Collections.Generic;

namespace DesignPatterns.D32_EventQueue
{
    /// <summary>Twelve mines which explode in three frames, and the sound each one asks for.</summary>
    public sealed class MineChain
    {
        private static readonly int[] waves = { 1, 3, 8 };

        private static readonly Sound[] sounds =
        {
            Sound.Blast,
            Sound.Glass, Sound.Blast, Sound.Blast,
            Sound.Siren, Sound.Blast, Sound.Glass, Sound.Blast, Sound.Blast, Sound.Siren, Sound.Glass, Sound.Blast
        };

        private readonly SoundRequest[] mines = new SoundRequest[sounds.Length];

        public MineChain(int seed)
        {
            var random = new Random(seed);
            for (int i = 0; i < mines.Length; i++)
                mines[i] = new SoundRequest(sounds[i], 0.4f + 0.6f * (float)random.NextDouble());
        }

        public static IReadOnlyList<int> Waves => waves;
        public IReadOnlyList<SoundRequest> Mines => mines;
    }
}
