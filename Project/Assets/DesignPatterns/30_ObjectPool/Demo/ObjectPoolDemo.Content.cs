namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ObjectPoolDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Object Pool",
                Scenario = "A spinning turret fires bullets without pause.",
                Problem = "Every shot creates a bullet, and every dead bullet becomes waste. The garbage " +
                    "collector must remove it later, and that work can cause a pause in the middle of play.",
                Solution = "BulletPool creates a fixed number of bullets up front. The gun rents one, and returns " +
                    "it when it dies. Unity has UnityEngine.Pool.ObjectPool for this.",
                WhenNot = "For small or rare objects the garbage collector is fine. A returned object may keep " +
                    "old state or still be used. Pooled memory is not freed. Flyweight shares one object " +
                    "with many users at once; a pool lends it to one at a time.",
                Without = new ModeInfo
                {
                    Summary = "A new bullet for every shot; dead ones are waste.",
                    Code =
@"// NaiveGun
protected override bool TryTake(
    out Bullet bullet)
{
    bullet = new Bullet();
    Created++;
    return true;
}",
                    Diagram = new Diagram()
                        .Box(nameof(Gun), "shared flight", 1, 0)
                        .Box(nameof(NaiveGun), "creates", 1, 1)
                        .Box(nameof(Bullet), "one per shot", 1, 2)
                        .Link(nameof(NaiveGun), nameof(Gun), LinkKind.Implements)
                        .Link(nameof(NaiveGun), nameof(Bullet), LinkKind.Creates)
                },
                With = new ModeInfo
                {
                    Summary = "The same few bullets are rented and returned.",
                    Code =
@"// BulletPool.Return
if (!rented.Remove(bullet))
    throw new InvalidOperationException(
        ""This bullet is not rented."");
free.Push(bullet);

// PooledGun
protected override void Retire(
    Bullet bullet) => Pool.Return(bullet);",
                    Diagram = new Diagram()
                        .Box(nameof(Gun), "shared flight", 0, 0)
                        .Box(nameof(PooledGun), "client", 0, 1)
                        .Box(nameof(BulletPool), "pool", 2, 1)
                        .Box(nameof(Bullet), "reused object", 1, 2)
                        .Link(nameof(PooledGun), nameof(Gun), LinkKind.Implements)
                        .Link(nameof(PooledGun), nameof(BulletPool), LinkKind.Uses, "rent")
                        .Link(nameof(BulletPool), nameof(Bullet), LinkKind.Creates)
                }
            };
        }
    }
}
