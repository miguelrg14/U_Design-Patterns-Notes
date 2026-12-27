namespace DesignPatterns.D01_SingleResponsibility
{
    public readonly struct CartLine
    {
        public readonly string Name;
        public readonly decimal Price;

        public CartLine(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
