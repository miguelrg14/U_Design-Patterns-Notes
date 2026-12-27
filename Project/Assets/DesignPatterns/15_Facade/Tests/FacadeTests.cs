using NUnit.Framework;

namespace DesignPatterns.D15_Facade
{
    public class FacadeTests
    {
        private PowerGrid power;
        private Airlock airlock;
        private Navigation navigation;
        private MainEngines engines;

        [SetUp]
        public void Dock()
        {
            power = new PowerGrid();
            airlock = new Airlock();
            navigation = new Navigation(power);
            engines = new MainEngines(power, navigation, airlock);
        }

        private LaunchResult Launch() => new LaunchControl(power, airlock, navigation, engines).Launch("Mars");

        [Test]
        public void Launch_ClosesAirlockBeforeEngines()
        {
            LaunchResult result = Launch();

            Assert.That(result.Steps[1].Subsystem, Is.EqualTo(nameof(Airlock)));
            Assert.That(result.Steps[3].Subsystem, Is.EqualTo(nameof(MainEngines)));
            foreach (LaunchStep step in result.Steps) Assert.That(step.Ok, Is.True);
        }

        [Test]
        public void Launch_KeepsAllOxygen()
        {
            Launch();

            Assert.That(engines.Firing, Is.True);
            Assert.That(airlock.Oxygen, Is.EqualTo(100));
        }

        [Test]
        public void Naive_Autopilot_LosesOxygen()
        {
            new NaiveAutopilot(power, navigation, engines).Engage("Mars");

            Assert.That(airlock.Oxygen, Is.EqualTo(40));
        }

        [Test]
        public void Subsystems_RefuseInvalidSteps()
        {
            Assert.That(navigation.Plot("Mars"), Is.False);
            Assert.That(engines.Ignite(), Is.False);
            Assert.That(airlock.Open(), Is.False);
        }
    }
}
