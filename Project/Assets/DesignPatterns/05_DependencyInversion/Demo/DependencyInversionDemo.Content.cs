namespace DesignPatterns.D05_DependencyInversion
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class DependencyInversionDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Dependency Inversion",
                Scenario = "A watchtower must report six intruders. Fog comes in and radar goes blind.",
                Problem = "The tower creates its own radar. The rule that matters, what to report, is tied to one device: " +
                    "no other sensor can be given to it, and a test cannot replace the radar.",
                Solution = "The tower declares what it needs, ITargetSensor, and receives one in its constructor. " +
                    "Devices now depend on the tower's terms. Unlike Strategy, the point is not swapping algorithms but " +
                    "which side owns the abstraction. No container is needed.",
                WhenNot = "Not for stable value types or the standard library, and not an interface for a class " +
                    "with one implementation and no testing need.",
                Without = new ModeInfo
                {
                    Summary = "The tower makes its own radar.",
                    Code =
@"public sealed class NaiveWatchtower
{
    private readonly NaiveRadar radar
        = new NaiveRadar();

    // Scan
    foreach (Intruder intruder in intruders)
        if (radar.Detects(intruder))
            detected.Add(intruder);
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveWatchtower), "policy", 1, 0)
                        .Box(nameof(NaiveRadar), "detail", 1, 1)
                        .Link(nameof(NaiveWatchtower), nameof(NaiveRadar), LinkKind.Creates)
                },
                With = new ModeInfo
                {
                    Summary = "The tower is given a sensor it defined.",
                    Code =
@"public interface ITargetSensor
{
    bool Detects(Intruder intruder);
}

public Watchtower(ITargetSensor sensor)
    => this.sensor = sensor;

// Scan
foreach (Intruder intruder in intruders)
    if (sensor.Detects(intruder))
        detected.Add(intruder);",
                    Diagram = new Diagram()
                        .Box(nameof(Watchtower), "policy", 1, 0)
                        .Box(nameof(ITargetSensor), "interface", 1, 1)
                        .Box(nameof(RadarSensor), "detail", 0, 2)
                        .Box(nameof(SoundSensor), "detail", 2, 2)
                        .Link(nameof(Watchtower), nameof(ITargetSensor), LinkKind.Holds)
                        .Link(nameof(RadarSensor), nameof(ITargetSensor), LinkKind.Implements)
                        .Link(nameof(SoundSensor), nameof(ITargetSensor), LinkKind.Implements)
                }
            };
        }
    }
}
