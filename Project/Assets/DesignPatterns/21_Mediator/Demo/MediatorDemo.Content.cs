namespace DesignPatterns.D21_Mediator
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class MediatorDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Mediator",
                Scenario = "A vault with a lever, a gate, a lamp and a siren. While the siren sounds, the gate stays shut.",
                Problem = "The devices call each other. The siren was added later and shuts the gate, but the lever " +
                    "has never heard of it: pull it during the alarm and the gate opens.",
                Solution = "Devices only report to the director. It decides and commands the others, so the alarm " +
                    "rule is written once. In Observer the subject announces and neither knows nor cares " +
                    "who reacts; here one object is in charge of the reaction.",
                WhenNot = "Two objects that talk do not need a third. Watch that the director does not turn into " +
                    "the class that does everything.",
                Without = new ModeInfo
                {
                    Summary = "Each device calls the ones it knows about.",
                    Code =
@"// NaiveLever
public void Pull()
{
    IsDown = !IsDown;
    Changed?.Invoke();
    gate.Set(!gate.IsOpen);
    lamp.Set(gate.IsOpen);
}

// NaiveSiren
if (sounding) gate.Set(false);",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveLever), "device", 0, 0)
                        .Box(nameof(NaiveSiren), "added later", 2, 0)
                        .Box(nameof(NaiveLamp), "device", 0, 1)
                        .Box(nameof(NaiveGate), "device", 1, 1)
                        .Link(nameof(NaiveLever), nameof(NaiveGate), LinkKind.Holds)
                        .Link(nameof(NaiveLever), nameof(NaiveLamp), LinkKind.Holds)
                        .Link(nameof(NaiveSiren), nameof(NaiveGate), LinkKind.Holds)
                },
                With = new ModeInfo
                {
                    Summary = "Devices report; the director decides.",
                    Code =
@"// VaultDirector.Notify(sender, signal)
switch (signal)
{
    case DeviceSignal.Pulled:
        if (!Siren.IsSounding)
            SetGate(!Gate.IsOpen);
        break;
    case DeviceSignal.SirenStarted:
        SetGate(false);
        break;
}",
                    Diagram = new Diagram()
                        .Box(nameof(IRoomDirector), "interface", 1, 0)
                        .Box(nameof(VaultDirector), "mediator", 1, 1)
                        .Box(nameof(Lever), "colleague", 0, 2)
                        .Box(nameof(Gate), "colleague", 1, 2)
                        .Box(nameof(Lamp), "colleague", 2, 2)
                        .Box(nameof(Siren), "colleague", 1, 3)
                        .Link(nameof(VaultDirector), nameof(IRoomDirector), LinkKind.Implements)
                        .Link(nameof(VaultDirector), nameof(Lever), LinkKind.Holds)
                        .Link(nameof(VaultDirector), nameof(Gate), LinkKind.Holds)
                        .Link(nameof(VaultDirector), nameof(Lamp), LinkKind.Holds)
                        .Link(nameof(VaultDirector), nameof(Siren), LinkKind.Holds)
                        .Link(nameof(Lever), nameof(IRoomDirector), LinkKind.Uses, "notifies")
                }
            };
        }
    }
}
