namespace DesignPatterns.D27_Visitor
{
    /// <summary>One operation over the base, with a method per kind of item.</summary>
    public interface IBaseVisitor
    {
        void Visit(Crate crate);
        void Visit(Turret turret);
        void Visit(ArmoredTurret turret);
    }
}
