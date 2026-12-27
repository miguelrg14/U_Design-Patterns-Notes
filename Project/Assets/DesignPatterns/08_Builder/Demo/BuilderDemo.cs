using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D08_Builder
{
    /// <summary>Ships are built part by part, then fly as far as their speed takes them in one second.</summary>
    public sealed partial class BuilderDemo : DemoBase
    {
        private const float PartDelay = 0.15f;
        private const float MetresPerSpeed = 0.06f;
        private const float DockX = -3.4f;

        private static readonly string[] productNames = { "Ship", "Parts list" };
        private static readonly Color waterColor = DemoUI.Hex(0x1E3A52);
        private static readonly Color dockColor = DemoUI.Hex(0x6B5440);
        private static readonly Color steelColor = DemoUI.Hex(0x9AA5B8);
        private static readonly Color hullColor = DemoUI.Hex(0xD9DEE8);
        private static readonly Color engineColor = DemoUI.Hex(0xF08A2C);
        private static readonly Color gunColor = DemoUI.Hex(0xE0533D);
        private static readonly Color cargoColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color boardColor = DemoUI.Hex(0x2C4C8C);

        private readonly List<Transform> parts = new List<Transform>();
        private Shipyard yard;
        private ShipBuilder shipBuilder;
        private PartsListBuilder listBuilder;
        private int product;
        private int run;

        protected override void Build(DemoMode mode)
        {
            yard = mode == DemoMode.With ? new Shipyard() : null;
            shipBuilder = mode == DemoMode.With ? new ShipBuilder() : null;
            listBuilder = mode == DemoMode.With ? new PartsListBuilder() : null;
            parts.Clear();
            run++;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.6f, 0f), new Vector3(11f, 0.2f, 7.5f), waterColor);
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(DockX, -0.3f, side * 1.5f), new Vector3(3.8f, 0.4f, 0.5f), dockColor);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = DockX + side * 1.7f;
                Stage.Add(PrimitiveType.Cylinder, new Vector3(x, 1.1f, 2.3f), new Vector3(0.25f, 1.6f, 0.25f), steelColor);
                Stage.Add(PrimitiveType.Cube, new Vector3(x, 2.7f, 1.7f), new Vector3(0.2f, 0.2f, 1.5f), engineColor);
            }
            // Gate at the distance a scout of speed 90 covers
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cylinder, new Vector3(DockX + 90 * MetresPerSpeed + 1.9f, 0.3f, side * 1.5f),
                    new Vector3(0.25f, 0.8f, 0.25f), cargoColor, side > 0 ? "speed 90" : "");
            Stage.Frame(new Vector3(0f, 0.4f, 0f), 8f);
        }

        protected override void DrawControls()
        {
            Button("Build scout", BuildScout);
            Button("Build hauler", BuildHauler);
            Button("Try without engine", TryWithoutEngine);
            Choice("Product", product, productNames, i => product = i);
        }

        protected override void Showcase()
        {
            TryWithoutEngine();
            Stage.After(0.4f, BuildScout);
        }

        private void BuildScout()
        {
            if (Mode == DemoMode.With)
            {
                Construct(yard.ConstructScout, "Scout", 90);
                return;
            }
            // Wanted: 3 engines, 1 gun
            var ship = new NaiveShip(1, 1, 3, 0);
            ShowNaive(ship, "Scout", 90);
        }

        private void BuildHauler()
        {
            if (Mode == DemoMode.With) Construct(yard.ConstructHauler, "Hauler", 30);
            else ShowNaive(new NaiveShip(2, 2, 0, 3), "Hauler", 30);
        }

        private void Construct(Action<IShipBuilder> recipe, string name, int wanted)
        {
            Flash(yard);
            if (product == 0)
            {
                recipe(shipBuilder);
                Flash(shipBuilder);
                Ship ship = shipBuilder.Build();
                Flash(ship);
                Assemble(ship.Parts, ship.Hull, name, ship.Speed, wanted);
            }
            else
            {
                recipe(listBuilder);
                Flash(listBuilder);
                PartsList list = listBuilder.Build();
                Flash(list);
                ShowList(list.Lines, name);
            }
        }

        private void ShowNaive(NaiveShip ship, string name, int wanted)
        {
            Flash(ship);
            if (product == 1)
            {
                ShowList(new[]
                {
                    "hull, size " + ship.Hull, ship.Engines + " x engine",
                    ship.Guns + " x gun", ship.Cargo + " x cargo pod"
                }, name);
                return;
            }
            Assemble(NaiveParts(ship), ship.Hull, name, ship.Speed, wanted);
        }

        private static List<ShipPart> NaiveParts(NaiveShip ship)
        {
            var list = new List<ShipPart> { ShipPart.Hull };
            for (int i = 0; i < ship.Engines; i++) list.Add(ShipPart.Engine);
            for (int i = 0; i < ship.Guns; i++) list.Add(ShipPart.Gun);
            for (int i = 0; i < ship.Cargo; i++) list.Add(ShipPart.Cargo);
            return list;
        }

        private void TryWithoutEngine()
        {
            if (Mode == DemoMode.With)
            {
                shipBuilder.Reset();
                shipBuilder.AddHull(1);
                shipBuilder.AddGuns(1);
                Flash(shipBuilder);
                try
                {
                    shipBuilder.Build();
                }
                catch (InvalidOperationException error)
                {
                    ClearShip();
                    Metric("engineless ship", "refused");
                    Log("Build() threw: " + error.Message, LogKind.Good);
                }
            }
            else
            {
                var ship = new NaiveShip(1, 0, 1, 0);
                Flash(ship);
                ClearShip();
                List<ShipPart> list = NaiveParts(ship);
                var counts = new int[4];
                foreach (ShipPart part in list) AddPart(part, counts[(int)part]++, ship.Hull);
                Stage.SetLabel(parts[0], "no engine");
                Metric("engineless ship", "accepted", true);
                Log("A ship with no engine was accepted", LogKind.Bad);
            }
        }

        private void ClearShip()
        {
            run++;
            foreach (Transform part in parts) Stage.Remove(part);
            parts.Clear();
        }

        private void Assemble(IReadOnlyList<ShipPart> order, int hull, string name, int speed, int wanted)
        {
            ClearShip();
            int current = run;
            var counts = new int[4];
            for (int i = 0; i < order.Count; i++)
            {
                ShipPart part = order[i];
                int index = counts[(int)part]++;
                Stage.After(i * PartDelay, () =>
                {
                    if (current == run) AddPart(part, index, hull);
                });
            }
            Stage.After(order.Count * PartDelay + 0.3f, () =>
            {
                if (current != run) return;
                foreach (Transform part in parts)
                    Stage.Move(part, part.position + Vector3.right * (speed * MetresPerSpeed), 1f);
                Stage.SetLabel(parts[0], name + ": speed " + speed);
                Metric("speed", speed.ToString(), speed != wanted);
                Log(name + " speed " + speed + ", wanted " + wanted, speed == wanted ? LogKind.Good : LogKind.Bad);
            });
        }

        private void AddPart(ShipPart part, int index, int hull)
        {
            float length = 1.6f + hull * 0.5f;
            var at = new Vector3(DockX, 0f, 0f);
            switch (part)
            {
                case ShipPart.Hull:
                    Drop(PrimitiveType.Cube, at, new Vector3(length, 0.5f, 1.2f), hullColor);
                    Transform nose = Drop(PrimitiveType.Cube, at + new Vector3(length * 0.5f, 0f, 0f),
                        new Vector3(0.85f, 0.45f, 0.85f), steelColor);
                    nose.rotation = Quaternion.Euler(0f, 45f, 0f);
                    break;
                case ShipPart.Engine:
                    Transform engine = Drop(PrimitiveType.Cylinder, at + new Vector3(-length * 0.5f - 0.3f, 0f, (index - 1) * 0.42f),
                        new Vector3(0.36f, 0.32f, 0.36f), engineColor);
                    engine.rotation = Quaternion.Euler(0f, 0f, 90f);
                    break;
                case ShipPart.Gun:
                    var gun = at + new Vector3(0.6f - index * 0.55f, 0.45f, 0f);
                    Drop(PrimitiveType.Sphere, gun, Vector3.one * 0.45f, gunColor);
                    Drop(PrimitiveType.Cube, gun + new Vector3(0.35f, 0.1f, 0f), new Vector3(0.55f, 0.1f, 0.1f), gunColor);
                    break;
                default:
                    Drop(PrimitiveType.Cube, at + new Vector3(0.6f - index * 0.65f, 0.55f, 0f),
                        new Vector3(0.55f, 0.55f, 0.9f), cargoColor);
                    break;
            }
        }

        private Transform Drop(PrimitiveType type, Vector3 to, Vector3 size, Color color)
        {
            Transform item = Stage.Add(type, to + Vector3.up * 1.5f, size, color);
            Stage.Move(item, to, 0.25f);
            parts.Add(item);
            return item;
        }

        private void ShowList(IReadOnlyList<string> lines, string name)
        {
            ClearShip();
            Transform board = Stage.Add(PrimitiveType.Cube, new Vector3(1.5f, -0.3f, 0f), new Vector3(3.4f, 0.1f, 5.6f), boardColor);
            parts.Add(board);
            for (int i = 0; i < lines.Count; i++)
                parts.Add(Stage.Add(PrimitiveType.Cube, new Vector3(1.5f, -0.15f, 1.8f - i * 1.2f),
                    new Vector3(2.4f, 0.1f, 0.35f), hullColor, lines[i]));
            Log(name + " parts list: " + lines.Count + " lines", LogKind.Good);
        }
    }
}
