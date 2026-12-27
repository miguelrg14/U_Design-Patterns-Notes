namespace DesignPatterns.D17_Proxy
{
    /// <summary>Subject: what the map knows about a region.</summary>
    public interface IMapRegion
    {
        string Name { get; }
        RegionData Open();
    }
}
