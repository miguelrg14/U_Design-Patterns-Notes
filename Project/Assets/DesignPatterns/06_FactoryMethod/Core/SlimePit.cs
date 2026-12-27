namespace DesignPatterns.D06_FactoryMethod
{
    public sealed class SlimePit : EnemyCamp
    {
        protected override Enemy CreateEnemy() => new Slime();
    }
}
