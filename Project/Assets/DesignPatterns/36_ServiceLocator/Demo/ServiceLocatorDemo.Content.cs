namespace DesignPatterns.D36_ServiceLocator
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ServiceLocatorDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Service Locator",
                Scenario = "An inn at night. A door, a chest and a bell make sounds. Turn on quiet hours.",
                Problem = "Each object creates its own speaker. Quiet hours mute only the speaker the menu " +
                    "knows, the one of the bell. The door and the chest still wake the guest.",
                Solution = "Callers ask Services for the sound at the moment of use. One Provide call changes it " +
                    "for all of them, and no caller changes. A silent service replaces any null check.",
                WhenNot = "It is global state: a constructor does not show what the class needs, and tests must " +
                    "set and reset it. If you can pass the service to the constructor, do that (see Dependency " +
                    "Inversion). Outside games it is often called an anti-pattern. Unlike Singleton, the service " +
                    "can be replaced and its class can have many instances.",
                Without = new ModeInfo
                {
                    Summary = "Each object creates and keeps its own speaker.",
                    Code =
@"// NaiveDoor
public SpeakerSound Speaker { get; }
    = new SpeakerSound();

public void Open()
    => Speaker.Play(""door"");

// quiet hours reach only the bell
naiveBell.Speaker.Muted = quiet;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveDoor), "own speaker", 0, 0)
                        .Box(nameof(NaiveChest), "own speaker", 1, 0)
                        .Box(nameof(NaiveBell), "own speaker", 2, 0)
                        .Box(nameof(SpeakerSound), "three of them", 1, 2)
                        .Link(nameof(NaiveDoor), nameof(SpeakerSound), LinkKind.Creates)
                        .Link(nameof(NaiveChest), nameof(SpeakerSound), LinkKind.Creates)
                        .Link(nameof(NaiveBell), nameof(SpeakerSound), LinkKind.Creates)
                },
                With = new ModeInfo
                {
                    Summary = "Callers ask the locator when they need sound.",
                    Code =
@"// Services
public static ISoundService Sound => sound;

public static void Provide(
    ISoundService service)
    => sound = service ?? new SilentSound();

// Door
public void Open()
    => Services.Sound.Play(""door"");",
                    Diagram = new Diagram()
                        .Box(nameof(Door), "caller", 0, 0)
                        .Box(nameof(Chest), "caller", 1, 0)
                        .Box(nameof(Bell), "caller", 2, 0)
                        .Box(nameof(Services), "locator", 1, 1)
                        .Box(nameof(ISoundService), "service", 1, 2)
                        .Box(nameof(SpeakerSound), "plays", 0, 3)
                        .Box(nameof(SilentSound), "null object", 1, 3)
                        .Box(nameof(LoggedSound), "wrapper", 2, 3)
                        .Link(nameof(Door), nameof(Services), LinkKind.Uses)
                        .Link(nameof(Chest), nameof(Services), LinkKind.Uses, "ask")
                        .Link(nameof(Bell), nameof(Services), LinkKind.Uses)
                        .Link(nameof(Services), nameof(ISoundService), LinkKind.Holds)
                        .Link(nameof(SpeakerSound), nameof(ISoundService), LinkKind.Implements)
                        .Link(nameof(SilentSound), nameof(ISoundService), LinkKind.Implements)
                        .Link(nameof(LoggedSound), nameof(ISoundService), LinkKind.Implements)
                }
            };
        }
    }
}
