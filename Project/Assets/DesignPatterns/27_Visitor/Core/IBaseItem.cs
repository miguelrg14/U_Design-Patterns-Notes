namespace DesignPatterns.D27_Visitor
{
    /// <summary>Element: its only duty to reports is to say what it is.</summary>
    public interface IBaseItem
    {
        void Accept(IBaseVisitor visitor);
    }
}
