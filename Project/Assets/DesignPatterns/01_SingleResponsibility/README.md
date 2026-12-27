# 01 · Single Responsibility

A shop counter sells goods, prints a receipt and takes the money. The designer asks for receipts in whole gold.

**Problem.** One class keeps the lines, writes the receipt and charges. A helper that prices a line serves both the text and the money, so rounding it for the receipt also changes what the player pays.

**Solution.** Give each reason to change its own class: Cart owns the purchase, ReceiptFormatter the text, PurchaseLedger the record. The receipt request now touches a class that cannot reach the charge.

**When not to use it.** Do not split a small class whose parts always change together. One reason to change does not mean one method per class.

Scene: `01_SingleResponsibility.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the principle

One counter does everything with one price helper.

![Without the principle](../../../../docs/screenshots/01_SingleResponsibility_without.jpg)

```csharp
// NaiveShopCounter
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
        : line.Price;
```

```mermaid
classDiagram
    class NaiveShopCounter {
        <<does it all>>
    }
```

## With the principle

Purchase, receipt and bookkeeping are separate classes.

![With the principle](../../../../docs/screenshots/01_SingleResponsibility_with.jpg)

```csharp
// ReceiptFormatter
private string Gold(decimal amount)
{
    if (WholeGold)
        amount = Math.Round(amount,
            MidpointRounding.AwayFromZero);
    return amount.ToString("0.#",
        CultureInfo.InvariantCulture);
}

// At the counter
ledger.Record(cart.Total);
```

```mermaid
classDiagram
    class Cart {
        <<purchase>>
    }
    class ReceiptFormatter {
        <<text>>
    }
    class PurchaseLedger {
        <<record>>
    }
    ReceiptFormatter ..> Cart : uses
```
