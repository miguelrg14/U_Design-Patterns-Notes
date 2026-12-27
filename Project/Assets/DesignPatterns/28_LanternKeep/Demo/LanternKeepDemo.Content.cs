namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>Texts, snippet and diagram of the demo.</summary>
    public sealed partial class LanternKeepDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Lantern Keep",
                Scenario = "A small tower defence: keep the lantern lit for five waves. Click a cell, build, " +
                    "upgrade, then start the wave. Undo is free until the wave starts.",
                Problem = "A game needs several things at once: rules that change with the moment, purchases " +
                    "that can be undone, upgrades that stack, towers that aim differently, a HUD that keeps up " +
                    "and a way to try a lost wave again. Written into one class, each feature breaks the others.",
                Solution = "Seven patterns, each for one of those needs.\n\n" +
                    "Facade: LanternGame is all the view calls.\n" +
                    "State: the phase decides what is allowed.\n" +
                    "Command: each purchase can undo itself.\n" +
                    "Decorator: upgrades wrap the shot in any order.\n" +
                    "Strategy: targeting is swapped on a live tower.\n" +
                    "Observer: events tell the view what happened.\n" +
                    "Memento: a checkpoint brings back a lost wave.\n\n" +
                    "Told apart: Command undoes one purchase by running it backwards. Memento restores a saved " +
                    "snapshot, because no command exists for \"a wave happened\". Decorator adds layers to a " +
                    "shot; Strategy replaces a whole decision.",
                WhenNot = "A pattern with no problem to solve is cost only. Left out on purpose:\n\n" +
                    "Singleton: the scene creates one game and passes it on.\n" +
                    "Factories: enemy kinds differ only in numbers, so shared data is enough.\n" +
                    "Flyweight: about twenty enemies save nothing worth claiming.\n" +
                    "Mediator, Visitor, Chain, Composite, Bridge, Prototype, Proxy, Builder: nothing here asks " +
                    "for them.\n\n" +
                    "There is no \"without\" version of this scene: the other 27 show that side one pattern at a time.",
                With = new ModeInfo
                {
                    Summary = "Seven patterns working in one game.",
                    Code =
@"// LanternGame (facade)
public bool StartWave() =>
    Phase.StartWave(this);

// BuildPhase (state)
game.Checkpoint = WaveCheckpoint.Of(game);
game.History.Clear();
game.Enter(new WavePhase());

// UpgradeTower (command + decorator)
previous = tower.Shot;
tower.Shot = upgrade == UpgradeKind.Power
    ? new PowerShot(previous)
    : (IShot)new FrostShot(previous);

tower.Shot = previous; // Undo()",
                    Diagram = new Diagram()
                        .Box(nameof(LanternGame), "facade", 1, 0)
                        .Box(nameof(GamePhase), "state", 0, 1)
                        .Box(nameof(BuildHistory), "command history", 1, 1)
                        .Box(nameof(WaveCheckpoint), "memento", 2, 1)
                        .Box(nameof(Tower), "context", 1, 2)
                        .Box(nameof(IShot), "decorator", 0, 3)
                        .Box(nameof(ITargeting), "strategy", 2, 3)
                        .Link(nameof(LanternGame), nameof(GamePhase), LinkKind.Holds)
                        .Link(nameof(LanternGame), nameof(BuildHistory), LinkKind.Holds)
                        .Link(nameof(LanternGame), nameof(WaveCheckpoint), LinkKind.Holds)
                        .Link(nameof(LanternGame), nameof(Tower), LinkKind.Holds)
                        .Link(nameof(Tower), nameof(IShot), LinkKind.Holds)
                        .Link(nameof(Tower), nameof(ITargeting), LinkKind.Holds)
                }
            };
        }
    }
}
