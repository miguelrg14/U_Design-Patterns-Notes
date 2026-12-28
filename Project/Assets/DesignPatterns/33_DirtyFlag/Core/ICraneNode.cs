namespace DesignPatterns.D33_DirtyFlag
{
    public interface ICraneNode
    {
        Pose World { get; }

        /// <summary>How many times this node has worked out its world pose.</summary>
        int Recalculations { get; }

        void Turn(float degrees);
        void Slide(float x, float y);
    }
}
