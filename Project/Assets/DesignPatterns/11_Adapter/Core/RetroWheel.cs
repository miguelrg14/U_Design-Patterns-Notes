namespace DesignPatterns.D11_Adapter
{
    /// <summary>Adaptee: stands for a vendor driver that cannot be changed.</summary>
    public sealed class RetroWheel
    {
        /// <summary>0 to 900 degrees, straight at 450.</summary>
        public int Angle { get; set; } = 450;

        /// <summary>0 to 255, where 255 is released.</summary>
        public int Pedal { get; set; } = 255;
    }
}
