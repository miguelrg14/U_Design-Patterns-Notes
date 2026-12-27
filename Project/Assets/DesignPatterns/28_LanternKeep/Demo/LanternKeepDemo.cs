using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>The tower defence: draws the game and turns clicks into calls on LanternGame.</summary>
    public sealed partial class LanternKeepDemo : DemoBase
    {
        private sealed class EnemyView
        {
            public Transform Body, BarBack, Bar;
            public readonly List<Transform> Parts = new List<Transform>();
            public readonly List<Vector3> Offsets = new List<Vector3>();
            public float Previous, Size;
            public Color Color;
        }

        private const float CellWidth = 1.2f, LaneDepth = 2f;

        private static readonly string[] targetingNames = { "Closest to lantern", "Lowest health" };

        private static readonly Color groundColor = DemoUI.Hex(0x1B2A24);
        private static readonly Color stoneColor = DemoUI.Hex(0x3A4256);
        private static readonly Color darkStoneColor = DemoUI.Hex(0x323A4C);
        private static readonly Color selectedColor = DemoUI.Hex(0x6F85B8);
        private static readonly Color wallColor = DemoUI.Hex(0x5B6275);
        private static readonly Color woodColor = DemoUI.Hex(0x6B4A33);
        private static readonly Color leafColor = DemoUI.Hex(0x2F5D44);
        private static readonly Color flameColor = DemoUI.Hex(0xFFD46B);
        private static readonly Color emberColor = DemoUI.Hex(0x7A3B22);
        private static readonly Color powerColor = DemoUI.Hex(0xF2A93B);
        private static readonly Color frostColor = DemoUI.Hex(0x8FD8F5);
        private static readonly Color closestColor = DemoUI.Hex(0xE8E3D3);
        private static readonly Color lowestColor = DemoUI.Hex(0xC77DFF);
        private static readonly Color runnerColor = DemoUI.Hex(0x9BCB4A);
        private static readonly Color shadeColor = DemoUI.Hex(0x7E62C9);
        private static readonly Color bruteColor = DemoUI.Hex(0xD0553F);
        private static readonly Color eyeColor = DemoUI.Hex(0x14161C);
        private static readonly Color boneColor = DemoUI.Hex(0xE5DCC3);

        private readonly Transform[,] cells = new Transform[Cell.Lanes, Cell.Columns];
        private readonly List<Transform> towerParts = new List<Transform>();
        private readonly Dictionary<Tower, Transform> orbs = new Dictionary<Tower, Transform>();
        private readonly Dictionary<Enemy, EnemyView> views = new Dictionary<Enemy, EnemyView>();
        private readonly List<Transform>[] queue = { new List<Transform>(), new List<Transform>(), new List<Transform>() };
        private readonly List<Transform> rangeDots = new List<Transform>();
        private LanternGame game;
        private Transform pool, flame, sign, banner;
        private Cell selected;
        private float accumulator;
        private int killed;
        private bool fast;

        protected override void Build(DemoMode mode)
        {
            game = new LanternGame();
            game.EnemySpawned += OnSpawned;
            game.EnemyDied += OnDied;
            game.EnemyArrived += OnArrived;
            game.ShotFired += OnShot;
            game.LightChanged += OnLight;
            game.PhaseChanged += OnPhase;

            // The stage was cleared: every reference to it is stale
            towerParts.Clear();
            orbs.Clear();
            views.Clear();
            rangeDots.Clear();
            foreach (List<Transform> lane in queue) lane.Clear();
            banner = null;
            selected = new Cell(1, 3);
            accumulator = 0f;
            killed = 0;

            BuildScenery();
            ShowQueue();
            ShowLantern();
            Select(selected);
            Stage.Frame(new Vector3(5.1f, 0f, 0f), 10.4f, 50f);
            ShowMetrics();
            Log("Click a cell, then Build");
        }

        protected override void Tick(float dt)
        {
            accumulator += fast ? dt * 2f : dt;
            // A long hitch must not turn into a burst of steps
            accumulator = Mathf.Min(accumulator, 0.25f);
            while (accumulator >= LanternGame.Step)
            {
                accumulator -= LanternGame.Step;
                Step();
            }
            foreach (KeyValuePair<Enemy, EnemyView> pair in views) Place(pair.Key, pair.Value);
        }

        protected override void DrawControls()
        {
            Tower tower = game.TowerAt(selected);
            IShot shot = tower?.Shot;
            int power = LanternGame.CostOf(UpgradeKind.Power, shot ?? new BasicShot());
            int frost = LanternGame.CostOf(UpgradeKind.Frost, shot ?? new BasicShot());

            Button("Build " + Tower.Cost, BuildHere, tower == null && game.Gold >= Tower.Cost);
            Button("Power " + power, () => UpgradeHere(UpgradeKind.Power), tower != null && game.Gold >= power);
            Button("Frost " + frost, () => UpgradeHere(UpgradeKind.Frost), tower != null && game.Gold >= frost);
            Button("Undo", Undo, game.UndoCount > 0);
            Choice("Aim", tower?.Targeting is LowestHealth ? 1 : 0, targetingNames, Aim);
            Button("Start wave " + Mathf.Min(game.Wave + 1, game.WaveCount), StartWave, game.Phase is BuildPhase);
            Button("Retry wave", Retry, game.Phase is LostPhase);
            Toggle("Fast", fast, value => fast = value);
        }

        protected override void OnGroundClick(Vector3 point)
        {
            var cell = new Cell(Mathf.RoundToInt(1f - point.z / LaneDepth), Mathf.FloorToInt(point.x / CellWidth));
            if (cell.OnBoard) Select(cell);
        }

        protected override void Showcase()
        {
            Select(new Cell(0, 5));
            BuildHere();
            UpgradeHere(UpgradeKind.Frost);
            Select(new Cell(2, 5));
            BuildHere();
            StartWave();
            // Skip the walk in, so that there is a fight to look at
            for (int i = 0; i < 70; i++) Step();
        }

        private void Step()
        {
            foreach (KeyValuePair<Enemy, EnemyView> pair in views) pair.Value.Previous = pair.Key.Position;
            game.Tick();
        }

        // ---- player actions ----

        private void Select(Cell cell)
        {
            Stage.Tint(cells[selected.Lane, selected.Column], CellColor(selected));
            Stage.SetLabel(cells[selected.Lane, selected.Column], "");
            selected = cell;
            Stage.Tint(cells[cell.Lane, cell.Column], selectedColor);
            ShowRange();
            ShowTowers();
        }

        private void BuildHere()
        {
            Flash(nameof(LanternGame));
            Flash(nameof(GamePhase));
            if (!game.Build(selected))
            {
                Refused("build");
                return;
            }
            Flash(nameof(BuildHistory));
            Flash(nameof(Tower));
            Log("BuildTower: " + Tower.Cost + " gold", LogKind.Good);
            Changed();
        }

        private void UpgradeHere(UpgradeKind upgrade)
        {
            Flash(nameof(LanternGame));
            Flash(nameof(GamePhase));
            if (!game.Upgrade(selected, upgrade))
            {
                Refused("upgrade");
                return;
            }
            Flash(nameof(BuildHistory));
            Flash(nameof(IShot));
            Log("Shot: " + game.TowerAt(selected).Shot.Layers, LogKind.Good);
            Changed();
        }

        private void Undo()
        {
            Flash(nameof(LanternGame));
            Flash(nameof(GamePhase));
            if (!game.Undo())
            {
                Refused("undo");
                return;
            }
            Flash(nameof(BuildHistory));
            Log("Undone, gold back");
            Changed();
        }

        private void Aim(int choice)
        {
            ITargeting targeting = choice == 1 ? (ITargeting)new LowestHealth() : new ClosestToLantern();
            Flash(nameof(LanternGame));
            if (!game.SetTargeting(selected, targeting))
            {
                Log("No tower on this cell", LogKind.Bad);
                return;
            }
            Flash(nameof(ITargeting));
            Log("Aim: " + targeting.GetType().Name);
            ShowTowers();
        }

        private void StartWave()
        {
            Flash(nameof(LanternGame));
            Flash(nameof(GamePhase));
            if (!game.StartWave())
            {
                Refused("start a wave");
                return;
            }
            Flash(nameof(WaveCheckpoint));
            ShowMetrics();
        }

        private void Retry()
        {
            Flash(nameof(LanternGame));
            Flash(nameof(GamePhase));
            if (!game.Retry())
            {
                Refused("retry");
                return;
            }
            Flash(nameof(WaveCheckpoint));
            foreach (EnemyView view in views.Values) RemoveView(view);
            views.Clear();
            Log("Checkpoint restored", LogKind.Good);
            Changed();
        }

        private void Refused(string action) =>
            Log(game.Phase.GetType().Name + " refused: " + action, LogKind.Bad);

        private void Changed()
        {
            ShowTowers();
            ShowMetrics();
            Tower tower = game.TowerAt(selected);
            if (tower != null) Stage.Punch(orbs[tower]);
        }

        // ---- events of the game ----

        private void OnPhase(GamePhase phase)
        {
            Flash(nameof(GamePhase));
            Log("PhaseChanged: " + phase.GetType().Name);
            if (banner != null) Stage.Remove(banner);
            banner = null;
            // Clearing is not enough on its own: retry comes back with the same wave
            if (phase is BuildPhase) ShowQueue();
            if (phase is WonPhase) ShowBanner("Victory! The lantern holds", flameColor);
            if (phase is LostPhase) ShowBanner("The light is out - Retry wave", bruteColor);
            ShowMetrics();
        }

        private void OnSpawned(Enemy enemy)
        {
            List<Transform> waiting = queue[enemy.Lane];
            if (waiting.Count > 0)
            {
                Stage.Remove(waiting[0]);
                waiting.RemoveAt(0);
            }

            var view = new EnemyView
            {
                Previous = enemy.Position,
                Size = SizeOf(enemy.Kind),
                Color = ColorOf(enemy.Kind)
            };
            float r = view.Size * 0.5f;
            view.Body = Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one * view.Size, view.Color);
            foreach (float side in new[] { -0.4f, 0.4f })
                AddPart(view, PrimitiveType.Sphere, new Vector3(-r * 0.75f, r * 0.45f, r * side - r * 0.25f), Vector3.one * view.Size * 0.2f, eyeColor);
            if (enemy.Kind == EnemyKind.Brute)
                foreach (float side in new[] { -0.7f, 0.7f })
                    AddPart(view, PrimitiveType.Capsule, new Vector3(0f, r, r * side), new Vector3(0.16f, 0.18f, 0.16f), boneColor);
            if (enemy.Kind == EnemyKind.Shade)
                AddPart(view, PrimitiveType.Capsule, new Vector3(r * 0.2f, r, 0f), new Vector3(0.22f, 0.22f, 0.22f), view.Color * 0.6f);
            view.BarBack = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(0.76f, 0.08f, 0.12f), eyeColor);
            view.Bar = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(0.72f, 0.1f, 0.14f), DemoUI.Accent);
            views[enemy] = view;
            Place(enemy, view);
            Stage.Punch(view.Body);
        }

        private void OnShot(Tower tower, Enemy target)
        {
            Flash(nameof(Tower));
            Flash(nameof(ITargeting));
            Flash(nameof(IShot));
            EnemyView view = views[target];
            Color color = tower.Shot.SlowSeconds > 0f ? frostColor : tower.Shot.PowerLayers > 0 ? powerColor : closestColor;
            float size = 0.18f + 0.07f * Mathf.Min(tower.Shot.PowerLayers, 3);
            Transform bolt = Stage.Add(PrimitiveType.Sphere, orbs[tower].position, Vector3.one * size, color);
            Stage.Move(bolt, view.Body.position, 0.12f, () => Stage.Remove(bolt));
        }

        private void OnDied(Enemy enemy)
        {
            killed++;
            Burst(views[enemy].Body.position, views[enemy].Color);
            RemoveView(views[enemy]);
            views.Remove(enemy);
            ShowMetrics();
        }

        private void OnArrived(Enemy enemy)
        {
            Burst(views[enemy].Body.position, flameColor);
            RemoveView(views[enemy]);
            views.Remove(enemy);
            Stage.Punch(flame);
            Log(enemy.Kind.Name + " reached the lantern: -" + enemy.Kind.LightCost, LogKind.Bad);
        }

        private void OnLight(int light)
        {
            ShowLantern();
            ShowMetrics();
        }

        // ---- drawing ----

        private static Vector3 Centre(Cell cell) =>
            new Vector3(cell.Position * CellWidth, 0f, (1 - cell.Lane) * LaneDepth);

        private static Color CellColor(Cell cell) => (cell.Lane + cell.Column) % 2 == 0 ? stoneColor : darkStoneColor;

        private static float SizeOf(EnemyKind kind) =>
            kind == EnemyKind.Runner ? 0.46f : kind == EnemyKind.Shade ? 0.62f : 0.86f;

        private static Color ColorOf(EnemyKind kind) =>
            kind == EnemyKind.Runner ? runnerColor : kind == EnemyKind.Shade ? shadeColor : bruteColor;

        private void BuildScenery()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(5f, -0.3f, 0f), new Vector3(50f, 0.2f, 40f), groundColor);
            for (int lane = 0; lane < Cell.Lanes; lane++)
            for (int column = 0; column < Cell.Columns; column++)
            {
                var cell = new Cell(lane, column);
                cells[lane, column] = Stage.Add(PrimitiveType.Cube, Centre(cell) + Vector3.down * 0.1f,
                    new Vector3(CellWidth - 0.07f, 0.2f, LaneDepth - 0.14f), CellColor(cell));
            }

            // Wall in front of the lantern and pillars where the enemies come in
            Stage.Add(PrimitiveType.Cube, new Vector3(-0.15f, 0.15f, 0f), new Vector3(0.2f, 0.5f, 6f), wallColor);
            for (int i = 0; i < 4; i++)
            {
                float z = -3f + i * 2f;
                Stage.Add(PrimitiveType.Cube, new Vector3(9.8f, 0.4f, z), new Vector3(0.3f, 1f, 0.3f), wallColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(9.8f, 1.05f, z), Vector3.one * 0.3f, emberColor);
            }
            sign = Stage.Add(PrimitiveType.Cube, new Vector3(10.9f, 0.4f, 3.5f), new Vector3(1.4f, 0.5f, 0.2f), woodColor);

            // Fixed seed: the same little forest every time
            var random = new System.Random(7);
            for (int i = 0; i < 46; i++)
            {
                float x = -3f + (i % 23) * 0.75f + (float)random.NextDouble() * 0.5f;
                float z = (i < 23 ? 1f : -1f) * (4.6f + (float)random.NextDouble() * (i < 23 ? 3.5f : 2.5f));
                float size = 0.7f + (float)random.NextDouble() * 0.6f;
                if (i % 5 == 0)
                {
                    Stage.Add(PrimitiveType.Sphere, new Vector3(x, 0f, z), new Vector3(size, size * 0.6f, size), wallColor * 0.7f);
                    continue;
                }
                Stage.Add(PrimitiveType.Cylinder, new Vector3(x, 0.2f, z), new Vector3(0.2f, 0.35f, 0.2f), woodColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(x, 0.7f, z), Vector3.one * size, leafColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(x, 0.7f + size * 0.45f, z), Vector3.one * size * 0.65f, leafColor * 1.15f);
            }

            // The lantern
            var foot = new Vector3(-1f, 0f, 0f);
            pool = Stage.Add(PrimitiveType.Cylinder, foot + Vector3.down * 0.17f, Vector3.one, emberColor);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 0.15f, new Vector3(0.9f, 0.15f, 0.9f), wallColor);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 0.7f, new Vector3(0.2f, 0.45f, 0.2f), woodColor);
            flame = Stage.Add(PrimitiveType.Sphere, foot + Vector3.up * 1.65f, Vector3.one, flameColor);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 2.4f, new Vector3(0.7f, 0.07f, 0.7f), woodColor);
        }

        private void ShowLantern()
        {
            float light = game.Light / (float)LanternGame.StartLight;
            flame.localScale = Vector3.one * (0.35f + 0.8f * light);
            Stage.Tint(flame, Color.Lerp(emberColor, flameColor, light));
            pool.localScale = new Vector3(1f + 2.6f * light, 0.05f, 1f + 2.6f * light);
            Stage.Tint(pool, Color.Lerp(groundColor, emberColor, 0.3f + 0.7f * light));
            Stage.SetLabel(flame, "Light " + game.Light);
        }

        /// <summary>The next wave waits behind the gate, lane by lane, so it can be planned for.</summary>
        private void ShowQueue()
        {
            foreach (List<Transform> lane in queue)
            {
                foreach (Transform item in lane) Stage.Remove(item);
                lane.Clear();
            }
            foreach ((EnemyKind kind, int lane) in game.NextWave)
            {
                int n = queue[lane].Count;
                float size = SizeOf(kind) * 0.55f;
                var position = new Vector3(10.3f + n / 2 * 0.42f, size * 0.5f - 0.2f, (1 - lane) * LaneDepth + (n % 2 == 0 ? 0.3f : -0.3f));
                queue[lane].Add(Stage.Add(PrimitiveType.Sphere, position, Vector3.one * size, ColorOf(kind)));
            }
            Stage.SetLabel(sign, "Wave " + (game.Wave + 1) + " of " + game.WaveCount);
        }

        private void ShowRange()
        {
            foreach (Transform dot in rangeDots) Stage.Remove(dot);
            rangeDots.Clear();
            Vector3 centre = Centre(selected);
            for (int i = 0; i < 72; i++)
            {
                // Reach counts one lane as one cell, so on the board the circle is an ellipse
                float angle = i * Mathf.PI / 36f;
                var point = new Vector3(centre.x + Mathf.Cos(angle) * Tower.Range * CellWidth, 0.04f,
                    centre.z + Mathf.Sin(angle) * Tower.Range * LaneDepth);
                if (point.x < 0f || point.x > Cell.Columns * CellWidth || Mathf.Abs(point.z) > 3f) continue;
                rangeDots.Add(Stage.Add(PrimitiveType.Cube, point, new Vector3(0.09f, 0.03f, 0.09f), DemoUI.Accent));
            }
        }

        private void ShowTowers()
        {
            foreach (Transform part in towerParts) Stage.Remove(part);
            towerParts.Clear();
            orbs.Clear();

            foreach (Tower tower in game.Towers)
            {
                Vector3 foot = Centre(tower.Cell);
                AddTowerPart(PrimitiveType.Cylinder, foot + Vector3.up * 0.1f, new Vector3(0.95f, 0.1f, 0.95f), wallColor);
                AddTowerPart(PrimitiveType.Cylinder, foot + Vector3.up * 0.55f, new Vector3(0.55f, 0.36f, 0.55f), woodColor);
                float y = 0.96f;
                AddTowerPart(PrimitiveType.Cylinder, foot + Vector3.up * y, new Vector3(0.8f, 0.05f, 0.8f), wallColor);

                // One ring per decorator, the innermost at the bottom
                string[] layers = tower.Shot.Layers.Split('(');
                for (int i = layers.Length - 2; i >= 0; i--)
                {
                    y += 0.14f;
                    AddTowerPart(PrimitiveType.Cylinder, foot + Vector3.up * y, new Vector3(0.7f, 0.055f, 0.7f),
                        layers[i] == "Power" ? powerColor : frostColor);
                }
                orbs[tower] = AddTowerPart(PrimitiveType.Sphere, foot + Vector3.up * (y + 0.3f), Vector3.one * 0.44f,
                    tower.Targeting is LowestHealth ? lowestColor : closestColor);
            }

            Tower chosen = game.TowerAt(selected);
            Transform slab = cells[selected.Lane, selected.Column];
            Stage.SetLabel(slab, chosen == null ? "Build here" : "");
            if (chosen != null)
                Stage.SetLabel(orbs[chosen], chosen.Shot.Damage + " dmg" + (chosen.Shot.SlowSeconds > 0f ? ", slows" : ""));
        }

        private Transform AddTowerPart(PrimitiveType type, Vector3 position, Vector3 size, Color color)
        {
            Transform part = Stage.Add(type, position, size, color);
            towerParts.Add(part);
            return part;
        }

        private void AddPart(EnemyView view, PrimitiveType type, Vector3 offset, Vector3 size, Color color)
        {
            view.Parts.Add(Stage.Add(type, Vector3.zero, size, color));
            view.Offsets.Add(offset);
        }

        private void Place(Enemy enemy, EnemyView view)
        {
            float cellsLeft = Mathf.Lerp(view.Previous, enemy.Position, accumulator / LanternGame.Step);
            var position = new Vector3(cellsLeft * CellWidth, view.Size * 0.5f + 0.05f, (1 - enemy.Lane) * LaneDepth);
            view.Body.position = position;
            for (int i = 0; i < view.Parts.Count; i++) view.Parts[i].position = position + view.Offsets[i];

            Stage.Tint(view.Body, enemy.Slowed ? Color.Lerp(view.Color, frostColor, 0.65f) : view.Color);

            float health = Mathf.Clamp01(enemy.Health / (float)enemy.Kind.Health);
            Vector3 above = position + Vector3.up * (view.Size * 0.5f + 0.3f);
            view.BarBack.position = above;
            view.Bar.position = above + new Vector3(-0.36f * (1f - health), 0.01f, -0.02f);
            view.Bar.localScale = new Vector3(0.72f * health, 0.1f, 0.14f);
        }

        private void RemoveView(EnemyView view)
        {
            Stage.Remove(view.Body);
            Stage.Remove(view.BarBack);
            Stage.Remove(view.Bar);
            foreach (Transform part in view.Parts) Stage.Remove(part);
        }

        private void Burst(Vector3 at, Color color)
        {
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                Transform spark = Stage.Add(PrimitiveType.Cube, at, Vector3.one * 0.16f, color);
                Stage.Move(spark, at + new Vector3(Mathf.Cos(angle), 0.7f, Mathf.Sin(angle)) * 0.7f, 0.35f, () => Stage.Remove(spark));
            }
        }

        private void ShowBanner(string text, Color color)
        {
            banner = Stage.Add(PrimitiveType.Cube, new Vector3(4.8f, 2.6f, 0f), new Vector3(4f, 0.25f, 0.25f), color, text);
            Stage.Punch(banner);
        }

        private void ShowMetrics()
        {
            Metric("Gold", game.Gold.ToString());
            Metric("Light", game.Light + " / " + LanternGame.StartLight, game.Light <= 3);
            Metric("Waves cleared", game.Wave + " / " + game.WaveCount);
            Metric("Towers", game.Towers.Count.ToString());
            Metric("Enemies stopped", killed.ToString());
            Metric("Undo steps", game.UndoCount.ToString());
        }
    }
}
