namespace DesignPatterns.D27_Visitor
{
    // Each class overrides Accept, so "this" has the exact type and picks the matching Visit

    public sealed class Crate : IBaseItem
    {
        public void Accept(IBaseVisitor visitor) => visitor.Visit(this);
    }

    public class Turret : IBaseItem
    {
        public virtual void Accept(IBaseVisitor visitor) => visitor.Visit(this);
    }

    public sealed class ArmoredTurret : Turret
    {
        // Without this override the call would bind to Visit(Turret)
        public override void Accept(IBaseVisitor visitor) => visitor.Visit(this);
    }
}
