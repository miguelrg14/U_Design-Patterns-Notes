namespace DesignPatterns.D06_FactoryMethod
{
    public sealed class GoblinCamp : EnemyCamp
    {
        protected override Enemy CreateEnemy() => new Goblin();
    }
}
