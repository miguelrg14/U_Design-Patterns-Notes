namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>Everything a spell might ever do to a prop, in one interface.</summary>
    public interface INaiveProp
    {
        void Open();
        void Ignite();
        void Break();
    }
}
