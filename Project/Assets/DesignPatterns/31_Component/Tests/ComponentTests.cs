using NUnit.Framework;

namespace DesignPatterns.D31_Component
{
    public class ComponentTests
    {
        private static CourseRun Drive(System.Func<Zone, bool> handles)
        {
            var run = new CourseRun();
            while (run.Step(handles)) { }
            return run;
        }

        [Test]
        public void Naive_EachClassStopsAtADifferentZone()
        {
            Assert.That(Drive(new NaiveMinerRobot().Handles).Next, Is.EqualTo(Zone.Pond));
            Assert.That(Drive(new NaiveBoatRobot().Handles).Next, Is.EqualTo(Zone.Chasm));
            Assert.That(Drive(new NaiveDroneRobot().Handles).Next, Is.EqualTo(Zone.Tunnel));
        }

        [Test]
        public void RobotWithAllParts_Arrives()
        {
            var robot = new Robot();
            robot.Add(new Hull());
            robot.Add(new Rotor());
            robot.Add(new Lamp());

            Assert.That(Drive(robot.Handles).Finished, Is.True);
        }

        [Test]
        public void RobotWithoutParts_StopsAtTheFirstZone()
        {
            Assert.That(Drive(new Robot().Handles).Crossed, Is.Zero);
        }

        [Test]
        public void PartsChangedDuringTheRun_ChangeTheResult()
        {
            var robot = new Robot();
            var hull = new Hull();
            robot.Add(hull);
            var run = new CourseRun();
            run.Step(robot.Handles);
            Assert.That(run.Step(robot.Handles), Is.False);

            robot.Add(new Rotor());
            robot.Remove(hull);

            Assert.That(run.Step(robot.Handles), Is.True);
            Assert.That(run.Crossed, Is.EqualTo(2));
        }
    }
}
