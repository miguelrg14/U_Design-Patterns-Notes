using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace DesignPatterns.D26_TemplateMethod
{
    public class TemplateMethodTests
    {
        private static BossTurn[] Turns() => new BossTurn[] { new SlamTurn(), new BreathTurn() };

        private static string[] Names(IReadOnlyList<TurnStep> steps) => steps.Select(s => s.Name).ToArray();

        [Test]
        public void EveryTurn_StartsWithAWarning()
        {
            foreach (BossTurn turn in Turns())
            {
                TurnStep first = turn.Run()[0];
                Assert.That(first.Name, Is.EqualTo(TurnStep.Telegraph));
                Assert.That(first.Seconds, Is.GreaterThanOrEqualTo(BossTurn.ReactionSeconds));
            }
        }

        [Test]
        public void Steps_AlwaysKeepTheirOrder()
        {
            Assert.That(Names(new SlamTurn().Run()), Is.EqualTo(new[] { "telegraph", "slam", "recover" }));
            Assert.That(Names(new BreathTurn().Run()), Is.EqualTo(new[] { "telegraph", "breath", "fire", "recover" }));
        }

        [Test]
        public void Naive_Breath_HasNoWarning()
        {
            Assert.That(Names(new NaiveBreathTurn().Run()), Has.No.Member(TurnStep.Telegraph));
            Assert.That(Names(new NaiveSlamTurn().Run()), Has.Member(TurnStep.Telegraph));
        }
    }
}
