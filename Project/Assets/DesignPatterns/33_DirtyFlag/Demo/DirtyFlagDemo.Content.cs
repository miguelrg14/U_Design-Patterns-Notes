namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class DirtyFlagDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Dirty Flag",
                Scenario = "A crane move changes 5 parts. Green: worked out once. Red: many times. Amber: dirty.",
                Problem = "A part's place comes from its parents. If every change updates its whole branch at once, " +
                    "the hooks are worked out again and again, and only the last result is used.",
                Solution = "A change only marks the branch as dirty. The place is worked out when it is read, once. " +
                    "Unity marks a UI layout for a later rebuild: LayoutRebuilder.MarkLayoutForRebuild.",
                WhenNot = "Not if each change needs its result at once, or the sum is cheap. A forgotten mark " +
                    "gives old data, a hard bug. The work arrives on the first read. A cache keeps " +
                    "results; the flag says one is old.",
                Without = new ModeInfo
                {
                    Summary = "Each change recalculates its whole branch.",
                    Code =
@"// NaiveNode
public void Turn(float degrees)
{
    angle = degrees;
    Recalculate();
}

// at the end of Recalculate
foreach (NaiveNode child in children)
    child.Recalculate();",
                    Diagram = Diagram(nameof(NaiveNode))
                },
                With = new ModeInfo
                {
                    Summary = "A change marks; a read recalculates.",
                    Code =
@"// CraneNode.MarkDirty
if (IsDirty) return;
IsDirty = true;
foreach (CraneNode child in children)
    child.MarkDirty();

// CraneNode.World
if (!IsDirty) return world;
Pose from = parent == null
    ? default : parent.World;
world = from.Child(x, y, angle);
IsDirty = false;",
                    Diagram = Diagram(nameof(CraneNode))
                }
            };
        }

        private static Diagram Diagram(string node) => new Diagram()
            .Box(nameof(DirtyFlagDemo), "operator", 1, 0)
            .Box(nameof(CraneLayout), "parts list", 0, 1)
            .Box(node, "node", 1, 2)
            .Box(nameof(Pose), "world result", 0, 3)
            .Box(nameof(WorkCounter), "counts work", 2, 3)
            .Link(nameof(DirtyFlagDemo), node, LinkKind.Uses, "change")
            .Link(nameof(DirtyFlagDemo), nameof(CraneLayout), LinkKind.Uses, "builds")
            .Link(node, nameof(Pose), LinkKind.Holds, "world")
            .Link(node, nameof(WorkCounter), LinkKind.Uses, "count");
    }
}
