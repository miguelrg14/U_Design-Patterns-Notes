namespace DesignPatterns.D29_GameLoop
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class GameLoopDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Game Loop",
                Scenario = "The same cannon shot on a fast computer and two slow ones, shown at half speed.",
                Problem = "If each frame is one step as long as the frame, the result depends on the computer. " +
                    "The shots end in different places, and a long step can jump over a thin wall.",
                Solution = "Add the frame time to an accumulator and simulate in fixed steps of 1/60 s. " +
                    "Draw between the last two steps, so that movement stays smooth at any frame rate.",
                WhenNot = "Unity already owns the loop: FixedUpdate is the fixed step and Rigidbody " +
                    "interpolation is the blend. Write your own only for a simulation outside of it. " +
                    "Update Method is different: the loop calling each object once per frame.",
                Without = new ModeInfo
                {
                    Summary = "One step per frame, as long as the frame.",
                    Code =
@"// NaiveLoop
public void Frame(float seconds)
{
    // a slow frame is one long step
    Shot.Step(seconds);
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveLoop), "one step a frame", 1, 0)
                        .Box(nameof(Shot), "simulation", 1, 1)
                        .Link(nameof(NaiveLoop), nameof(Shot), LinkKind.Uses, "step")
                },
                With = new ModeInfo
                {
                    Summary = "Fixed steps of 1/60 s; the drawing blends the last two.",
                    Code =
@"accumulator += seconds;
for (int i = 0; accumulator >= StepSeconds
    && i < MaxSteps; i++)
{
    previousX = Shot.X;
    previousY = Shot.Y;
    Shot.Step(StepSeconds);
    accumulator -= StepSeconds;
}",
                    Diagram = new Diagram()
                        .Box(nameof(FixedLoop), "accumulator", 1, 0)
                        .Box(nameof(Shot), "simulation", 1, 1)
                        .Link(nameof(FixedLoop), nameof(Shot), LinkKind.Uses, "step")
                }
            };
        }
    }
}
