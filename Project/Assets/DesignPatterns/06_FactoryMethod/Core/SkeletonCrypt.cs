namespace DesignPatterns.D06_FactoryMethod
{
    public sealed class SkeletonCrypt : EnemyCamp
    {
        protected override Enemy CreateEnemy() => new Skeleton();
    }
}
