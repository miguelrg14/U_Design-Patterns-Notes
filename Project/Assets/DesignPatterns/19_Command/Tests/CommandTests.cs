using NUnit.Framework;

namespace DesignPatterns.D19_Command
{
    public class CommandTests
    {
        private static int Painted(TileGrid grid)
        {
            int count = 0;
            for (int y = 0; y < TileGrid.Size; y++)
                for (int x = 0; x < TileGrid.Size; x++)
                    if (grid[x, y] != 0) count++;
            return count;
        }

        [Test]
        public void UndoAll_RestoresTheOriginalGrid()
        {
            var grid = new TileGrid();
            grid.Set(2, 1, 3);
            var history = new EditHistory(grid);
            history.Do(new PaintTile(2, 1, 1));
            history.Do(new FillRow(1, 2));
            history.Do(new PaintTile(5, 5, 4));

            while (history.Undo()) { }

            Assert.That(grid[2, 1], Is.EqualTo(3));
            Assert.That(Painted(grid), Is.EqualTo(1));
        }

        [Test]
        public void NewCommand_ClearsRedo()
        {
            var history = new EditHistory(new TileGrid());
            history.Do(new PaintTile(0, 0, 1));
            history.Undo();

            history.Do(new PaintTile(1, 0, 1));

            Assert.That(history.RedoCount, Is.EqualTo(0));
            Assert.That(history.Redo(), Is.False);
        }

        [Test]
        public void Replay_RebuildsTheSessionOnAnEmptyGrid()
        {
            var history = new EditHistory(new TileGrid());
            history.Do(new FillRow(3, 2));
            history.Do(new PaintTile(0, 3, 4));
            var copy = new TileGrid();

            history.Replay(copy);

            Assert.That(copy[0, 3], Is.EqualTo(4));
            Assert.That(copy[7, 3], Is.EqualTo(2));
        }

        [Test]
        public void Naive_Undo_LosesTheOverwrittenTile()
        {
            var grid = new TileGrid();
            var editor = new NaiveTileEditor(grid);
            editor.Paint(1, 1, 2);
            editor.Paint(1, 1, 3);

            editor.Undo();

            Assert.That(grid[1, 1], Is.EqualTo(0));
            Assert.That(editor.Undo(), Is.False);
        }
    }
}
