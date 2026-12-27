using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>A shop counter: buy items, read the receipt, pay.</summary>
    public sealed partial class SingleResponsibilityDemo : DemoBase
    {
        private const int MaxItems = 6;
        private const float StackHeight = 3.4f;

        private static readonly string[] itemNames = { "Potion", "Arrows", "Rope" };
        private static readonly decimal[] itemPrices = { 1.6m, 2.4m, 3.6m };
        private static readonly Color floorColor = DemoUI.Hex(0x2B3040);
        private static readonly Color wallColor = DemoUI.Hex(0x3A3F55);
        private static readonly Color woodColor = DemoUI.Hex(0x8B5A34);
        private static readonly Color boardColor = DemoUI.Hex(0xC08A52);
        private static readonly Color paperColor = DemoUI.Hex(0xE9E4D4);
        private static readonly Color coinColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color excessColor = DemoUI.Hex(0xE0533D);

        private readonly List<Transform> realStack = new List<Transform>();
        private readonly List<Transform> chargeStack = new List<Transform>();
        private Cart cart;
        private ReceiptFormatter formatter;
        private PurchaseLedger ledger;
        private NaiveShopCounter counter;
        private Transform paper, realPlate, chargePlate;
        private bool wholeGold;

        private IReadOnlyList<CartLine> Lines => Mode == DemoMode.With ? cart.Lines : counter.Lines;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            cart = with ? new Cart() : null;
            formatter = with ? new ReceiptFormatter() : null;
            ledger = with ? new PurchaseLedger() : null;
            counter = with ? null : new NaiveShopCounter();
            wholeGold = false;
            realStack.Clear();
            chargeStack.Clear();

            Box(new Vector3(0f, -0.1f, 0f), new Vector3(13f, 0.2f, 7f), floorColor);
            Box(new Vector3(0f, 1.8f, 3.4f), new Vector3(13f, 3.6f, 0.2f), wallColor);
            for (int i = 0; i < 2; i++)
            {
                float y = 2f + i * 0.9f;
                Box(new Vector3(-0.8f, y, 3.1f), new Vector3(5f, 0.12f, 0.4f), woodColor);
                for (int k = 0; k < 7; k++)
                    Stage.Add(PrimitiveType.Sphere, new Vector3(-2.9f + k * 0.7f, y + 0.27f, 3.1f),
                        Vector3.one * 0.4f, Color.HSVToRGB((k * 0.13f + i * 0.4f) % 1f, 0.35f, 0.65f));
            }

            // Shopkeeper behind the counter
            Stage.Add(PrimitiveType.Capsule, new Vector3(-0.8f, 1.1f, 1.5f), new Vector3(0.9f, 0.8f, 0.9f), DemoUI.Hex(0x4C7FB8));
            Stage.Add(PrimitiveType.Sphere, new Vector3(-0.8f, 2.2f, 1.5f), Vector3.one * 0.65f, DemoUI.Hex(0xE8B894));

            Box(new Vector3(-0.8f, 0.5f, 0f), new Vector3(5.4f, 1f, 1.6f), woodColor);
            Box(new Vector3(-0.8f, 1.05f, 0f), new Vector3(5.7f, 0.1f, 1.9f), boardColor);

            paper = Box(new Vector3(-4.8f, 0.9f, -0.4f), new Vector3(1.7f, 1.8f, 0.1f), paperColor);
            Box(new Vector3(3.2f, 0.1f, -0.6f), new Vector3(1.1f, 0.2f, 1.1f), wallColor);
            Box(new Vector3(4.9f, 0.1f, -0.6f), new Vector3(1.1f, 0.2f, 1.1f), wallColor);
            // Labels sit on plates in front, or they would cover the coins
            realPlate = Box(new Vector3(3.2f, 0.05f, -2f), new Vector3(1.1f, 0.1f, 0.5f), coinColor);
            chargePlate = Box(new Vector3(4.9f, 0.05f, -2f), new Vector3(1.1f, 0.1f, 0.5f), coinColor);

            Stage.Frame(new Vector3(0f, 1.5f, 0f), 9f, 30f);
            ShowReceipt();
            ShowStacks(null);
            Metric("charged / real price", "0 / 0");
        }

        protected override void DrawControls()
        {
            bool room = Lines.Count < MaxItems;
            Button("Add potion", () => AddItem(0), room);
            Button("Add arrows", () => AddItem(1), room);
            Button("Add rope", () => AddItem(2), room);
            Toggle("Whole gold", wholeGold, SetWholeGold);
            Button("Pay", Pay, Lines.Count > 0);
        }

        protected override void Showcase()
        {
            AddItem(0);
            Stage.After(0.3f, () => AddItem(1));
            Stage.After(0.6f, () => AddItem(2));
            Stage.After(1f, () => SetWholeGold(true));
            Stage.After(1.5f, Pay);
        }

        private void AddItem(int item)
        {
            if (Lines.Count >= MaxItems) return;
            int slot = Lines.Count;
            if (Mode == DemoMode.With)
            {
                cart.Add(itemNames[item], itemPrices[item]);
                Flash(cart);
            }
            else
            {
                counter.Add(itemNames[item], itemPrices[item]);
                Flash(counter);
            }

            var spot = new Vector3(-3f + slot * 0.88f, 1.1f, -0.2f);
            if (item == 0)
            {
                Drop(PrimitiveType.Sphere, spot + Vector3.up * 0.3f, Vector3.one * 0.6f, DemoUI.Hex(0xD9536F));
                Drop(PrimitiveType.Cylinder, spot + Vector3.up * 0.72f, new Vector3(0.2f, 0.15f, 0.2f), paperColor);
            }
            else if (item == 1)
            {
                for (int k = -1; k <= 1; k++)
                {
                    Vector3 shaft = spot + new Vector3(k * 0.17f, 0.5f, 0f);
                    Drop(PrimitiveType.Cylinder, shaft, new Vector3(0.08f, 0.5f, 0.08f), boardColor);
                    Drop(PrimitiveType.Sphere, shaft + Vector3.up * 0.55f, Vector3.one * 0.18f, DemoUI.Hex(0xB8C4D6));
                }
            }
            else
            {
                for (int k = 0; k < 3; k++)
                    Drop(PrimitiveType.Cylinder, spot + Vector3.up * (0.09f + k * 0.17f),
                        new Vector3(0.7f - k * 0.1f, 0.08f, 0.7f - k * 0.1f), DemoUI.Hex(0xD8B77A - k * 0x101010));
            }

            ShowReceipt();
            ShowStacks(null);
            Log(itemNames[item] + " added at " + Gold(itemPrices[item]));
        }

        private void SetWholeGold(bool value)
        {
            wholeGold = value;
            if (Mode == DemoMode.With) formatter.WholeGold = value;
            else counter.WholeGold = value;
            ShowReceipt();
            ShowStacks(null);
            Log("Receipts in whole gold: " + (value ? "on" : "off"));
        }

        private void Pay()
        {
            decimal charged;
            if (Mode == DemoMode.With)
            {
                charged = cart.Total;
                ledger.Record(charged);
                Flash(cart);
                Flash(ledger);
            }
            else
            {
                charged = counter.Pay();
                Flash(counter);
            }

            decimal real = RealPrice();
            bool wrong = charged != real;
            ShowStacks(charged);
            Metric("charged / real price", Gold(charged) + " / " + Gold(real), wrong);
            Log("Charged " + Gold(charged) + " for goods worth " + Gold(real), wrong ? LogKind.Bad : LogKind.Good);
        }

        private decimal RealPrice()
        {
            decimal total = 0m;
            foreach (CartLine line in Lines) total += line.Price;
            return total;
        }

        private void ShowReceipt()
        {
            string text;
            if (Mode == DemoMode.With)
            {
                text = formatter.Format(cart);
                if (cart.Lines.Count > 0) Flash(formatter);
            }
            else text = counter.Receipt();
            Stage.SetLabel(paper, "RECEIPT\n" + text);
            Stage.Punch(paper);
        }

        /// <summary>One disc per started gold coin, on the same scale for both stacks.</summary>
        private void ShowStacks(decimal? charged)
        {
            decimal real = RealPrice();
            float perGold = StackHeight / Mathf.Max(9f, (float)real + 1f);
            BuildStack(realStack, 3.2f, (float)real, (float)real, perGold);
            BuildStack(chargeStack, 4.9f, (float)(charged ?? 0m), (float)real, perGold);
            Stage.SetLabel(realPlate, "price " + Gold(real));
            Stage.SetLabel(chargePlate, charged.HasValue ? "paid " + Gold(charged.Value) : "not paid");
        }

        private void BuildStack(List<Transform> stack, float x, float amount, float real, float perGold)
        {
            foreach (Transform coin in stack) Stage.Remove(coin);
            stack.Clear();
            float from = 0f;
            while (from < amount - 0.001f)
            {
                // Split at whole coins and at the real price, so only the overcharge is red
                float to = Mathf.Min(amount, Mathf.Floor(from + 0.001f) + 1f);
                if (from < real - 0.001f) to = Mathf.Min(to, real);
                float height = (to - from) * perGold;
                Color color = from >= real - 0.001f ? excessColor : coinColor;
                stack.Add(Stage.Add(PrimitiveType.Cylinder, new Vector3(x, 0.2f + from * perGold + height * 0.5f, -0.6f),
                    new Vector3(0.85f, height * 0.42f, 0.85f), color));
                from = to;
            }
        }

        private Transform Box(Vector3 position, Vector3 size, Color color) =>
            Stage.Add(PrimitiveType.Cube, position, size, color);

        private void Drop(PrimitiveType type, Vector3 at, Vector3 size, Color color)
        {
            Transform part = Stage.Add(type, at + Vector3.up * 0.8f, size, color);
            Stage.Move(part, at, 0.25f);
        }

        private static string Gold(decimal amount) => amount.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
