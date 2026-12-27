using System.Collections.Generic;

namespace DesignPatterns.D19_Command
{
    /// <summary>Invoker: runs commands and keeps them for undo, redo and replay.</summary>
    public sealed class EditHistory
    {
        private readonly TileGrid grid;
        private readonly List<IEditCommand> done = new List<IEditCommand>();
        private readonly Stack<IEditCommand> undone = new Stack<IEditCommand>();

        public EditHistory(TileGrid grid) => this.grid = grid;

        public int UndoCount => done.Count;
        public int RedoCount => undone.Count;

        public void Do(IEditCommand command)
        {
            command.Execute(grid);
            done.Add(command);
            undone.Clear();
        }

        public bool Undo()
        {
            if (done.Count == 0) return false;
            IEditCommand command = done[done.Count - 1];
            done.RemoveAt(done.Count - 1);
            command.Undo(grid);
            undone.Push(command);
            return true;
        }

        public bool Redo()
        {
            if (undone.Count == 0) return false;
            IEditCommand command = undone.Pop();
            command.Execute(grid);
            done.Add(command);
            return true;
        }

        /// <summary>The target must be in the state the session started from, here empty.</summary>
        public void Replay(TileGrid target)
        {
            foreach (IEditCommand command in done) command.Execute(target);
        }
    }
}
