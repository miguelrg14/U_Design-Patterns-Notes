namespace DesignPatterns.D11_Adapter
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class AdapterDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Adapter",
                Scenario = "A kart is driven by a gamepad and by an old wheel whose driver cannot be changed.",
                Problem = "The kart checks which device it has and converts the units inside its own code. " +
                    "The wheel conversion forgets that straight ahead is 450, so a centred wheel turns right.",
                Solution = "WheelAdapter implements the interface the kart wants and translates the wheel " +
                    "in one tested place. Adapter gives an object a different interface. Decorator keeps " +
                    "the interface and adds behaviour, Proxy keeps it and controls access, and Facade " +
                    "puts a simpler one over several objects.",
                WhenNot = "When you own both sides: change the interface instead of wrapping it.",
                Without = new ModeInfo
                {
                    Summary = "The kart converts raw units itself.",
                    Code =
@"if (device is PadInput pad)
{
    turn = pad.StickX;
    throttle = pad.Trigger;
}
else if (device is RetroWheel wheel)
{
    // Straight ahead is 450, not 0
    turn = wheel.Angle / 900f;
    throttle = (255 - wheel.Pedal) / 255f;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveKart), "client", 1, 0)
                        .Box(nameof(PadInput), "device", 0, 1)
                        .Box(nameof(RetroWheel), "device", 2, 1)
                        .Link(nameof(NaiveKart), nameof(PadInput), LinkKind.Uses)
                        .Link(nameof(NaiveKart), nameof(RetroWheel), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "The adapter translates; the kart knows one interface.",
                    Code =
@"public sealed class WheelAdapter
    : ISteeringInput
{
    private readonly RetroWheel wheel;

    public Steering Read() => new Steering(
        (wheel.Angle - 450) / 450f,
        (255 - wheel.Pedal) / 255f);
}

// Kart
Steering steering = input.Read();",
                    Diagram = new Diagram()
                        .Box(nameof(Kart), "client", 1, 0)
                        .Box(nameof(ISteeringInput), "interface", 1, 1)
                        .Box(nameof(PadInput), "implementation", 0, 2)
                        .Box(nameof(WheelAdapter), "adapter", 2, 2)
                        .Box(nameof(RetroWheel), "adaptee", 2, 3)
                        .Link(nameof(Kart), nameof(ISteeringInput), LinkKind.Uses)
                        .Link(nameof(PadInput), nameof(ISteeringInput), LinkKind.Implements)
                        .Link(nameof(WheelAdapter), nameof(ISteeringInput), LinkKind.Implements)
                        .Link(nameof(WheelAdapter), nameof(RetroWheel), LinkKind.Holds)
                }
            };
        }
    }
}
