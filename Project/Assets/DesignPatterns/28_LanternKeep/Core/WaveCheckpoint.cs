using System.Collections.Generic;

namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>
    /// Memento: the game as it was when a wave started. Only the game reads it.
    /// It is taken when no enemy exists, so enemies are not part of it.
    /// </summary>
    internal sealed class WaveCheckpoint
    {
        public readonly int Gold, Light, Wave;
        // Copies, not the towers themselves: targeting can still change during the wave
        public readonly IReadOnlyList<(Cell cell, IShot shot, ITargeting targeting)> Towers;

        private WaveCheckpoint(int gold, int light, int wave, IReadOnlyList<(Cell, IShot, ITargeting)> towers)
        {
            Gold = gold;
            Light = light;
            Wave = wave;
            Towers = towers;
        }

        public static WaveCheckpoint Of(LanternGame game)
        {
            var towers = new List<(Cell, IShot, ITargeting)>();
            foreach (Tower tower in game.Towers) towers.Add((tower.Cell, tower.Shot, tower.Targeting));
            return new WaveCheckpoint(game.Gold, game.Light, game.Wave, towers);
        }
    }
}
