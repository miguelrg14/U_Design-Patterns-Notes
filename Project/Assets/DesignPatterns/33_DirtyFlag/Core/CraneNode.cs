using System.Collections.Generic;

namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>A change only marks the branch. The world pose is worked out when it is read.</summary>
    public sealed class CraneNode : ICraneNode
    {
        private readonly List<CraneNode> children = new List<CraneNode>();
        private readonly CraneNode parent;
        private readonly WorkCounter counter;
        private float x, y, angle;
        private Pose world;

        public CraneNode(CraneNode parent, float x, float y, WorkCounter counter)
        {
            this.parent = parent;
            this.x = x;
            this.y = y;
            this.counter = counter;
            parent?.children.Add(this);
        }

        /// <summary>A new node has never been worked out, so it starts dirty.</summary>
        public bool IsDirty { get; private set; } = true;

        public int Recalculations { get; private set; }

        public Pose World
        {
            get
            {
                if (!IsDirty) return world;
                // Reading the parent cleans it first
                Pose from = parent == null ? default : parent.World;
                world = from.Child(x, y, angle);
                IsDirty = false;
                Recalculations++;
                counter.Add();
                return world;
            }
        }

        public void Turn(float degrees)
        {
            angle = degrees;
            MarkDirty();
        }

        public void Slide(float newX, float newY)
        {
            x = newX;
            y = newY;
            MarkDirty();
        }

        private void MarkDirty()
        {
            // Safe to stop: a read cleans the parents first, so below a dirty node all are dirty
            if (IsDirty) return;
            IsDirty = true;
            foreach (CraneNode child in children) child.MarkDirty();
        }
    }
}
