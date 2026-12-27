using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>A key falls through the input layers, from the top one down.</summary>
    public sealed partial class ChainOfResponsibilityDemo : DemoBase
    {
        private const float Gap = 2.3f, DropX = 1.1f, Step = 0.3f;

        private static readonly string[] layerNames = { "Pause menu", "Dialogue box", "Gameplay" };
        private static readonly string[] keyNames = { "E", "Esc", "F9" };
        private static readonly Color[] layerColors = { DemoUI.Hex(0x4F6FB5), DemoUI.Hex(0x7A5BA8), DemoUI.Hex(0x4C8C4A) };
        private static readonly Color closedColor = DemoUI.Hex(0x343A4B);
        private static readonly Color floorColor = DemoUI.Hex(0x222838);
        private static readonly Color paperColor = DemoUI.Hex(0xE8E2D0);
        private static readonly Color keyColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color lostColor = DemoUI.Hex(0x8C8F99);
        private static readonly Color wrongColor = DemoUI.Hex(0xE0533D);
        private static readonly Color woodColor = DemoUI.Hex(0x9A6B42);

        private readonly Transform[] slabs = new Transform[3];
        private readonly List<Transform> menuParts = new List<Transform>();
        private readonly List<Transform> dialogueParts = new List<Transform>();
        private readonly HashSet<int> wronged = new HashSet<int>();
        private PauseMenu menu;
        private DialogueBox dialogue;
        private Gameplay gameplay;
        private NaiveKeyRouter router;
        private Transform door, ball;
        private int drop;

        protected override void Build(DemoMode mode)
        {
            menu = new PauseMenu { IsOpen = true };
            dialogue = new DialogueBox { IsOpen = true };
            gameplay = new Gameplay(menu);
            router = null;
            if (mode == DemoMode.With) menu.SetNext(dialogue).SetNext(gameplay);
            else router = new NaiveKeyRouter(menu, dialogue, gameplay);
            ball = null;
            drop++;
            menuParts.Clear();
            dialogueParts.Clear();
            wronged.Clear();

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -1.3f, 0f), new Vector3(8.6f, 0.2f, 3.6f), floorColor);
            for (int i = 0; i < 3; i++)
            {
                slabs[i] = Stage.Add(PrimitiveType.Cube, new Vector3(0f, Height(i) - 0.1f, 0f),
                    new Vector3(7f, 0.2f, 2.6f), layerColors[i]);
                Stage.Add(PrimitiveType.Cube, new Vector3(-2.5f, Height(i) + 0.05f, -1.2f),
                    new Vector3(1.6f, 0.1f, 0.2f), floorColor, layerNames[i]);
            }
            AddMenuParts();
            AddDialogueParts();
            AddRoom();
            ShowAll();
            Stage.Frame(new Vector3(0f, 2.1f, 0f), 8.2f, 25f);
        }

        protected override void DrawControls()
        {
            Button("Press E", () => Press(GameKey.E));
            Button("Press Esc", () => Press(GameKey.Escape));
            Button("Press F9", () => Press(GameKey.F9));
            Toggle("Pause menu", menu.IsOpen, open => { menu.IsOpen = open; ShowAll(); });
            Toggle("Dialogue", dialogue.IsOpen, open => { dialogue.IsOpen = open; ShowAll(); });
        }

        protected override void Showcase() => Press(GameKey.E);

        private static float Height(int layer) => (2 - layer) * Gap;

        private void Press(GameKey key)
        {
            wronged.Clear();
            ShowAll();
            if (ball != null) Stage.Remove(ball);
            ball = Stage.Add(PrimitiveType.Sphere, new Vector3(DropX, Height(0) + 1.5f, 0f), Vector3.one * 0.55f,
                keyColor, keyNames[(int)key]);

            var reactions = new List<InputLayer>();
            var path = new List<InputLayer>();
            if (Mode == DemoMode.With)
            {
                KeyResult result = menu.Handle(key);
                path.AddRange(result.Visited);
                if (result.HandledBy != null) reactions.Add(result.HandledBy);
            }
            else
            {
                Flash(router);
                reactions.AddRange(router.Send(key));
                path.AddRange(new InputLayer[] { menu, dialogue, gameplay });
            }

            Metric("reactions per key", reactions.Count.ToString(), reactions.Count > 1);
            Fall(++drop, 0, key, path, reactions);
        }

        // One layer per step, so the order of the chain can be followed
        private void Fall(int id, int step, GameKey key, List<InputLayer> path, List<InputLayer> reactions)
        {
            if (id != drop) return;
            if (step == path.Count)
            {
                if (Mode == DemoMode.With && reactions.Count > 0) return;
                Stage.Move(ball, new Vector3(DropX, -0.9f, 0f), Step);
                if (reactions.Count > 0) return;
                Stage.Tint(ball, lostColor);
                Stage.SetLabel(ball, keyNames[(int)key] + ": unhandled");
                Log(keyNames[(int)key] + ": nobody took it", LogKind.Info);
                return;
            }

            Stage.Move(ball, new Vector3(DropX, Height(step) + 0.3f, 0f), Step, () =>
            {
                InputLayer layer = path[step];
                if (reactions.Contains(layer)) React(step, key, reactions.Count > 1 && reactions[0] != layer);
                else if (Mode == DemoMode.With)
                {
                    Flash(layer);
                    Log(layerNames[step] + " passes it on");
                }
                Fall(id, step + 1, key, path, reactions);
            });
        }

        private void React(int layer, GameKey key, bool unwanted)
        {
            Flash(layer == 0 ? (object)menu : layer == 1 ? dialogue : (object)gameplay);
            if (unwanted) wronged.Add(layer);
            ShowLayer(layer);
            // Gameplay can open the menu again
            if (layer == 2) ShowLayer(0);
            Stage.Punch(slabs[layer]);
            string what = layer == 0 ? (key == GameKey.E ? "resumes the game" : "closes")
                : layer == 1 ? "is dismissed"
                : key == GameKey.E ? (gameplay.DoorOpen ? "opens the door" : "shuts the door")
                : "opens the pause menu";
            Log(keyNames[(int)key] + ": " + layerNames[layer] + " " + what, unwanted ? LogKind.Bad : LogKind.Good);
        }

        private void ShowAll()
        {
            for (int i = 0; i < 3; i++) ShowLayer(i);
        }

        private void ShowLayer(int layer)
        {
            bool open = layer == 0 ? menu.IsOpen : layer != 1 || dialogue.IsOpen;
            Stage.Tint(slabs[layer], wronged.Contains(layer) ? wrongColor : open ? layerColors[layer] : closedColor);
            if (layer == 2)
            {
                Stage.Move(door, new Vector3(gameplay.DoorOpen ? 3.1f : 2.55f, Height(2) + 0.6f, 0.9f), 0.25f);
                return;
            }
            List<Transform> parts = layer == 0 ? menuParts : dialogueParts;
            foreach (Transform part in parts) part.gameObject.SetActive(open);
            Stage.SetLabel(parts[0], !open ? "" : layer == 0 ? "Resume" : "\"Wait!\"");
        }

        private void AddMenuParts()
        {
            float y = Height(0);
            menuParts.Add(Stage.Add(PrimitiveType.Cube, new Vector3(-1.3f, y + 0.25f, 0f), new Vector3(1.4f, 0.4f, 0.4f), paperColor));
            menuParts.Add(Stage.Add(PrimitiveType.Cube, new Vector3(2.5f, y + 0.5f, 0.5f), new Vector3(0.3f, 1f, 0.3f), paperColor));
            menuParts.Add(Stage.Add(PrimitiveType.Cube, new Vector3(3f, y + 0.5f, 0.5f), new Vector3(0.3f, 1f, 0.3f), paperColor));
        }

        private void AddDialogueParts()
        {
            float y = Height(1);
            dialogueParts.Add(Stage.Add(PrimitiveType.Cube, new Vector3(-1.2f, y + 0.35f, 0.2f), new Vector3(2f, 0.7f, 0.25f), paperColor));
            dialogueParts.Add(Stage.Add(PrimitiveType.Capsule, new Vector3(2.7f, y + 0.5f, 0.4f), new Vector3(0.55f, 0.5f, 0.55f), keyColor));
            dialogueParts.Add(Stage.Add(PrimitiveType.Sphere, new Vector3(2.7f, y + 1.15f, 0.4f), Vector3.one * 0.45f, paperColor));
        }

        private void AddRoom()
        {
            float y = Height(2);
            Stage.Add(PrimitiveType.Capsule, new Vector3(-1f, y + 0.45f, 0.3f), new Vector3(0.5f, 0.45f, 0.5f), keyColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(-1f, y + 1.05f, 0.3f), Vector3.one * 0.4f, paperColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(2.55f, y + 0.6f, 1f), new Vector3(1.1f, 1.3f, 0.1f), floorColor);
            door = Stage.Add(PrimitiveType.Cube, new Vector3(2.55f, y + 0.6f, 0.9f), new Vector3(0.9f, 1.2f, 0.12f), woodColor, "door");
        }
    }
}
