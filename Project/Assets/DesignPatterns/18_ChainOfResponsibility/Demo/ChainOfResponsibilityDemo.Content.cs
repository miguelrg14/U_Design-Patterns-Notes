namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ChainOfResponsibilityDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Chain of Responsibility",
                Scenario = "A pause menu, a dialogue box and the game all want the E key. Only the top open layer should take it.",
                Problem = "Every open layer receives the key. One press of E resumes from the menu, dismisses the " +
                    "dialogue behind it and opens a door behind both.",
                Solution = "Each InputLayer either takes the key or hands it to the next one. The sender talks only " +
                    "to the first link and does not know who will answer. The order of the chain is the priority.",
                WhenNot = "If one fixed object always takes the request, call it. If every listener must react, " +
                    "that is Observer. Remember that a request can reach the end without anybody taking it.",
                Without = new ModeInfo
                {
                    Summary = "The router hands each key to every layer.",
                    Code =
@"public IReadOnlyList<InputLayer> Send(
    GameKey key)
{
    var reacted = new List<InputLayer>();
    foreach (InputLayer layer in layers)
        if (layer.Handle(key)
                .HandledBy != null)
            reacted.Add(layer);
    return reacted;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveKeyRouter), "broadcasts", 1, 0)
                        .Box(nameof(PauseMenu), "layer", 0, 1)
                        .Box(nameof(DialogueBox), "layer", 1, 1)
                        .Box(nameof(Gameplay), "layer", 2, 1)
                        .Link(nameof(NaiveKeyRouter), nameof(PauseMenu), LinkKind.Holds)
                        .Link(nameof(NaiveKeyRouter), nameof(DialogueBox), LinkKind.Holds)
                        .Link(nameof(NaiveKeyRouter), nameof(Gameplay), LinkKind.Holds)
                },
                With = new ModeInfo
                {
                    Summary = "The first layer willing to take the key ends the chain.",
                    Code =
@"// InputLayer
private void Handle(GameKey key,
    KeyResult result)
{
    result.Seen.Add(this);
    if (TryHandle(key))
        result.HandledBy = this;
    else next?.Handle(key, result);
}

// set up once
menu.SetNext(dialogue).SetNext(gameplay);",
                    Diagram = new Diagram()
                        .Box(nameof(InputLayer), "handler", 1, 0)
                        .Box(nameof(PauseMenu), "concrete handler", 0, 1)
                        .Box(nameof(DialogueBox), "concrete handler", 1, 1)
                        .Box(nameof(Gameplay), "concrete handler", 2, 1)
                        .Link(nameof(InputLayer), nameof(InputLayer), LinkKind.Holds, "next")
                        .Link(nameof(PauseMenu), nameof(InputLayer), LinkKind.Implements)
                        .Link(nameof(DialogueBox), nameof(InputLayer), LinkKind.Implements)
                        .Link(nameof(Gameplay), nameof(InputLayer), LinkKind.Implements)
                }
            };
        }
    }
}
