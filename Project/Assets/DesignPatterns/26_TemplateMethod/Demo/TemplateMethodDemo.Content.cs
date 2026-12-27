namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class TemplateMethodDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Template Method",
                Scenario = "Every boss attack must warn, strike and recover. The hero dodges a warning of 0.5 s or more.",
                Problem = "Each attack writes the whole sequence itself. The breath was added later without the " +
                    "warning, and hits a player who had no time to react.",
                Solution = "BossTurn writes the order once in Run(), which subclasses cannot override. They supply " +
                    "the strike and, if needed, the hook after it. The warning cannot be forgotten.",
                WhenNot = "If variants must reorder the steps, or need many hooks, compose instead. Strategy " +
                    "replaces the whole algorithm through an object that can change at run time; here " +
                    "inheritance replaces single steps, fixed by the class.",
                Without = new ModeInfo
                {
                    Summary = "Each attack repeats the sequence.",
                    Code =
@"// NaiveBreathTurn
public IReadOnlyList<TurnStep> Run()
    => new List<TurnStep>
{
    new TurnStep(""breath"", 0.6f),
    new TurnStep(""fire"", 0.5f),
    new TurnStep(TurnStep.Recover, 0.6f)
};",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveSlamTurn), "full sequence", 0, 0)
                        .Box(nameof(NaiveBreathTurn), "full sequence", 2, 0)
                },
                With = new ModeInfo
                {
                    Summary = "The base class owns the order.",
                    Code =
@"// BossTurn
public IReadOnlyList<TurnStep> Run()
{
    var steps = new List<TurnStep> {
        new TurnStep(TurnStep.Telegraph,
            WarningSeconds), Strike() };
    TurnStep after = AfterStrike();
    if (after != null) steps.Add(after);
    steps.Add(new TurnStep(
        TurnStep.Recover, 0.6f));
    return steps;
}",
                    Diagram = new Diagram()
                        .Box(nameof(BossTurn), "template", 1, 0)
                        .Box(nameof(SlamTurn), "concrete", 0, 1)
                        .Box(nameof(BreathTurn), "concrete", 2, 1)
                        .Link(nameof(SlamTurn), nameof(BossTurn), LinkKind.Implements)
                        .Link(nameof(BreathTurn), nameof(BossTurn), LinkKind.Implements)
                }
            };
        }
    }
}
