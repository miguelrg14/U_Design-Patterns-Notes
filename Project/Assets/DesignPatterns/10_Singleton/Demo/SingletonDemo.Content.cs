namespace DesignPatterns.D10_Singleton
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class SingletonDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Singleton",
                Scenario = "Four emitters play sounds. The audio device mixes eight voices at most.",
                Problem = "Every emitter creates its own pool. Each pool respects the limit, and together " +
                    "they can start 32 voices on a device that mixes 8.",
                Solution = "A private constructor and a static Instance leave one VoicePool, so the limit " +
                    "covers every caller. It also outlives everything: Reset does not free its voices " +
                    "until you drop the instance. Creation is lazy and not thread safe.",
                WhenNot = "For easy access alone. If one instance is enough, create one and pass it in. " +
                    "A singleton hides dependencies and leaks state between tests.",
                Without = new ModeInfo
                {
                    Summary = "One pool per emitter: each counts only its own voices.",
                    Code =
@"public sealed class NaiveEmitter
{
    private readonly NaiveVoicePool pool =
        new NaiveVoicePool();

    public bool Play()
        => pool.TryPlay(Clip);
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveEmitter), "client", 1, 0)
                        .Box(nameof(NaiveVoicePool), "one per emitter", 1, 1)
                        .Link(nameof(NaiveEmitter), nameof(NaiveVoicePool), LinkKind.Creates)
                },
                With = new ModeInfo
                {
                    Summary = "One global pool. Try Reset after playing.",
                    Code =
@"private static VoicePool instance;

private VoicePool() { }

public static VoicePool Instance =>
    instance ?? (instance = new VoicePool());

internal static void Drop()
    => instance = null;

// Emitter
public bool Play()
    => VoicePool.Instance.TryPlay(Clip);",
                    Diagram = new Diagram()
                        .Box(nameof(Emitter), "client", 1, 0)
                        .Box(nameof(VoicePool), "singleton", 1, 1)
                        .Link(nameof(Emitter), nameof(VoicePool), LinkKind.Uses)
                        .Link(nameof(VoicePool), nameof(VoicePool), LinkKind.Holds)
                }
            };
        }
    }
}
