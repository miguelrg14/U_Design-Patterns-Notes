namespace DesignPatterns.D23_Observer
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ObserverDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Observer",
                Scenario = "A health bar, the music and a trophy react to the boss. The trophy is due at 25 or less.",
                Problem = "Listeners that ask for the health twice a second read it even when nothing happens, " +
                    "and never see a drop that heals before the next question. The trophy is lost.",
                Solution = "The boss raises an event on every change and each listener subscribes. The boss does not " +
                    "know them, and no change can slip between two reads. A C# event is this pattern.",
                WhenNot = "If the order of the reactions matters, or there is one known receiver, call it directly. " +
                    "A forgotten unsubscription keeps the listener alive. Mediator also decouples, but its " +
                    "hub decides what happens next; a subject only announces.",
                Without = new ModeInfo
                {
                    Summary = "Each listener polls the boss every 0.5 s.",
                    Code =
@"// NaiveTrophyTracker, every 0.5 s
public void Poll(Boss boss)
    => Earned |=
    boss.Health <= TrophyTracker.Threshold;",
                    Diagram = new Diagram()
                        .Box(nameof(Boss), "polled", 1, 0)
                        .Box(nameof(NaiveHealthBar), "poller", 0, 1)
                        .Box(nameof(NaiveMusicDirector), "poller", 1, 1)
                        .Box(nameof(NaiveTrophyTracker), "poller", 2, 1)
                        .Link(nameof(NaiveHealthBar), nameof(Boss), LinkKind.Uses, "poll")
                        .Link(nameof(NaiveMusicDirector), nameof(Boss), LinkKind.Uses, "poll")
                        .Link(nameof(NaiveTrophyTracker), nameof(Boss), LinkKind.Uses, "poll")
                },
                With = new ModeInfo
                {
                    Summary = "The boss announces; whoever subscribed reacts.",
                    Code =
@"// Boss
public event Action<HealthChange>
    HealthChanged;

if (Health != previous)
    HealthChanged?.Invoke(
        new HealthChange(previous, Health));

// TrophyTracker.Follow
boss.HealthChanged += OnHealthChanged;",
                    Diagram = new Diagram()
                        .Box(nameof(Boss), "subject", 1, 0)
                        .Box(nameof(HealthBar), "observer", 0, 1)
                        .Box(nameof(MusicDirector), "observer", 1, 1)
                        .Box(nameof(TrophyTracker), "observer", 2, 1)
                        .Link(nameof(HealthBar), nameof(Boss), LinkKind.Uses, "subscribe")
                        .Link(nameof(MusicDirector), nameof(Boss), LinkKind.Uses, "subscribe")
                        .Link(nameof(TrophyTracker), nameof(Boss), LinkKind.Uses, "subscribe")
                }
            };
        }
    }
}
