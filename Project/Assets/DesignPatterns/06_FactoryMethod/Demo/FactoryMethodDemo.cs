using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D06_FactoryMethod
{
    /// <summary>Three camps send waves; a camp should never hold more than six creatures.</summary>
    public sealed partial class FactoryMethodDemo : DemoBase
    {
        private const int WaveSize = 5;
        private const float CampSpacing = 3.6f;

        private static readonly string[] campNames = { "Goblin camp", "Skeleton crypt", "Slime pit" };
        private static readonly Color[] campColors = { DemoUI.Hex(0x4C8C4A), DemoUI.Hex(0xC9BFA5), DemoUI.Hex(0x8A5CC2) };
        private static readonly Color padColor = DemoUI.Hex(0x333B4F);
        private static readonly Color selectedPadColor = DemoUI.Hex(0x56648A);
        private static readonly Color overCapColor = DemoUI.Hex(0xE0533D);

        private readonly Transform[] pads = new Transform[3];
        private readonly Transform[] signs = new Transform[3];
        private readonly List<Transform>[] bodies = { new List<Transform>(), new List<Transform>(), new List<Transform>() };
        private EnemyCamp[] camps;
        private NaiveSpawner spawner;
        private int selected;

        protected override void Build(DemoMode mode)
        {
            camps = mode == DemoMode.With ? new EnemyCamp[] { new GoblinCamp(), new SkeletonCrypt(), new SlimePit() } : null;
            spawner = mode == DemoMode.Without ? new NaiveSpawner() : null;

            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * CampSpacing;
                pads[i] = Stage.Add(PrimitiveType.Cube, new Vector3(x, -0.1f, 0f), new Vector3(3.1f, 0.2f, 3.8f), padColor);
                signs[i] = Stage.Add(PrimitiveType.Cube, new Vector3(x, 0.1f, -2.5f), new Vector3(1.8f, 0.2f, 0.3f), campColors[i]);
                bodies[i].Clear();
                ShowCount(i);
            }
            Select(selected);
            Stage.Frame(new Vector3(0f, 0f, -0.2f), 8f);
            ShowMetric();
        }

        protected override void DrawControls()
        {
            Choice("Camp", selected, campNames, Select);
            Button("Send wave of " + WaveSize, SendWave);
            Button("Clear camp", ClearCamp);
        }

        protected override void Showcase()
        {
            for (int i = 0; i < 3; i++)
            {
                Select(i);
                SendWave();
            }
            Select(1);
            Stage.After(1f, SendWave);
        }

        private void Select(int camp)
        {
            selected = camp;
            for (int i = 0; i < 3; i++) Stage.Tint(pads[i], i == camp ? selectedPadColor : padColor);
        }

        private void SendWave()
        {
            IReadOnlyList<Enemy> wave;
            if (Mode == DemoMode.With)
            {
                EnemyCamp camp = camps[selected];
                Flash(camp);
                wave = camp.SpawnWave(WaveSize);
            }
            else
            {
                Flash(spawner);
                wave = selected == 0 ? spawner.SpawnGoblins(WaveSize)
                    : selected == 1 ? spawner.SpawnSkeletons(WaveSize)
                    : spawner.SpawnSlimes(WaveSize);
            }

            if (wave.Count > 0) Flash(wave[0]);
            foreach (Enemy enemy in wave) AddBody(selected, enemy);
            ShowCount(selected);
            ShowMetric();

            int alive = Alive(selected).Count;
            if (wave.Count == 0) Log(campNames[selected] + ": full, nothing spawned", LogKind.Good);
            else if (alive > EnemyCamp.Cap) Log(campNames[selected] + ": " + alive + " alive, over the cap", LogKind.Bad);
            else Log(campNames[selected] + ": " + wave.Count + " spawned, " + alive + " alive");
        }

        private void ClearCamp()
        {
            if (Mode == DemoMode.With) camps[selected].Clear();
            else if (selected == 0) spawner.ClearGoblins();
            else if (selected == 1) spawner.ClearSkeletons();
            else spawner.ClearSlimes();

            foreach (Transform body in bodies[selected]) Stage.Remove(body);
            bodies[selected].Clear();
            ShowCount(selected);
            ShowMetric();
            Log(campNames[selected] + " cleared");
        }

        private IReadOnlyList<Enemy> Alive(int camp)
        {
            if (Mode == DemoMode.With) return camps[camp].Alive;
            return camp == 0 ? spawner.Goblins : camp == 1 ? spawner.Skeletons : spawner.Slimes;
        }

        private void AddBody(int camp, Enemy enemy)
        {
            bool overCap = bodies[camp].Count >= EnemyCamp.Cap;
            Color color = overCap ? overCapColor : campColors[camp];
            var ground = new Vector3((camp - 1) * CampSpacing + enemy.X, 0f, enemy.Z);

            PrimitiveType type = enemy is Goblin ? PrimitiveType.Capsule
                : enemy is Skeleton ? PrimitiveType.Cylinder
                : PrimitiveType.Sphere;
            Vector3 size = enemy is Goblin ? new Vector3(0.5f, 0.4f, 0.5f)
                : enemy is Skeleton ? new Vector3(0.35f, 0.45f, 0.35f)
                : new Vector3(0.65f, 0.45f, 0.65f);
            float height = enemy is Slime ? size.y * 0.5f : size.y;

            Transform body = Stage.Add(type, ground + Vector3.up * (height + 1.2f), size, color);
            Stage.Move(body, ground + Vector3.up * height, 0.35f);
            bodies[camp].Add(body);
        }

        private void ShowCount(int camp)
        {
            Stage.SetLabel(signs[camp], campNames[camp] + "  " + Alive(camp).Count + " / " + EnemyCamp.Cap);
        }

        private void ShowMetric()
        {
            int most = Mathf.Max(Alive(0).Count, Alive(1).Count, Alive(2).Count);
            Metric("alive / cap (fullest camp)", most + " / " + EnemyCamp.Cap, most > EnemyCamp.Cap);
        }
    }
}
