using System.Collections.Generic;

namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>The skeleton of an attack. Subclasses fill in steps; they cannot reorder them.</summary>
    public abstract class BossTurn
    {
        /// <summary>The shortest warning a player can react to.</summary>
        public const float ReactionSeconds = 0.5f;

        public IReadOnlyList<TurnStep> Run()
        {
            var steps = new List<TurnStep> { new TurnStep(TurnStep.Telegraph, WarningSeconds), Strike() };
            TurnStep after = AfterStrike();
            if (after != null) steps.Add(after);
            steps.Add(new TurnStep(TurnStep.Recover, 0.6f));
            return steps;
        }

        protected virtual float WarningSeconds => 0.8f;

        protected abstract TurnStep Strike();

        /// <summary>Optional hook.</summary>
        protected virtual TurnStep AfterStrike() => null;
    }
}
