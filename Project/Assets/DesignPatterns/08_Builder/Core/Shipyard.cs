namespace DesignPatterns.D08_Builder
{
    /// <summary>Director: knows the recipes, not what is being produced.</summary>
    public sealed class Shipyard
    {
        public void ConstructScout(IShipBuilder builder)
        {
            builder.Reset();
            builder.AddHull(1);
            builder.AddEngines(3);
            builder.AddGuns(1);
        }

        public void ConstructHauler(IShipBuilder builder)
        {
            builder.Reset();
            builder.AddHull(2);
            builder.AddEngines(2);
            builder.AddCargo(3);
        }
    }
}
