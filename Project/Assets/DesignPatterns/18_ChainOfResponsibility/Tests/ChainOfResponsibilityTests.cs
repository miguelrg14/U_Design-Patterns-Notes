using NUnit.Framework;

namespace DesignPatterns.D18_ChainOfResponsibility
{
    public class ChainOfResponsibilityTests
    {
        private PauseMenu menu;
        private DialogueBox dialogue;
        private Gameplay gameplay;

        [SetUp]
        public void SetUp()
        {
            menu = new PauseMenu { IsOpen = true };
            dialogue = new DialogueBox { IsOpen = true };
            gameplay = new Gameplay(menu);
            menu.SetNext(dialogue).SetNext(gameplay);
        }

        [Test]
        public void OnlyTheFirstWillingLayer_Handles()
        {
            KeyResult result = menu.Handle(GameKey.E);

            Assert.That(result.HandledBy, Is.SameAs(menu));
            Assert.That(result.Visited.Count, Is.EqualTo(1));
            Assert.That(dialogue.IsOpen, Is.True);
            Assert.That(gameplay.DoorOpen, Is.False);
        }

        [Test]
        public void ClosedLayers_PassTheKeyOn()
        {
            menu.IsOpen = false;
            dialogue.IsOpen = false;

            KeyResult result = menu.Handle(GameKey.E);

            Assert.That(result.HandledBy, Is.SameAs(gameplay));
            Assert.That(result.Visited.Count, Is.EqualTo(3));
            Assert.That(gameplay.DoorOpen, Is.True);
        }

        [Test]
        public void UnknownKey_IsReportedAsUnhandled()
        {
            KeyResult result = menu.Handle(GameKey.F9);

            Assert.That(result.HandledBy, Is.Null);
            Assert.That(result.Visited.Count, Is.EqualTo(3));
        }

        [Test]
        public void Naive_OneKey_GetsThreeReactions()
        {
            var menuAlone = new PauseMenu { IsOpen = true };
            var router = new NaiveKeyRouter(menuAlone, new DialogueBox { IsOpen = true }, new Gameplay(menuAlone));

            Assert.That(router.Send(GameKey.E).Count, Is.EqualTo(3));
        }
    }
}
