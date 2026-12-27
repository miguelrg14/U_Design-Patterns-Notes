using System.Collections.Generic;

namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>Writes the whole sequence by itself.</summary>
    public sealed class NaiveSlamTurn
    {
        public IReadOnlyList<TurnStep> Run() => new List<TurnStep>
        {
            new TurnStep(TurnStep.Telegraph, 0.8f),
            new TurnStep("slam", 0.4f),
            new TurnStep(TurnStep.Recover, 0.6f)
        };
    }
}
