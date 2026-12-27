using System.Collections.Generic;

namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>Writes the whole sequence again, and leaves the warning out.</summary>
    public sealed class NaiveBreathTurn
    {
        public IReadOnlyList<TurnStep> Run() => new List<TurnStep>
        {
            new TurnStep("breath", 0.6f),
            new TurnStep("fire", 0.5f),
            new TurnStep(TurnStep.Recover, 0.6f)
        };
    }
}
