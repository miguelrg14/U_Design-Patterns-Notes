namespace DesignPatterns.D11_Adapter
{
    /// <summary>Target: what the kart understands.</summary>
    public interface ISteeringInput
    {
        Steering Read();
    }
}
