using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D13_Composite
{
    /// <summary>Orders given to a soldier, a squad or the whole army.</summary>
    public sealed partial class CompositeDemo : DemoBase
    {
        private const float Step = 1f;
        private const float LastStart = 1f;
        private const int MaxTeams = 2;

        private static readonly string[] nodeNames = { "army", "vanguard", "support", "medics", "soldier" };
        private static readonly Color vanguardColor = DemoUI.Hex(0x4C7FD0);
        private static readonly Color supportColor = DemoUI.Hex(0x4C9C6A);
        private static readonly Color medicColor = DemoUI.Hex(0xE6E9F0);
        private static readonly Color teamColor = DemoUI.Hex(0x9A6CD0);
        private static readonly Color leftBehindColor = DemoUI.Hex(0xE0533D);
        private static readonly Color lineColor = DemoUI.Hex(0x6B7490);

        /// <summary>The demo's own picture of the tree, the same in both modes: it says who should move.</summary>
        private sealed class Unit
        {
            public Squad Squad;
            public NaiveSquad Naive;
            public Transform Flag;
            public float Height;
            public Color Color;
            public readonly List<Soldier> Soldiers = new List<Soldier>();
            public readonly List<Unit> Units = new List<Unit>();
            public readonly List<Transform> Lines = new List<Transform>();
        }

        private readonly Dictionary<Soldier, Transform[]> bodies = new Dictionary<Soldier, Transform[]>();
        private readonly Dictionary<Soldier, Color> colors = new Dictionary<Soldier, Color>();
        private readonly List<Unit> units = new List<Unit>();
        private NaiveArmy naive;
        private Unit army, vanguard, support, medics, lastTeam;
        private int selected, teams;

        protected override void Build(DemoMode mode)
        {
            bodies.Clear();
            colors.Clear();
            units.Clear();
            teams = 0;
            naive = mode == DemoMode.Without ? new NaiveArmy() : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0.6f, -0.15f, -0.8f), new Vector3(10f, 0.3f, 7.6f), DemoUI.Hex(0x3B4A38));
            for (int i = 0; i < 4; i++)
                Stage.Add(PrimitiveType.Cube, new Vector3(0.6f, 0.01f, -1.5f + i), new Vector3(10f, 0.02f, 0.05f), DemoUI.Hex(0x56684F));

            army = AddUnit(null, "army", 3.2f, medicColor, DemoUI.Hex(0xE9D35B));
            vanguard = AddUnit(army, "vanguard", 2.1f, vanguardColor, vanguardColor);
            support = AddUnit(army, "support", 2.1f, supportColor, supportColor);
            medics = AddUnit(support, "medics", 1.6f, medicColor, medicColor);
            lastTeam = medics;
            for (int i = 0; i < 3; i++)
            {
                AddSoldier(vanguard, -3.6f + i * 0.8f, -1.5f);
                AddSoldier(support, -0.4f + i * 0.8f, -1.5f);
                AddSoldier(medics, 2.2f + i * 0.8f, -2.6f);
            }

            Stage.Frame(new Vector3(0.6f, 0.3f, -0.6f), 7.2f);
            Follow();
            Metric("moved / total", "- / " + Under(army).Count);
        }

        protected override void Tick(float dt) => Follow();

        protected override void DrawControls()
        {
            Choice("Order to", selected, nodeNames, value => selected = value);
            Button("Advance", Advance, CanAdvance());
            Button("Add nested team", AddTeam, teams < MaxTeams);
        }

        protected override void Showcase()
        {
            selected = 0;
            Advance();
            Stage.After(1f, Advance);
        }

        private bool CanAdvance()
        {
            foreach (Soldier soldier in bodies.Keys)
                if (soldier.Z > LastStart) return false;
            return true;
        }

        private void Advance()
        {
            if (!CanAdvance()) return;
            Unit unit = selected == 0 ? army : selected == 1 ? vanguard : selected == 2 ? support : selected == 3 ? medics : null;
            List<Soldier> expected = unit != null ? Under(unit) : new List<Soldier> { vanguard.Soldiers[0] };
            var before = new List<float>();
            foreach (Soldier soldier in expected) before.Add(soldier.Z);

            if (Mode == DemoMode.With)
            {
                IArmyNode node = unit != null ? unit.Squad : (IArmyNode)expected[0];
                if (node is Squad) Flash(node);
                Flash(expected[0]);
                node.Advance(Step);
            }
            else if (unit == null)
            {
                Flash(expected[0]);
                expected[0].Advance(Step);
            }
            else
            {
                Flash(naive);
                Flash(nameof(NaiveSquad));
                if (unit == army) naive.Advance(Step);
                else naive.AdvanceSquad(unit.Naive, Step);
            }

            int moved = 0;
            for (int i = 0; i < expected.Count; i++)
            {
                Soldier soldier = expected[i];
                bool went = soldier.Z != before[i];
                if (went) moved++;
                Transform[] body = bodies[soldier];
                Stage.Tint(body[0], went ? colors[soldier] : leftBehindColor);
                Stage.Move(body[0], new Vector3(soldier.X, 0.45f, soldier.Z), 0.6f);
                Stage.Move(body[1], new Vector3(soldier.X, 1.02f, soldier.Z), 0.6f);
            }

            Metric("moved / total", moved + " / " + expected.Count, moved < expected.Count);
            Log(nodeNames[selected] + ": " + moved + " of " + expected.Count + " advanced",
                moved < expected.Count ? LogKind.Bad : LogKind.Good);
        }

        private void AddTeam()
        {
            if (teams >= MaxTeams) return;
            float x = teams == 0 ? 0.8f : -1.4f;
            teams++;
            Unit team = AddUnit(lastTeam, "team " + teams, 1.2f, teamColor, teamColor);
            // Level with the medics, wherever they have marched to
            float z = medics.Soldiers[0].Z - 0.8f;
            AddSoldier(team, x, z);
            AddSoldier(team, x + 0.8f, z);
            lastTeam = team;
            Follow();
            Log("team " + teams + " joined inside " + (teams == 1 ? "medics" : "team 1"));
        }

        private Unit AddUnit(Unit parent, string name, float height, Color soldierColor, Color flagColor)
        {
            var unit = new Unit { Height = height, Color = soldierColor };
            unit.Flag = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(0.45f, 0.25f, 0.1f), flagColor, name);
            if (Mode == DemoMode.With)
            {
                unit.Squad = new Squad();
                parent?.Squad.Add(unit.Squad);
            }
            else if (parent != null)
            {
                unit.Naive = new NaiveSquad();
                if (parent == army) naive.Squads.Add(unit.Naive);
                else parent.Naive.Squads.Add(unit.Naive);
            }
            if (parent != null)
            {
                parent.Units.Add(unit);
                parent.Lines.Add(Stage.Line(Vector3.zero, Vector3.up, lineColor));
            }
            units.Add(unit);
            return unit;
        }

        private void AddSoldier(Unit unit, float x, float z)
        {
            var soldier = new Soldier(x, z);
            if (Mode == DemoMode.With) unit.Squad.Add(soldier);
            else unit.Naive.Soldiers.Add(soldier);
            unit.Soldiers.Add(soldier);
            unit.Lines.Add(Stage.Line(Vector3.zero, Vector3.up, lineColor, 0.03f));
            colors[soldier] = unit.Color;
            bodies[soldier] = new[]
            {
                Stage.Add(PrimitiveType.Capsule, new Vector3(x, 0.45f, z), new Vector3(0.45f, 0.45f, 0.45f), unit.Color),
                Stage.Add(PrimitiveType.Sphere, new Vector3(x, 1.02f, z), new Vector3(0.32f, 0.32f, 0.32f), DemoUI.Hex(0xF0C9A0))
            };
        }

        private static List<Soldier> Under(Unit unit)
        {
            var all = new List<Soldier>(unit.Soldiers);
            foreach (Unit child in unit.Units) all.AddRange(Under(child));
            return all;
        }

        // Flags hang over their soldiers and the lines follow while they march
        private void Follow()
        {
            foreach (Unit unit in units)
            {
                List<Soldier> all = Under(unit);
                if (all.Count == 0) continue;
                Vector3 centre = Vector3.zero;
                // The army flag sits over its squads, not over the deepest block
                List<Soldier> anchor = unit.Soldiers.Count > 0 ? unit.Soldiers : all;
                foreach (Soldier soldier in anchor) centre += bodies[soldier][0].position;
                centre /= anchor.Count;
                unit.Flag.position = new Vector3(centre.x, unit.Height, centre.z);
            }

            foreach (Unit unit in units)
            {
                // Lines are interchangeable: there is one per member, whatever its order
                int line = 0;
                foreach (Unit child in unit.Units)
                    Stage.Stretch(unit.Lines[line++], unit.Flag.position, child.Flag.position, 0.05f);
                foreach (Soldier soldier in unit.Soldiers)
                    Stage.Stretch(unit.Lines[line++], unit.Flag.position, bodies[soldier][1].position, 0.03f);
            }
        }
    }
}
