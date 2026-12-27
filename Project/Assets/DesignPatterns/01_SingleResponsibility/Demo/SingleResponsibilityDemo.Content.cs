namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class SingleResponsibilityDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Single Responsibility",
                Scenario = "A shop counter sells goods, prints a receipt and takes the money. " +
                    "The designer asks for receipts in whole gold.",
                Problem = "One class keeps the lines, writes the receipt and charges. A helper that prices a line " +
                    "serves both the text and the money, so rounding it for the receipt also changes what the player pays.",
                Solution = "Give each reason to change its own class: Cart owns the purchase, ReceiptFormatter the text, " +
                    "PurchaseLedger the record. The receipt request now touches a class that cannot reach the charge.",
                WhenNot = "Do not split a small class whose parts always change together. " +
                    "One reason to change does not mean one method per class.",
                Without = new ModeInfo
                {
                    Summary = "One counter does everything with one price helper.",
                    Code =
@"// NaiveShopCounter
public decimal Pay()
{
    decimal total = 0m;
    foreach (CartLine line in lines)
        total += PriceOf(line);
    entries.Add(total);
    return total;
}

private decimal PriceOf(CartLine line) =>
    WholeGold
        ? Math.Round(line.Price,
            MidpointRounding.AwayFromZero)
        : line.Price;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveShopCounter), "does it all", 1, 0)
                },
                With = new ModeInfo
                {
                    Summary = "Purchase, receipt and bookkeeping are separate classes.",
                    Code =
@"// ReceiptFormatter
private string Gold(decimal amount)
{
    if (WholeGold)
        amount = Math.Round(amount,
            MidpointRounding.AwayFromZero);
    return amount.ToString(""0.#"",
        CultureInfo.InvariantCulture);
}

// At the counter
ledger.Record(cart.Total);",
                    Diagram = new Diagram()
                        .Box(nameof(Cart), "purchase", 1, 0)
                        .Box(nameof(ReceiptFormatter), "text", 0, 1)
                        .Box(nameof(PurchaseLedger), "record", 2, 1)
                        .Link(nameof(ReceiptFormatter), nameof(Cart), LinkKind.Uses)
                }
            };
        }
    }
}
