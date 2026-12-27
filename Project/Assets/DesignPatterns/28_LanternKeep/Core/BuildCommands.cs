namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>Command: a purchase that knows how to take itself back.</summary>
    internal interface IBuildCommand
    {
        void Execute();
        void Undo();
    }

    internal sealed class BuildTower : IBuildCommand
    {
        private readonly LanternGame game;
        private readonly Tower tower;

        public BuildTower(LanternGame game, Cell cell)
        {
            this.game = game;
            tower = new Tower(cell, new BasicShot(), new ClosestToLantern());
        }

        public void Execute()
        {
            game.Gold -= Tower.Cost;
            game.Defences.Add(tower);
        }

        public void Undo()
        {
            game.Defences.Remove(tower);
            game.Gold += Tower.Cost;
        }
    }

    internal sealed class UpgradeTower : IBuildCommand
    {
        private readonly LanternGame game;
        private readonly Tower tower;
        private readonly UpgradeKind upgrade;
        private IShot previous;
        private int price;

        public UpgradeTower(LanternGame game, Tower tower, UpgradeKind upgrade)
        {
            this.game = game;
            this.tower = tower;
            this.upgrade = upgrade;
        }

        public void Execute()
        {
            price = LanternGame.CostOf(upgrade, tower.Shot);
            game.Gold -= price;
            previous = tower.Shot;
            tower.Shot = upgrade == UpgradeKind.Power ? new PowerShot(previous) : (IShot)new FrostShot(previous);
        }

        public void Undo()
        {
            // The exact object from before: nothing to subtract, whatever was stacked
            tower.Shot = previous;
            game.Gold += price;
        }
    }
}
