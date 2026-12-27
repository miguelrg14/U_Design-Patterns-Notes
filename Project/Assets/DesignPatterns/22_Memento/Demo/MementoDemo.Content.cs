namespace DesignPatterns.D22_Memento
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class MementoDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Memento",
                Scenario = "Save the hero before the boss, fight, and load the checkpoint again.",
                Problem = "A checkpoint taken from outside can only copy what the hero shows and lets others write. " +
                    "Stamina is not writable from outside, so a restore mixes the old health with the new stamina.",
                Solution = "The hero writes its own state into a memento only it can open. " +
                    "The keeper stores mementos and hands them back without seeing inside, " +
                    "so encapsulation stays and nothing is left out.",
                WhenNot = "Large states saved very often cost memory: store only the differences, or use Command " +
                    "and undo each action. Command records what was done; Memento records how things were.",
                Without = new ModeInfo
                {
                    Summary = "The checkpoint copies public values from outside.",
                    Code =
@"public void Save(NaiveHero hero, int slot)
{
    health[slot] = hero.Health;
    position[slot] = hero.Position;
    // Stamina has a private setter
    used[slot] = true;
    last = slot;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveCheckpoint), "copies values", 0, 0)
                        .Box(nameof(NaiveHero), "hero", 2, 0)
                        .Link(nameof(NaiveCheckpoint), nameof(NaiveHero), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "The hero saves itself; the keeper only stores.",
                    Code =
@"// Hero
public IHeroMemento Save()
    => new Memento(this);

// CheckpointKeeper
public void Save(Hero hero, int slot = 0)
{
    slots[slot] = hero.Save();
    last = slot;
}

private sealed class Memento : IHeroMemento
{
    // Health, Position and Stamina
}",
                    Diagram = new Diagram()
                        .Box(nameof(CheckpointKeeper), "caretaker", 0, 0)
                        .Box(nameof(Hero), "originator", 2, 0)
                        .Box(nameof(IHeroMemento), "interface", 1, 1)
                        .Link(nameof(Hero), nameof(IHeroMemento), LinkKind.Creates)
                        .Link(nameof(CheckpointKeeper), nameof(IHeroMemento), LinkKind.Holds)
                }
            };
        }
    }
}
