namespace DesignPatterns.D15_Facade
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class FacadeDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Facade",
                Scenario = "Launching needs four subsystems in order. The captain and the autopilot both do it.",
                Problem = "Each client writes the sequence itself and must know all four subsystems. " +
                    "The autopilot copy forgot the airlock and launches with the hatch open.",
                Solution = "LaunchControl offers one call, Launch, and keeps the order in one place. The subsystems " +
                    "stay public and do not know it. An Adapter fits one object to an expected interface; a Facade " +
                    "is a new, simpler one over many. Unlike a Mediator, the parts never talk back to it.",
                WhenNot = "Do not use it to hide a design that needs simplifying, and do not let it grow into " +
                    "the class that holds every operation in the game.",
                Without = new ModeInfo
                {
                    Summary = "Two clients, two copies of the launch sequence.",
                    Code =
@"// NaiveAutopilot, no airlock anywhere
public LaunchResult Engage(
    string destination)
{
    var result = new LaunchResult();
    result.Add(nameof(PowerGrid),
        ""power on"", power.Start());
    result.Add(nameof(Navigation),
        ""course plotted"",
        navigation.Plot(destination));
    result.Add(nameof(MainEngines),
        ""engines lit"", engines.Ignite());
    return result;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveCaptainButton), "client", 0, 1)
                        .Box(nameof(NaiveAutopilot), "client", 2, 1)
                        .Box(nameof(PowerGrid), "subsystem", 1, 0)
                        .Box(nameof(Airlock), "subsystem", 1, 1)
                        .Box(nameof(Navigation), "subsystem", 1, 2)
                        .Box(nameof(MainEngines), "subsystem", 1, 3)
                        .Link(nameof(NaiveCaptainButton), nameof(PowerGrid), LinkKind.Uses)
                        .Link(nameof(NaiveCaptainButton), nameof(Airlock), LinkKind.Uses)
                        .Link(nameof(NaiveCaptainButton), nameof(Navigation), LinkKind.Uses)
                        .Link(nameof(NaiveCaptainButton), nameof(MainEngines), LinkKind.Uses)
                        .Link(nameof(NaiveAutopilot), nameof(PowerGrid), LinkKind.Uses)
                        .Link(nameof(NaiveAutopilot), nameof(Navigation), LinkKind.Uses)
                        .Link(nameof(NaiveAutopilot), nameof(MainEngines), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "Both clients call one method on the facade.",
                    Code =
@"// LaunchControl
public LaunchResult Launch(
    string destination)
{
    var result = new LaunchResult();
    result.Add(nameof(PowerGrid),
        ""power on"", power.Start());
    result.Add(nameof(Airlock),
        ""airlock closed"", airlock.Close());
    // then navigation.Plot, engines.Ignite
    return result;
}",
                    Diagram = new Diagram()
                        .Box(nameof(LaunchControl), "facade", 1, 0)
                        .Box(nameof(PowerGrid), "subsystem", 0, 1)
                        .Box(nameof(Airlock), "subsystem", 1, 1)
                        .Box(nameof(Navigation), "subsystem", 2, 1)
                        .Box(nameof(MainEngines), "subsystem", 1, 2)
                        .Link(nameof(LaunchControl), nameof(PowerGrid), LinkKind.Holds)
                        .Link(nameof(LaunchControl), nameof(Airlock), LinkKind.Holds)
                        .Link(nameof(LaunchControl), nameof(Navigation), LinkKind.Holds)
                        .Link(nameof(LaunchControl), nameof(MainEngines), LinkKind.Holds)
                }
            };
        }
    }
}
