namespace DesignPatterns.D26_TemplateMethod
{
    public sealed class BreathTurn : BossTurn
    {
        protected override TurnStep Strike() => new TurnStep("breath", 0.6f);

        protected override TurnStep AfterStrike() => new TurnStep("fire", 0.5f);
    }
}
