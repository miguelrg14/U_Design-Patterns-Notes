namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>The crane as data: every parent comes before its children.</summary>
    public static class CraneLayout
    {
        public const int Base = 0, Mast = 1, LowArm = 2, MiddleArm = 3, HighArm = 4;

        public static readonly (int Parent, float X, float Y, PartKind Kind)[] Parts =
        {
            (-1, -3.6f, 0.45f, PartKind.Base),
            (Base, 0f, 0.45f, PartKind.Joint),
            (Mast, 0f, 4.3f, PartKind.Joint),
            (LowArm, 2.6f, 0f, PartKind.Joint),
            (MiddleArm, 2.6f, 0f, PartKind.Joint),
            (HighArm, 2.4f, 0f, PartKind.Joint),
            (LowArm, -1.9f, 0f, PartKind.Joint),
            (6, 0f, -0.6f, PartKind.Weight),
            (LowArm, 0.55f, -0.55f, PartKind.Cab),
            (MiddleArm, 0f, -1.5f, PartKind.Hook),
            (9, 0f, -0.45f, PartKind.Crate),
            (HighArm, 0f, -2.1f, PartKind.Hook),
            (11, 0f, -0.45f, PartKind.Crate),
            (5, 0f, -1.1f, PartKind.Hook),
            (13, 0f, -0.45f, PartKind.Crate),
            (14, 0f, -0.55f, PartKind.Crate),
            (LowArm, 0f, 1.2f, PartKind.Joint),
            (16, 0.6f, 0f, PartKind.Flag),
            (Base, -0.7f, -0.25f, PartKind.Wheel),
            (Base, 0.7f, -0.25f, PartKind.Wheel)
        };
    }
}
