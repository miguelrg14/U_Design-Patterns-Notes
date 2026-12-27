using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace DesignPatterns.D28_LanternKeep
{
    public class LanternKeepTests
    {
        private enum Action { Tower, Power, Frost }

        /// <summary>Buys down a shopping list, as far as the gold reaches, before every wave.</summary>
        private static LanternGame Play(params (Action action, int lane, int column)[] plan)
        {
            var game = new LanternGame();
            int next = 0;
            while (game.Phase is BuildPhase)
            {
                for (; next < plan.Length; next++)
                {
                    var cell = new Cell(plan[next].lane, plan[next].column);
                    bool bought = plan[next].action == Action.Tower ? game.Build(cell)
                        : game.Upgrade(cell, plan[next].action == Action.Power ? UpgradeKind.Power : UpgradeKind.Frost);
                    if (!bought) break;
                }
                game.StartWave();
                RunWave(game);
            }
            return game;
        }

        private static void RunWave(LanternGame game)
        {
            for (int i = 0; i < 20000 && game.Phase is WavePhase; i++) game.Tick();
        }

        private static (Action, int, int)[] Defence() => new[]
        {
            (Action.Tower, 1, 3), (Action.Tower, 0, 2), (Action.Tower, 2, 2),
            (Action.Frost, 1, 3), (Action.Power, 1, 3), (Action.Power, 0, 2), (Action.Power, 2, 2),
            (Action.Tower, 1, 1), (Action.Frost, 0, 2), (Action.Power, 1, 1)
        };

        private static string Board(LanternGame game) => string.Join(" ", game.Towers.Select(
            t => t.Cell.Lane + "," + t.Cell.Column + " " + t.Shot.Layers + " " + t.Targeting.GetType().Name));

        [Test]
        public void UndoEverything_RestoresGoldAndBoard()
        {
            var game = new LanternGame();
            var cell = new Cell(1, 3);
            Assert.That(game.Build(cell), Is.True);
            Assert.That(game.Upgrade(cell, UpgradeKind.Power), Is.True);
            Assert.That(game.Upgrade(cell, UpgradeKind.Frost), Is.True);
            Assert.That(game.Towers[0].Shot.Layers, Is.EqualTo("Frost(Power(Basic))"));

            Assert.That(game.Undo(), Is.True);
            Assert.That(game.Towers[0].Shot.Layers, Is.EqualTo("Power(Basic)"));
            while (game.Undo()) { }

            Assert.That(game.Gold, Is.EqualTo(LanternGame.StartGold));
            Assert.That(game.Towers.Count, Is.EqualTo(0));
        }

        [Test]
        public void Retry_RestoresTheStartOfTheWave()
        {
            var game = new LanternGame();
            game.Build(new Cell(0, 6));
            var cell = new Cell(0, 6);
            int waves = 0;
            string board = "";
            int gold = 0, light = 0;
            while (game.Phase is BuildPhase)
            {
                game.SetTargeting(cell, new ClosestToLantern());
                board = Board(game);
                gold = game.Gold;
                light = game.Light;
                waves = game.Wave;
                game.StartWave();
                // Changed during the wave, so the retry must take it back
                game.SetTargeting(cell, new LowestHealth());
                RunWave(game);
            }
            Assert.That(game.Phase, Is.InstanceOf<LostPhase>());

            Assert.That(game.Retry(), Is.True);

            Assert.That(game.Phase, Is.InstanceOf<BuildPhase>());
            Assert.That(game.Wave, Is.EqualTo(waves));
            Assert.That(game.Gold, Is.EqualTo(gold));
            Assert.That(game.Light, Is.EqualTo(light));
            Assert.That(Board(game), Is.EqualTo(board));
            Assert.That(game.Enemies.Count, Is.EqualTo(0));
            Assert.That(game.UndoCount, Is.EqualTo(0));
        }

        [Test]
        public void Building_IsRefusedDuringAWave()
        {
            var game = new LanternGame();
            var cell = new Cell(1, 3);
            game.Build(cell);
            game.StartWave();

            Assert.That(game.Build(new Cell(0, 0)), Is.False);
            Assert.That(game.Upgrade(cell, UpgradeKind.Power), Is.False);
            Assert.That(game.Undo(), Is.False);
            Assert.That(game.StartWave(), Is.False);
            Assert.That(game.Retry(), Is.False);
            Assert.That(game.SetTargeting(cell, new LowestHealth()), Is.True);
            Assert.That(game.Gold, Is.EqualTo(LanternGame.StartGold - Tower.Cost));
        }

        [Test]
        public void NoTowers_LosesTheGame()
        {
            LanternGame game = Play();

            Assert.That(game.Phase, Is.InstanceOf<LostPhase>());
            Assert.That(game.Light, Is.EqualTo(0));
        }

        [Test]
        public void ScriptedDefence_WinsTheGame()
        {
            LanternGame game = Play(Defence());

            Assert.That(game.Phase, Is.InstanceOf<WonPhase>());
            Assert.That(game.Light, Is.GreaterThanOrEqualTo(6));
        }

        [Test]
        public void PlainTowersInOneLane_DoNotWin()
        {
            foreach (int lane in new[] { 0, 1, 2 })
            foreach (int[] columns in new[] { new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, new[] { 3, 2, 4, 1, 5, 0, 6, 7 } })
            {
                LanternGame game = Play(columns.Select(column => (Action.Tower, lane, column)).ToArray());

                Assert.That(game.Phase, Is.InstanceOf<LostPhase>(), "lane " + lane + " from column " + columns[0]);
            }
        }

        [Test]
        public void OneStackedTower_DoesNotWin()
        {
            var plan = new List<(Action, int, int)> { (Action.Tower, 1, 3) };
            for (int i = 0; i < 12; i++) plan.Add((Action.Power, 1, 3));

            Assert.That(Play(plan.ToArray()).Phase, Is.InstanceOf<LostPhase>());
        }

        [Test]
        public void SameInputs_GiveTheSameGame()
        {
            LanternGame a = Play(Defence()), b = Play(Defence());

            Assert.That((b.Light, b.Gold, Board(b)), Is.EqualTo((a.Light, a.Gold, Board(a))));
        }
    }
}
