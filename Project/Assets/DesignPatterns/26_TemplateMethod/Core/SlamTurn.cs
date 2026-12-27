namespace DesignPatterns.D26_TemplateMethod
{
    public sealed class SlamTurn : BossTurn
    {
        protected override TurnStep Strike() => new TurnStep("slam", 0.4f);
    }
}
