using System;
using System.Collections.Generic;

namespace DesignPatterns.D28_LanternKeep
{
    public enum UpgradeKind { Power, Frost }

    /// <summary>
    /// Facade: the only object the view talks to. It owns the board and passes each request
    /// to the current phase. Same calls in the same order give the same game.
    /// </summary>
    public sealed class LanternGame
    {
        public const float Step = 0.05f;
        public const int StartGold = 120, StartLight = 10, WaveReward = 60;
        public const int FireSteps = 16;

        internal readonly List<Tower> Defences = new List<Tower>();
        internal readonly BuildHistory History = new BuildHistory();
        internal WaveCheckpoint Checkpoint;

        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Enemy> inRange = new List<Enemy>();

        public event Action<Enemy> EnemySpawned;
        public event Action<Enemy> EnemyDied;
        public event Action<Enemy> EnemyArrived;
        public event Action<Tower, Enemy> ShotFired;
        public event Action<int> LightChanged;
        public event Action<GamePhase> PhaseChanged;

        public LanternGame()
        {
            NextWave = Waves.Get(0);
        }

        public int Gold { get; internal set; } = StartGold;
        public int Light { get; private set; } = StartLight;
        /// <summary>Waves already cleared.</summary>
        public int Wave { get; private set; }
        public int WaveCount => Waves.Count;
        public GamePhase Phase { get; private set; } = new BuildPhase();
        /// <summary>The wave being played, or the one Start wave will send.</summary>
        public IReadOnlyList<(EnemyKind kind, int lane)> NextWave { get; private set; }
        public IReadOnlyList<Tower> Towers => Defences;
        public IReadOnlyList<Enemy> Enemies => enemies;
        public int UndoCount => History.Count;

        /// <summary>A second Power on the same tower costs more, so one tower cannot do all the work.</summary>
        public static int CostOf(UpgradeKind upgrade, IShot shot) =>
            upgrade == UpgradeKind.Power ? 30 + 20 * shot.PowerLayers : 25;

        public Tower TowerAt(Cell cell) => Defences.Find(tower => tower.Cell.Is(cell));

        public bool Build(Cell cell) => Phase.Build(this, cell);
        public bool Upgrade(Cell cell, UpgradeKind upgrade) => Phase.Upgrade(this, cell, upgrade);
        public bool Undo() => Phase.Undo(this);
        public bool StartWave() => Phase.StartWave(this);
        public bool Retry() => Phase.Retry(this);
        /// <summary>Advances by one fixed step.</summary>
        public void Tick() => Phase.Tick(this);

        /// <summary>Allowed in any phase: it costs nothing and undoes nothing.</summary>
        public bool SetTargeting(Cell cell, ITargeting targeting)
        {
            Tower tower = TowerAt(cell);
            if (tower == null) return false;
            tower.Targeting = targeting;
            return true;
        }

        internal void Enter(GamePhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }

        internal int SpawnDue(int step, int spawned)
        {
            if (spawned >= NextWave.Count || step <= spawned * Waves.Gap(Wave)) return spawned;
            var enemy = new Enemy(NextWave[spawned].kind, NextWave[spawned].lane);
            enemies.Add(enemy);
            EnemySpawned?.Invoke(enemy);
            return spawned + 1;
        }

        internal void MoveEnemies()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                enemy.Position -= enemy.Kind.Speed * (enemy.Slowed ? 0.5f : 1f) * Step;
                if (enemy.SlowSteps > 0) enemy.SlowSteps--;
                if (enemy.Position > 0f) continue;
                enemies.RemoveAt(i--);
                Light = Math.Max(0, Light - enemy.Kind.LightCost);
                EnemyArrived?.Invoke(enemy);
                LightChanged?.Invoke(Light);
            }
        }

        internal void FireTowers()
        {
            foreach (Tower tower in Defences)
            {
                if (tower.Cooldown > 0) tower.Cooldown--;
                if (tower.Cooldown > 0) continue;
                inRange.Clear();
                foreach (Enemy enemy in enemies)
                    if (tower.Reaches(enemy)) inRange.Add(enemy);
                if (inRange.Count == 0) continue;

                Enemy target = tower.Targeting.Choose(inRange);
                tower.Cooldown = FireSteps;
                target.Health -= tower.Shot.Damage;
                target.SlowSteps = Math.Max(target.SlowSteps, (int)Math.Round(tower.Shot.SlowSeconds / Step));
                ShotFired?.Invoke(tower, target);
                if (target.Health > 0) continue;
                enemies.Remove(target);
                EnemyDied?.Invoke(target);
            }
        }

        internal void ClearWave()
        {
            Gold += WaveReward;
            Wave++;
            foreach (Tower tower in Defences) tower.Cooldown = 0;
            if (Wave == WaveCount)
            {
                Enter(new WonPhase());
                return;
            }
            NextWave = Waves.Get(Wave);
            Enter(new BuildPhase());
        }

        internal void Restore(WaveCheckpoint checkpoint)
        {
            Gold = checkpoint.Gold;
            Light = checkpoint.Light;
            Wave = checkpoint.Wave;
            NextWave = Waves.Get(Wave);
            enemies.Clear();
            History.Clear();
            Defences.Clear();
            foreach ((Cell cell, IShot shot, ITargeting targeting) in checkpoint.Towers)
                Defences.Add(new Tower(cell, shot, targeting));
            LightChanged?.Invoke(Light);
            Enter(new BuildPhase());
        }
    }
}
