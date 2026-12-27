using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D19_Command
{
    /// <summary>A small tile editor with its history laid out in front of the grid.</summary>
    public sealed partial class CommandDemo : DemoBase
    {
        private const float Pitch = 0.75f, HistoryZ = -4f, SlotWidth = 0.5f;
        private const int Slots = 16;

        private static readonly string[] colourNames = { "Grass", "Water", "Sand", "Lava" };
        private static readonly Color[] colours =
            { DemoUI.Hex(0x333B4F), DemoUI.Hex(0x5BA85A), DemoUI.Hex(0x3F8FD0), DemoUI.Hex(0xD9BC70), DemoUI.Hex(0xE0533D) };
        private static readonly Color boardColor = DemoUI.Hex(0x6B4A32);
        private static readonly Color trayColor = DemoUI.Hex(0x222838);
        private static readonly Color cursorColor = DemoUI.Hex(0xF2F0E6);

        private readonly Transform[,] tiles = new Transform[TileGrid.Size, TileGrid.Size];
        private readonly List<Transform> history = new List<Transform>();
        // What each action should give back, kept by the view to count wrong tiles
        private readonly List<int[]> before = new List<int[]>();
        private readonly List<KeyValuePair<int, bool>> trail = new List<KeyValuePair<int, bool>>();
        private TileGrid grid;
        private EditHistory edits;
        private NaiveTileEditor editor;
        private Transform cursor, rowMarker;
        private int colour, row, replay;

        protected override void Build(DemoMode mode)
        {
            history.Clear();
            before.Clear();
            trail.Clear();
            row = 3;
            replay++;
            grid = new TileGrid();
            grid.CellChanged += ShowCell;
            edits = mode == DemoMode.With ? new EditHistory(grid) : null;
            editor = mode == DemoMode.Without ? new NaiveTileEditor(grid) : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.3f, 0f), new Vector3(6.5f, 0.2f, 6.5f), boardColor);
            for (int y = 0; y < TileGrid.Size; y++)
                for (int x = 0; x < TileGrid.Size; x++)
                    tiles[x, y] = Stage.Add(PrimitiveType.Cube, TileCentre(x, y), new Vector3(0.68f, 0.2f, 0.68f), colours[0]);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.3f, HistoryZ), new Vector3(Slots * SlotWidth + 0.4f, 0.2f, 0.7f),
                trayColor, mode == DemoMode.With ? "history" : "last cell");
            cursor = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(0.08f, 0.6f, 0.75f), cursorColor);
            rowMarker = Stage.Add(PrimitiveType.Sphere, RowPosition(), Vector3.one * 0.35f, cursorColor, "row");
            Stage.Frame(new Vector3(0f, 0f, -0.6f), 8f, 55f);
            ShowHistory();
            ShowMetrics(0);
        }

        protected override void DrawControls()
        {
            Choice("Colour", colour, colourNames, index => colour = index);
            bool with = Mode == DemoMode.With;
            Button("Fill row", Fill);
            Button("Undo", Undo, with ? edits.UndoCount > 0 : editor.CanUndo);
            Button("Redo", Redo, with && edits.RedoCount > 0);
            Button("Replay", Replay, with && edits.UndoCount > 0);
        }

        protected override void OnGroundClick(Vector3 point)
        {
            int x = Mathf.RoundToInt(point.x / Pitch + 3.5f);
            int y = Mathf.RoundToInt(point.z / Pitch + 3.5f);
            if (x >= 0 && x < TileGrid.Size && y >= 0 && y < TileGrid.Size) Paint(x, y);
        }

        protected override void Showcase()
        {
            colour = 2;
            row = 1;
            Fill();
            colour = 1;
            row = 4;
            Fill();
            for (int i = 0; i < 4; i++) Paint(2 + i, 6);
            Stage.After(0.6f, () =>
            {
                colour = 3;
                Paint(3, 4);
                Paint(4, 4);
            });
            Stage.After(1.4f, Undo);
            Stage.After(2.2f, Undo);
        }

        private static Vector3 TileCentre(int x, int y) => new Vector3((x - 3.5f) * Pitch, -0.1f, (y - 3.5f) * Pitch);

        private Vector3 RowPosition() => new Vector3(-3.6f, 0.1f, (row - 3.5f) * Pitch);

        private void Paint(int x, int y)
        {
            row = y;
            Stage.Move(rowMarker, RowPosition(), 0.15f);
            if (grid[x, y] == colour + 1) return;
            Remember(false);
            if (Mode == DemoMode.With)
            {
                Flash(edits);
                Flash(nameof(PaintTile));
                edits.Do(new PaintTile(x, y, colour + 1));
            }
            else
            {
                Flash(editor);
                editor.Paint(x, y, colour + 1);
            }
            Flash(grid);
            Log("paint " + colourNames[colour] + " at " + (x + 1) + "," + (y + 1));
            ShowHistory();
            ShowMetrics(0);
        }

        private void Fill()
        {
            Stage.Move(rowMarker, RowPosition(), 0.15f);
            Remember(true);
            if (Mode == DemoMode.With)
            {
                Flash(edits);
                Flash(nameof(FillRow));
                edits.Do(new FillRow(row, colour + 1));
            }
            else
            {
                Flash(editor);
                editor.FillRow(row, colour + 1);
            }
            Flash(grid);
            Log("fill row " + (row + 1) + " with " + colourNames[colour]);
            ShowHistory();
            ShowMetrics(0);
        }

        private void Undo()
        {
            StopReplay();
            if (Mode == DemoMode.With) Flash(edits);
            else Flash(editor);
            if (!(Mode == DemoMode.With ? edits.Undo() : editor.Undo()))
            {
                Log("undo: nothing remembered", LogKind.Bad);
                return;
            }
            Flash(grid);

            int[] expected = before[before.Count - 1];
            before.RemoveAt(before.Count - 1);
            int wrong = 0;
            for (int i = 0; i < expected.Length; i++)
                if (grid[i % TileGrid.Size, i / TileGrid.Size] != expected[i]) wrong++;
            if (wrong == 0) Log("undo: the grid is as it was", LogKind.Good);
            else Log("undo: " + wrong + (wrong == 1 ? " tile is wrong" : " tiles are wrong"), LogKind.Bad);
            ShowHistory();
            ShowMetrics(wrong);
        }

        private void Redo()
        {
            StopReplay();
            int step = edits.UndoCount + 1;
            before.Add(Snapshot());
            if (!edits.Redo()) return;
            Flash(edits);
            Flash(grid);
            Log("redo step " + step);
            ShowHistory();
            ShowMetrics(0);
        }

        private void Replay()
        {
            Flash(edits);
            var changes = new List<Vector3Int>();
            var copy = new TileGrid();
            copy.CellChanged += (x, y, value) => changes.Add(new Vector3Int(x, y, value));
            edits.Replay(copy);

            foreach (Transform tile in tiles) Stage.Tint(tile, colours[0]);
            float each = Mathf.Min(0.12f, 2.5f / Mathf.Max(1, changes.Count));
            int id = ++replay;
            for (int i = 0; i < changes.Count; i++)
            {
                Vector3Int change = changes[i];
                Stage.After(each * (i + 1), () =>
                {
                    // An edit made during the replay wins over it
                    if (id == replay) ShowCell(change.x, change.y, change.z);
                });
            }
            Log("replay: " + edits.UndoCount + " commands on an empty grid", LogKind.Good);
        }

        private int[] Snapshot()
        {
            var cells = new int[TileGrid.Size * TileGrid.Size];
            for (int i = 0; i < cells.Length; i++) cells[i] = grid[i % TileGrid.Size, i / TileGrid.Size];
            return cells;
        }

        private void Remember(bool fill)
        {
            StopReplay();
            before.Add(Snapshot());
            int steps = Mode == DemoMode.With ? edits.UndoCount : 0;
            trail.RemoveRange(steps, trail.Count - steps);
            trail.Add(new KeyValuePair<int, bool>(colour + 1, fill));
        }

        private void StopReplay()
        {
            replay++;
            for (int y = 0; y < TileGrid.Size; y++)
                for (int x = 0; x < TileGrid.Size; x++)
                    Stage.Tint(tiles[x, y], colours[grid[x, y]]);
        }

        private void ShowCell(int x, int y, int value)
        {
            Stage.Tint(tiles[x, y], colours[value]);
            Stage.Punch(tiles[x, y]);
        }

        private void ShowHistory()
        {
            foreach (Transform item in history) Stage.Remove(item);
            history.Clear();

            int done = Mode == DemoMode.With ? edits.UndoCount : editor.CanUndo ? 1 : 0;
            int total = Mode == DemoMode.With ? done + edits.RedoCount : done;
            // Only the newest steps fit on the tray
            int first = Mathf.Max(0, done - Slots + 1);
            for (int i = first; i < total && i - first < Slots; i++)
            {
                KeyValuePair<int, bool> step = trail[Mode == DemoMode.With ? i : trail.Count - 1];
                // Undone steps stay, flat and faded, until a new command drops them
                bool live = i < done;
                Color color = live ? colours[step.Key] : Color.Lerp(colours[step.Key], trayColor, 0.65f);
                float height = !live ? 0.15f : step.Value ? 0.6f : 0.35f;
                history.Add(Stage.Add(PrimitiveType.Cube, new Vector3(SlotX(i - first), height * 0.5f - 0.2f, HistoryZ),
                    new Vector3(0.4f, height, 0.4f), color));
            }
            Stage.Move(cursor, new Vector3(SlotX(done - first) - SlotWidth * 0.5f, 0.1f, HistoryZ), 0.15f);
        }

        private static float SlotX(int slot) => (slot - (Slots - 1) * 0.5f) * SlotWidth;

        private void ShowMetrics(int wrong)
        {
            int steps = Mode == DemoMode.With ? edits.UndoCount : editor.CanUndo ? 1 : 0;
            Metric("undo steps available", steps.ToString(), Mode == DemoMode.Without && before.Count > steps);
            Metric("wrong tiles after undo", wrong.ToString(), wrong > 0);
        }
    }
}
