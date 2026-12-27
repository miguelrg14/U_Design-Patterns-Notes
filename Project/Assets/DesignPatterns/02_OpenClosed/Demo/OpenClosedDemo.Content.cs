namespace DesignPatterns.D02_OpenClosed
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class OpenClosedDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Open/Closed",
                Scenario = "A spell shows its area on a 9x9 floor, then hits those tiles. A new shape, the ring, arrives late.",
                Problem = "Each operation has its own switch over the shapes. Adding the ring means editing working code " +
                    "in every switch. One was forgotten: the ring is previewed and never hits.",
                Solution = "A shape answers one question, Covers(dx, dy), and AreaAttack uses only that. A new shape is a " +
                    "new class: tested code stays closed, the set of shapes stays open. The mechanism is Strategy; the " +
                    "point here is the goal, adding a case without editing what already works.",
                WhenNot = "Do not guess extension points. Wait for the second or third real variation before adding " +
                    "an interface; until then a switch is easier to read.",
                Without = new ModeInfo
                {
                    Summary = "An enum and two switches that must stay in step.",
                    Code =
@"// Preview
switch (shape)
{
    case NaiveShape.Square: /* ... */
    case NaiveShape.Cross:  /* ... */
    case NaiveShape.Ring:
        covers = Math.Max(dx, dy) == 2;
        break;
    default: covers = false; break;
}

// Hit: same switch, without Ring
    default: covers = false; break;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveAreaAttack), "two switches", 1, 0)
                        .Box(nameof(NaiveShape), "enum", 1, 1)
                        .Link(nameof(NaiveAreaAttack), nameof(NaiveShape), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "The attack is closed; new shapes plug in.",
                    Code =
@"public interface IAreaShape
{
    bool Covers(int dx, int dy);
}

// AreaAttack, for Preview and Hit alike
if (shape.Covers(x - Size / 2, y - Size / 2))
    cells.Add(new Cell(x, y));

// RingArea, the whole change
public bool Covers(int dx, int dy) =>
    Math.Max(Math.Abs(dx), Math.Abs(dy))
        == radius;",
                    Diagram = new Diagram()
                        .Box(nameof(AreaAttack), "closed", 1, 0)
                        .Box(nameof(IAreaShape), "interface", 1, 1)
                        .Box(nameof(SquareArea), "shape", 0, 2)
                        .Box(nameof(CrossArea), "shape", 1, 2)
                        .Box(nameof(RingArea), "new shape", 2, 2)
                        .Link(nameof(AreaAttack), nameof(IAreaShape), LinkKind.Uses)
                        .Link(nameof(SquareArea), nameof(IAreaShape), LinkKind.Implements)
                        .Link(nameof(CrossArea), nameof(IAreaShape), LinkKind.Implements)
                        .Link(nameof(RingArea), nameof(IAreaShape), LinkKind.Implements)
                }
            };
        }
    }
}
