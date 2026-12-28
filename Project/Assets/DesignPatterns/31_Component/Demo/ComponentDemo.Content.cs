namespace DesignPatterns.D31_Component
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ComponentDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Component",
                Scenario = "A rescue robot must cross a pond, a chasm and a dark tunnel to reach a stranded cat.",
                Problem = "With inheritance each robot is one class. A robot which floats, flies and lights " +
                    "needs one more class that copies code, because C# has a single base class.",
                Solution = "The robot holds a list of parts, and each part answers for one ability. The robot " +
                    "does not know concrete parts. Unity's GameObject with MonoBehaviours is this pattern.",
                WhenNot = "Not needed for a few fixed kinds of object. Parts that need each other talk through " +
                    "the owner, and their order can matter. Decorator wraps one object and keeps its interface; " +
                    "Strategy replaces one algorithm.",
                Without = new ModeInfo
                {
                    Summary = "One class per kind of robot. None passes the whole course.",
                    Code =
@"class NaiveDroneRobot : NaiveRobot
{
    // pond line copied from the boat
    public override bool Handles(Zone zone)
        => zone == Zone.Pond
        || zone == Zone.Chasm;
}",
                    Diagram = new Diagram()
                        .Box(nameof(CourseRun), "asks the robot", 1, 0)
                        .Box(nameof(NaiveRobot), "base class", 1, 1)
                        .Box(nameof(NaiveBoatRobot), "floats", 0, 2)
                        .Box(nameof(NaiveDroneRobot), "floats, flies", 1, 2)
                        .Box(nameof(NaiveMinerRobot), "lamp", 2, 2)
                        .Link(nameof(CourseRun), nameof(NaiveRobot), LinkKind.Uses, "Handles")
                        .Link(nameof(NaiveBoatRobot), nameof(NaiveRobot), LinkKind.Implements)
                        .Link(nameof(NaiveDroneRobot), nameof(NaiveRobot), LinkKind.Implements)
                        .Link(nameof(NaiveMinerRobot), nameof(NaiveRobot), LinkKind.Implements)
                },
                With = new ModeInfo
                {
                    Summary = "One robot class. Switch parts on and off, even on the way.",
                    Code =
@"// Robot
List<IRobotPart> parts;

public IRobotPart PartFor(Zone zone)
    => parts.Find(p => p.Handles(zone));

// Rotor : IRobotPart
public bool Handles(Zone zone)
    => zone == Zone.Chasm;",
                    Diagram = new Diagram()
                        .Box(nameof(CourseRun), "asks the robot", 0, 0)
                        .Box(nameof(Robot), "owner", 1, 0)
                        .Box(nameof(IRobotPart), "interface", 1, 1)
                        .Box(nameof(Hull), "pond", 0, 2)
                        .Box(nameof(Rotor), "chasm", 1, 2)
                        .Box(nameof(Lamp), "tunnel", 2, 2)
                        .Link(nameof(CourseRun), nameof(Robot), LinkKind.Uses)
                        .Link(nameof(Robot), nameof(IRobotPart), LinkKind.Holds, "parts")
                        .Link(nameof(Hull), nameof(IRobotPart), LinkKind.Implements)
                        .Link(nameof(Rotor), nameof(IRobotPart), LinkKind.Implements)
                        .Link(nameof(Lamp), nameof(IRobotPart), LinkKind.Implements)
                }
            };
        }
    }
}
