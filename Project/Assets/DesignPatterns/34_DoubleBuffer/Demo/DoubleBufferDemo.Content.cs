namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class DoubleBufferDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Double Buffer",
                Scenario = "Each step, a burning cell lights its four neighbours and turns to ash.",
                Problem = "With one array, the step reads cells it has just written. A new flame spreads in the " +
                    "same step, so the fire races to the right and down, far faster than left or up.",
                Solution = "Read the current array, write the next one, then swap the two references. Nothing is " +
                    "copied. The graphics card shows pictures this way: draw in the back buffer, then swap.",
                WhenNot = "It costs twice the memory. Skip it if order does not matter or nobody reads half-made " +
                    "state. The next array holds old data, so write every cell. A snapshot is a copy to " +
                    "keep; these two take turns.",
                Without = new ModeInfo
                {
                    Summary = "One array: read and write mixed.",
                    Code =
@"// NaiveFireField.Step
for (int i = 0; i < cells.Length; i++)
    cells[i] =
        FireRules.Next(cells, size, i);

// FireRules.Next
if (cell == Cell.Burning) return Cell.Ash;",
                    Diagram = Diagram(nameof(NaiveFireField), "one array")
                },
                With = new ModeInfo
                {
                    Summary = "Read current, write next, swap.",
                    Code =
@"// FireField.Step
for (int i = 0; i < next.Length; i++)
    next[i] =
        FireRules.Next(current, size, i);
(current, next) = (next, current);

// FireRules.Next
if (cell == Cell.Burning) return Cell.Ash;",
                    Diagram = Diagram(nameof(FireField), "two arrays")
                }
            };
        }

        private static Diagram Diagram(string field, string role) => new Diagram()
            .Box(nameof(DoubleBufferDemo), "steps, clicks", 1, 0)
            .Box(field, role, 1, 1)
            .Box(nameof(FireRules), "shared rule", 0, 2)
            .Box(nameof(Cell), "cell state", 2, 2)
            .Link(nameof(DoubleBufferDemo), field, LinkKind.Uses, "Step")
            .Link(field, nameof(FireRules), LinkKind.Uses, "Next")
            .Link(field, nameof(Cell), LinkKind.Holds, "cells");
    }
}
