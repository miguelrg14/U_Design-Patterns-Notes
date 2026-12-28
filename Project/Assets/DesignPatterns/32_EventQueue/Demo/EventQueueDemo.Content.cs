namespace DesignPatterns.D32_EventQueue
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class EventQueueDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Event Queue",
                Scenario = "A chain of 12 mines explodes and each one asks for a sound. The costs are simulated.",
                Problem = "Play does the work inside the call: 4 simulated ms per sound. Eight explosions in " +
                    "one frame add 32 ms to it, and one sound starts many times at once, too loud.",
                Solution = "Post only stores the request in a ring. Once per frame, Pump joins equal requests " +
                    "and plays what fits in the budget; the rest wait. Unity's Input System queues events too.",
                WhenNot = "Not if the caller needs the answer now. The world may have changed when an event is " +
                    "handled, and feedback loops can fill the queue. Observer says who hears, but at once; " +
                    "a queue also separates when. Commands can travel in it.",
                Without = new ModeInfo
                {
                    Summary = "Each mine plays its sound inside the call. Costs are simulated.",
                    Code =
@"// NaiveAudio
public void Play(SoundRequest request)
    => card.Start(request);

// SoundCard: simulated cost
public int FrameCost
    => started.Count * LoadMilliseconds;",
                    Diagram = new Diagram()
                        .Box(nameof(MineChain), "sender", 1, 0)
                        .Box(nameof(NaiveAudio), "plays at once", 1, 1)
                        .Box(nameof(SoundCard), "slow work", 1, 2)
                        .Link(nameof(MineChain), nameof(NaiveAudio), LinkKind.Uses, "Play")
                        .Link(nameof(NaiveAudio), nameof(SoundCard), LinkKind.Uses, "Start")
                },
                With = new ModeInfo
                {
                    Summary = "Mines only post. The queue plays within a budget of simulated ms.",
                    Code =
@"// Post: only store
ring[(head + Count) % ring.Length]
    = request;
Count++;

// Pump: once per frame
for (int left = budgetMilliseconds;
    Count > 0 && left >= 4; left -= 4)
    card.Start(TakeJoined());",
                    Diagram = new Diagram()
                        .Box(nameof(MineChain), "sender", 1, 0)
                        .Box(nameof(AudioQueue), "ring buffer", 1, 1)
                        .Box(nameof(SoundRequest), "message", 0, 1)
                        .Box(nameof(SoundCard), "slow work", 1, 2)
                        .Link(nameof(MineChain), nameof(AudioQueue), LinkKind.Uses, "Post")
                        .Link(nameof(AudioQueue), nameof(SoundRequest), LinkKind.Holds)
                        .Link(nameof(AudioQueue), nameof(SoundCard), LinkKind.Uses, "Pump")
                }
            };
        }
    }
}
