using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D17_Proxy
{
    /// <summary>A map of twelve regions; only the ones the player opens need to be in memory.</summary>
    public sealed partial class ProxyDemo : DemoBase
    {
        private const int Columns = 4;
        private const float TileWidth = 2.2f, TileDepth = 1.9f;
        private const float BarWidth = 9.4f, BarZ = -3.7f;

        private static readonly Color seaColor = DemoUI.Hex(0x1F3550);
        private static readonly Color fogColor = DemoUI.Hex(0x4A5066);
        private static readonly Color plateColor = DemoUI.Hex(0x222838);
        private static readonly Color wallColor = DemoUI.Hex(0xD9C9A3);
        private static readonly Color roofColor = DemoUI.Hex(0xC25B46);
        private static readonly Color trunkColor = DemoUI.Hex(0x6B4A32);
        private static readonly Color leafColor = DemoUI.Hex(0x2F6B3A);
        private static readonly Color rockColor = DemoUI.Hex(0x8C8F99);
        private static readonly Color pinColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color[] groundColors =
            { DemoUI.Hex(0x5E9E58), DemoUI.Hex(0xB59F6B), DemoUI.Hex(0x9A7F68), DemoUI.Hex(0x7FAE5C) };

        private readonly Transform[] tiles = new Transform[12];
        private readonly HashSet<int> visited = new HashSet<int>();
        private LoadMeter meter;
        private WorldMap map;
        private NaiveWorldMap naive;
        private Transform bar, pin, pinHead;
        private int selected;

        protected override void Build(DemoMode mode)
        {
            visited.Clear();
            selected = -1;
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.45f, 0f), new Vector3(10.2f, 0.2f, 7f), seaColor);
            for (int i = 0; i < tiles.Length; i++)
            {
                Vector3 at = TileCentre(i);
                tiles[i] = Stage.Add(PrimitiveType.Cube, at + Vector3.down * 0.15f,
                    new Vector3(TileWidth, 0.3f, TileDepth), fogColor);
                Stage.Add(PrimitiveType.Cube, at + new Vector3(0f, 0.04f, -0.7f), new Vector3(1.5f, 0.08f, 0.35f),
                    plateColor, WorldMap.Names[i]);
            }
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, BarZ), new Vector3(BarWidth + 0.2f, 0.2f, 0.55f), plateColor);
            bar = Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0f, BarZ), Vector3.zero, pinColor);
            pin = Stage.Add(PrimitiveType.Cylinder, new Vector3(-4.95f, 0.45f, 0f), new Vector3(0.12f, 0.45f, 0.12f), wallColor);
            pinHead = Stage.Add(PrimitiveType.Sphere, new Vector3(-4.95f, 1f, 0f), Vector3.one * 0.4f, pinColor);
            Stage.Frame(new Vector3(0f, 0f, -0.3f), 8.2f, 45f);

            meter = new LoadMeter();
            meter.Loaded += OnLoaded;
            ShowBar();
            map = mode == DemoMode.With ? new WorldMap(meter) : null;
            naive = mode == DemoMode.Without ? new NaiveWorldMap(meter) : null;
            if (mode == DemoMode.Without) Log("start: all 12 regions loaded", LogKind.Bad);
            else Log("start: nothing loaded", LogKind.Good);
            ShowMetric();
        }

        protected override void DrawControls()
        {
            Choice("Open region", selected, WorldMap.Names, Open);
        }

        protected override void OnGroundClick(Vector3 point)
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                Vector3 offset = point - TileCentre(i);
                if (Mathf.Abs(offset.x) <= TileWidth * 0.5f && Mathf.Abs(offset.z) <= TileDepth * 0.5f) Open(i);
            }
        }

        protected override void Showcase()
        {
            Open(0);
            Stage.After(0.7f, () => Open(5));
            Stage.After(1.4f, () => Open(10));
        }

        private static Vector3 TileCentre(int index)
        {
            int row = index / Columns;
            return new Vector3((index % Columns - 1.5f) * 2.4f, 0f, (1 - row) * 2.15f + 0.3f);
        }

        private void Open(int index)
        {
            selected = index;
            visited.Add(index);
            int before = meter.Units;
            if (Mode == DemoMode.With)
            {
                Flash(map);
                Flash(nameof(LazyMapRegion));
                map.Open(index);
            }
            else
            {
                Flash(naive);
                Flash(nameof(MapRegion));
                naive.Open(index);
            }

            string name = WorldMap.Names[index];
            if (meter.Units > before) Log(name + ": loaded on first open", LogKind.Good);
            else Log(name + ": already in memory");
            Vector3 at = TileCentre(index) + new Vector3(0.75f, 0f, -0.2f);
            Stage.Move(pin, at + Vector3.up * 0.45f, 0.3f);
            Stage.Move(pinHead, at + Vector3.up, 0.3f);
            Stage.Punch(pinHead);
            ShowMetric();
        }

        private void OnLoaded(string region)
        {
            int index = Array.IndexOf(WorldMap.Names, region);
            var data = new RegionData(region);
            Flash(nameof(MapRegion));
            Stage.Tint(tiles[index], groundColors[(int)data.Terrain]);
            Stage.Punch(tiles[index]);
            for (int i = 0; i < data.Landmarks; i++)
                AddLandmark(data.Terrain, TileCentre(index) + new Vector3((i - (data.Landmarks - 1) * 0.5f) * 0.62f, 0f, 0.3f));
            ShowBar();
        }

        private void AddLandmark(Terrain terrain, Vector3 at)
        {
            switch (terrain)
            {
                case Terrain.Forest:
                    Stage.Add(PrimitiveType.Cylinder, at + Vector3.up * 0.2f, new Vector3(0.14f, 0.2f, 0.14f), trunkColor);
                    Stage.Add(PrimitiveType.Sphere, at + Vector3.up * 0.6f, Vector3.one * 0.55f, leafColor);
                    break;
                case Terrain.Towers:
                    Stage.Add(PrimitiveType.Cylinder, at + Vector3.up * 0.4f, new Vector3(0.3f, 0.4f, 0.3f), wallColor);
                    Stage.Add(PrimitiveType.Sphere, at + Vector3.up * 0.85f, Vector3.one * 0.38f, roofColor);
                    break;
                case Terrain.Rocks:
                    Transform rock = Stage.Add(PrimitiveType.Cube, at + Vector3.up * 0.2f, new Vector3(0.45f, 0.45f, 0.45f), rockColor);
                    rock.rotation = Quaternion.Euler(20f, 35f, 15f);
                    break;
                default:
                    Stage.Add(PrimitiveType.Cube, at + Vector3.up * 0.18f, new Vector3(0.45f, 0.36f, 0.45f), wallColor);
                    Transform roof = Stage.Add(PrimitiveType.Cube, at + Vector3.up * 0.38f, new Vector3(0.34f, 0.34f, 0.48f), roofColor);
                    roof.rotation = Quaternion.Euler(0f, 0f, 45f);
                    break;
            }
        }

        private void ShowBar()
        {
            float fill = BarWidth * meter.Units / (MapRegion.LoadCost * tiles.Length);
            bar.localScale = new Vector3(fill, 0.25f, 0.4f);
            bar.position = new Vector3((fill - BarWidth) * 0.5f, 0f, BarZ);
            Stage.SetLabel(bar, "load " + meter.Units + " units");
        }

        private void ShowMetric()
        {
            Metric("load units / regions visited", meter.Units + " / " + visited.Count,
                meter.Units > visited.Count * MapRegion.LoadCost);
        }
    }
}
