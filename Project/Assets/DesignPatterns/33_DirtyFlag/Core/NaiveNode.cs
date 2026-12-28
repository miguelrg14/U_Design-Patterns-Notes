using System.Collections.Generic;

namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>Every change works out the whole branch again, at once.</summary>
    public sealed class NaiveNode : ICraneNode
    {
        private readonly List<NaiveNode> children = new List<NaiveNode>();
        private readonly NaiveNode parent;
        private readonly WorkCounter counter;
        private float x, y, angle;

        public NaiveNode(NaiveNode parent, float x, float y, WorkCounter counter)
        {
            this.parent = parent;
            this.x = x;
            this.y = y;
            this.counter = counter;
            parent?.children.Add(this);
            Recalculate();
        }

        public Pose World { get; private set; }
        public int Recalculations { get; private set; }

        public void Turn(float degrees)
        {
            angle = degrees;
            Recalculate();
        }

        public void Slide(float newX, float newY)
        {
            x = newX;
            y = newY;
            Recalculate();
        }

        private void Recalculate()
        {
            Pose from = parent == null ? default : parent.World;
            World = from.Child(x, y, angle);
            Recalculations++;
            counter.Add();
            foreach (NaiveNode child in children) child.Recalculate();
        }
    }
}
