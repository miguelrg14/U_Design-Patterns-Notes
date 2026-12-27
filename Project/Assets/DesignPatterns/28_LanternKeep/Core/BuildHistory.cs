using System.Collections.Generic;

namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>Invoker: runs build commands and remembers them for undo.</summary>
    internal sealed class BuildHistory
    {
        private readonly Stack<IBuildCommand> done = new Stack<IBuildCommand>();

        public int Count => done.Count;

        public void Execute(IBuildCommand command)
        {
            command.Execute();
            done.Push(command);
        }

        public bool Undo()
        {
            if (done.Count == 0) return false;
            done.Pop().Undo();
            return true;
        }

        public void Clear() => done.Clear();
    }
}
