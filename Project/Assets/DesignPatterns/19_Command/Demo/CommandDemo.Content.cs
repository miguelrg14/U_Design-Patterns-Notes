namespace DesignPatterns.D19_Command
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class CommandDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Command",
                Scenario = "A tile editor: paint on an 8x8 grid, undo, redo, and replay the session.",
                Problem = "The editor writes to the grid and remembers one cell. Undo works once, and it empties " +
                    "the cell, so whatever was underneath is gone.",
                Solution = "Each edit is an object with Execute and Undo that keeps what it overwrote. EditHistory " +
                    "stores the objects. Undo here runs the inverse operation, so a step is small and can be " +
                    "replayed; Memento instead puts back a whole saved state.",
                WhenNot = "If nobody undoes, queues, logs or replays the action, call the method. " +
                    "A command class per button is a lot of code for nothing.",
                Without = new ModeInfo
                {
                    Summary = "Edits go straight to the grid; undo means erase.",
                    Code =
@"public void Paint(int x, int y, int colour)
{
    grid.Set(x, y, colour);
    lastX = x;
    lastY = y;
    CanUndo = true;
}

// Undo()
grid.Set(lastX, lastY, 0);
CanUndo = false;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveTileEditor), "editor", 1, 0)
                        .Box(nameof(TileGrid), "receiver", 1, 1)
                        .Link(nameof(NaiveTileEditor), nameof(TileGrid), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "Every edit is an object that the history keeps.",
                    Code =
@"// PaintTile
public void Execute(TileGrid grid)
{
    previous = grid[x, y];
    grid.Set(x, y, colour);
}

public void Undo(TileGrid grid)
    => grid.Set(x, y, previous);

// EditHistory.Do(command)
command.Execute(grid);
done.Add(command);
undone.Clear();",
                    Diagram = new Diagram()
                        .Box(nameof(EditHistory), "invoker", 1, 0)
                        .Box(nameof(IEditCommand), "interface", 1, 1)
                        .Box(nameof(PaintTile), "command", 0, 2)
                        .Box(nameof(FillRow), "command", 2, 2)
                        .Box(nameof(TileGrid), "receiver", 1, 3)
                        .Link(nameof(EditHistory), nameof(IEditCommand), LinkKind.Holds)
                        .Link(nameof(PaintTile), nameof(IEditCommand), LinkKind.Implements)
                        .Link(nameof(FillRow), nameof(IEditCommand), LinkKind.Implements)
                        .Link(nameof(PaintTile), nameof(TileGrid), LinkKind.Uses)
                        .Link(nameof(FillRow), nameof(TileGrid), LinkKind.Uses)
                }
            };
        }
    }
}
