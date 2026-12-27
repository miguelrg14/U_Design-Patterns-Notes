namespace DesignPatterns.D06_FactoryMethod
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class FactoryMethodDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Factory Method",
                Scenario = "Three camps send waves of creatures. A camp must never have more than six alive.",
                Problem = "Every camp runs the same wave: count, cap, number, place. Only the creature differs. " +
                    "Written as one method per creature, the algorithm exists three times, and the skeleton copy lost the cap.",
                Solution = "EnemyCamp writes the wave once and calls CreateEnemy() for the one step that varies. " +
                    "Each camp overrides that method and nothing else, so no camp can forget the cap.",
                WhenNot = "If only the class changes and there is no surrounding algorithm, pass a delegate. " +
                    "A static Create(type) helper is a useful simple factory, but it is not this pattern.",
                Without = new ModeInfo
                {
                    Summary = "One spawner, three copies of the wave.",
                    Code =
@"public IReadOnlyList<Enemy> SpawnSkeletons(
    int count)
{
    var wave = new List<Enemy>();
    // Copied from SpawnGoblins, without the cap
    for (int i = 0; i < count; i++)
    {
        var enemy = new Skeleton();
        enemy.Place(++skeletonCount, skeletons.Count);
        skeletons.Add(enemy);
        wave.Add(enemy);
    }
    return wave;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveSpawner), "spawns all", 0, 1)
                        .Box(nameof(Goblin), "product", 2, 0)
                        .Box(nameof(Skeleton), "product", 2, 1)
                        .Box(nameof(Slime), "product", 2, 2)
                        .Link(nameof(NaiveSpawner), nameof(Goblin), LinkKind.Creates)
                        .Link(nameof(NaiveSpawner), nameof(Skeleton), LinkKind.Creates)
                        .Link(nameof(NaiveSpawner), nameof(Slime), LinkKind.Creates)
                },
                With = new ModeInfo
                {
                    Summary = "The base camp owns the wave; each camp only creates.",
                    Code =
@"// EnemyCamp
for (int i = 0; i < count && alive.Count < Cap; i++)
{
    Enemy enemy = CreateEnemy();
    enemy.Place(++spawned, alive.Count);
    alive.Add(enemy);
    wave.Add(enemy);
}

protected abstract Enemy CreateEnemy();

// SkeletonCrypt
protected override Enemy CreateEnemy()
    => new Skeleton();",
                    Diagram = new Diagram()
                        .Box(nameof(EnemyCamp), "creator", 0, 0)
                        .Box(nameof(Enemy), "product", 2, 0)
                        .Box(nameof(GoblinCamp), "concrete creator", 0, 1)
                        .Box(nameof(SkeletonCrypt), "concrete creator", 0, 2)
                        .Box(nameof(SlimePit), "concrete creator", 0, 3)
                        .Box(nameof(Goblin), "concrete product", 2, 1)
                        .Box(nameof(Skeleton), "concrete product", 2, 2)
                        .Box(nameof(Slime), "concrete product", 2, 3)
                        .Link(nameof(GoblinCamp), nameof(EnemyCamp), LinkKind.Implements)
                        .Link(nameof(SkeletonCrypt), nameof(EnemyCamp), LinkKind.Implements)
                        .Link(nameof(SlimePit), nameof(EnemyCamp), LinkKind.Implements)
                        .Link(nameof(Goblin), nameof(Enemy), LinkKind.Implements)
                        .Link(nameof(Skeleton), nameof(Enemy), LinkKind.Implements)
                        .Link(nameof(Slime), nameof(Enemy), LinkKind.Implements)
                        .Link(nameof(GoblinCamp), nameof(Goblin), LinkKind.Creates)
                        .Link(nameof(SkeletonCrypt), nameof(Skeleton), LinkKind.Creates)
                        .Link(nameof(SlimePit), nameof(Slime), LinkKind.Creates)
                }
            };
        }
    }
}
