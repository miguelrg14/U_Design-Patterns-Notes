namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>State: every action is refused unless the current phase overrides it.</summary>
    public abstract class GamePhase
    {
        internal virtual bool Build(LanternGame game, Cell cell) => false;
        internal virtual bool Upgrade(LanternGame game, Cell cell, UpgradeKind upgrade) => false;
        internal virtual bool Undo(LanternGame game) => false;
        internal virtual bool StartWave(LanternGame game) => false;
        internal virtual bool Retry(LanternGame game) => false;
        internal virtual void Tick(LanternGame game) { }
    }

    public sealed class BuildPhase : GamePhase
    {
        internal override bool Build(LanternGame game, Cell cell)
        {
            if (!cell.OnBoard || game.TowerAt(cell) != null || game.Gold < Tower.Cost) return false;
            game.History.Execute(new BuildTower(game, cell));
            return true;
        }

        internal override bool Upgrade(LanternGame game, Cell cell, UpgradeKind upgrade)
        {
            Tower tower = game.TowerAt(cell);
            if (tower == null || game.Gold < LanternGame.CostOf(upgrade, tower.Shot)) return false;
            game.History.Execute(new UpgradeTower(game, tower, upgrade));
            return true;
        }

        internal override bool Undo(LanternGame game) => game.History.Undo();

        internal override bool StartWave(LanternGame game)
        {
            game.Checkpoint = WaveCheckpoint.Of(game);
            game.History.Clear();
            game.Enter(new WavePhase());
            return true;
        }
    }

    public sealed class WavePhase : GamePhase
    {
        private int step, spawned;

        internal override void Tick(LanternGame game)
        {
            step++;
            spawned = game.SpawnDue(step, spawned);
            game.MoveEnemies();
            if (game.Light == 0)
            {
                game.Enter(new LostPhase());
                return;
            }
            game.FireTowers();
            if (spawned == game.NextWave.Count && game.Enemies.Count == 0) game.ClearWave();
        }
    }

    public sealed class LostPhase : GamePhase
    {
        internal override bool Retry(LanternGame game)
        {
            game.Restore(game.Checkpoint);
            return true;
        }
    }

    public sealed class WonPhase : GamePhase
    {
    }
}
