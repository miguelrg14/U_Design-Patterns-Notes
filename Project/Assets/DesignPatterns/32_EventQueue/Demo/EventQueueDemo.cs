using UnityEngine;

namespace DesignPatterns.D32_EventQueue
{
    /// <summary>A chain of mines asks for sounds, played at once or through a queue.</summary>
    public sealed partial class EventQueueDemo : DemoBase
    {
        private const float FrameSeconds = 1.1f;
        private const int Capacity = 10, Columns = 10, LimitMilliseconds = 16;
        private const float MillisecondHeight = 0.05f;
        private const float QueueZ = -0.3f, ColumnZ = -4f;

        private static readonly string[] soundNames = { "blast", "glass", "siren" };
        private static readonly Color[] soundColors = { DemoUI.Hex(0xF08A3C), DemoUI.Hex(0x7FD6E8), DemoUI.Hex(0xD778D0) };
        private static readonly Color groundColor = DemoUI.Hex(0x343A34);
        private static readonly Color fieldColor = DemoUI.Hex(0x4A4638);
        private static readonly Color mineColor = DemoUI.Hex(0x6B7280);
        private static readonly Color scorchedColor = DemoUI.Hex(0x1C1A18);
        private static readonly Color darkColor = DemoUI.Hex(0x22252F);
        private static readonly Color slotColor = DemoUI.Hex(0x4A5270);
        private static readonly Color okColor = DemoUI.Hex(0x5CC27A);
        private static readonly Color overColor = DemoUI.Hex(0xE0533D);
        private static readonly Color lineColor = DemoUI.Hex(0xE6E9F0);

        private readonly Transform[] mines = new Transform[12];
        private readonly Transform[] speakers = new Transform[3];
        private readonly Transform[] boxes = new Transform[Capacity];
        private readonly Transform[] columns = new Transform[Columns];
        private readonly int[] costs = new int[Columns];
        private MineChain chain;
        private SoundCard card;
        private NaiveAudio naive;
        private AudioQueue queue;
        private Transform queueSign;
        private int budget, wave, nextMine, worstFrame, mostVoices;
        private float clock;
        private bool running, pumped;

        protected override void Build(DemoMode mode)
        {
            chain = new MineChain(32);
            card = new SoundCard();
            naive = mode == DemoMode.With ? null : new NaiveAudio(card);
            queue = mode == DemoMode.With ? new AudioQueue(card, Capacity) : null;
            budget = 8;
            wave = MineChain.Waves.Count;
            nextMine = 0;
            worstFrame = 0;
            mostVoices = 0;
            running = false;
            System.Array.Clear(costs, 0, Columns);

            BuildScene();
            ShowQueue();
            ShowColumns();
            ShowMetrics();
            Stage.Frame(new Vector3(0f, 0.3f, -0.2f), 9.8f, 40f);
        }

        protected override void Tick(float dt)
        {
            if (!running) return;
            clock += dt;
            // The pump runs in the middle of the frame, so that the posted boxes can be seen first
            if (!pumped && clock >= FrameSeconds * 0.5f) Pump();
            if (clock >= FrameSeconds) StartFrame();
        }

        protected override void DrawControls()
        {
            Button("Detonate", Detonate, wave >= MineChain.Waves.Count);
            if (Mode == DemoMode.With)
                Slider("Budget (simulated ms)", budget, 4f, 16f, value => budget = Mathf.RoundToInt(value / 4f) * 4);
        }

        protected override void Showcase()
        {
            budget = 4;
            Detonate();
        }

        private void Detonate()
        {
            wave = 0;
            nextMine = 0;
            foreach (Transform mine in mines) Stage.Tint(mine, mineColor);
            if (!running) StartFrame();
        }

        private void StartFrame()
        {
            bool explosions = wave < MineChain.Waves.Count;
            if (!explosions && (queue == null || queue.Count == 0))
            {
                running = false;
                return;
            }
            running = true;
            pumped = queue == null;
            clock = 0f;
            card.BeginFrame();
            System.Array.Copy(costs, 1, costs, 0, Columns - 1);
            costs[Columns - 1] = 0;

            if (explosions)
            {
                Flash(chain);
                int refused = queue?.Refused ?? 0;
                for (int i = 0; i < MineChain.Waves[wave]; i++) Explode(nextMine++);
                Log(MineChain.Waves[wave] + (MineChain.Waves[wave] == 1 ? " mine explodes" : " mines explode") + " in one frame");
                if (queue != null && queue.Refused > refused)
                    Log("Queue full: " + (queue.Refused - refused) + " refused", LogKind.Bad);
                wave++;
            }
            if (naive != null) ShowPlayed();
            ShowQueue();
            ShowColumns();
            ShowMetrics();
        }

        private void Explode(int index)
        {
            SoundRequest request = chain.Mines[index];
            Stage.Tint(mines[index], scorchedColor);
            Transform fire = Stage.Add(PrimitiveType.Sphere, mines[index].position + Vector3.up * 0.3f,
                Vector3.one * 0.6f, soundColors[(int)request.Sound]);
            Stage.Punch(fire);
            Stage.After(0.35f, () => Stage.Remove(fire));

            if (naive != null)
            {
                naive.Play(request);
                Flash(naive);
            }
            else
            {
                queue.Post(request);
                Flash(nameof(SoundRequest));
                Flash(queue);
            }
        }

        private void Pump()
        {
            pumped = true;
            queue.Pump(budget);
            if (card.Started.Count > 0) Flash(queue);
            ShowPlayed();
            ShowQueue();
            ShowColumns();
            ShowMetrics();
        }

        private void ShowPlayed()
        {
            if (card.Started.Count == 0) return;
            Flash(card);
            for (int i = 0; i < speakers.Length; i++)
            {
                int voices = card.Voices((Sound)i);
                Stage.SetLabel(speakers[i], voices > 1 ? soundNames[i] + " x" + voices + " loud!" : soundNames[i]);
                Stage.Tint(speakers[i], voices > 1 ? overColor : voices == 1 ? soundColors[i] : darkColor);
                if (voices == 0) continue;
                mostVoices = Mathf.Max(mostVoices, voices);
                Stage.Punch(speakers[i]);
                if (queue == null) continue;
                Transform note = Stage.Add(PrimitiveType.Sphere, Slot(0), Vector3.one * 0.3f, soundColors[i]);
                Stage.Move(note, speakers[i].position, 0.3f, () => Stage.Remove(note));
            }
            costs[Columns - 1] = card.FrameCost;
            worstFrame = Mathf.Max(worstFrame, card.FrameCost);
        }

        private static Vector3 Slot(int index) => new Vector3(-4.05f + index * 0.9f, 0.3f, QueueZ);

        private void ShowQueue()
        {
            int count = queue?.Count ?? 0;
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].gameObject.SetActive(i < count);
                if (i >= count) continue;
                SoundRequest request = queue.Waiting(i);
                float height = 0.2f + 0.4f * request.Volume;
                boxes[i].position = Slot(i) + Vector3.up * (height * 0.5f - 0.2f);
                boxes[i].localScale = new Vector3(0.65f, height, 0.65f);
                Stage.Tint(boxes[i], soundColors[(int)request.Sound]);
            }
            Stage.SetLabel(queueSign, queue == null ? "no queue"
                : queue.Refused > 0 ? "refused " + queue.Refused : "queue");
        }

        private void ShowColumns()
        {
            for (int i = 0; i < Columns; i++)
            {
                float height = Mathf.Max(0.03f, costs[i] * MillisecondHeight);
                columns[i].localScale = new Vector3(0.55f, height, 0.55f);
                columns[i].position = new Vector3(-4.05f + i * 0.9f, height * 0.5f, ColumnZ);
                Stage.Tint(columns[i], costs[i] > LimitMilliseconds ? overColor : okColor);
                Stage.SetLabel(columns[i], costs[i] > 0 ? costs[i] + " ms" : "");
            }
        }

        private void ShowMetrics()
        {
            Metric("worst frame (simulated)", worstFrame + " ms", worstFrame > LimitMilliseconds);
            Metric("voices at once", mostVoices.ToString(), mostVoices > 1);
            Metric("sounds waiting", (queue?.Count ?? 0).ToString());
        }

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(12f, 0.2f, 8.8f), groundColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(-2.7f, -0.08f, 2.3f), new Vector3(5.6f, 0.05f, 3.4f), fieldColor);
            for (int i = 0; i < mines.Length; i++)
            {
                var position = new Vector3(-4.8f + i % 4 * 1.4f + (i / 4 % 2) * 0.3f, 0.05f, 3.4f - i / 4 * 1.1f);
                mines[i] = Stage.Add(PrimitiveType.Sphere, position, new Vector3(0.6f, 0.35f, 0.6f), mineColor);
                Stage.Add(PrimitiveType.Sphere, position + Vector3.up * 0.2f, Vector3.one * 0.14f, overColor);
            }

            for (int i = 0; i < speakers.Length; i++)
            {
                var position = new Vector3(1.6f + i * 1.8f, 0.65f, 2.4f);
                speakers[i] = Stage.Add(PrimitiveType.Cube, position, new Vector3(1.1f, 1.4f, 0.8f), darkColor, soundNames[i]);
                Stage.Add(PrimitiveType.Sphere, position + new Vector3(0f, -0.15f, -0.45f), new Vector3(0.7f, 0.7f, 0.2f), slotColor);
            }

            for (int i = 0; i < Capacity; i++)
            {
                Stage.Add(PrimitiveType.Cube, Slot(i) + Vector3.down * 0.35f, new Vector3(0.8f, 0.1f, 0.8f), slotColor);
                boxes[i] = Stage.Add(PrimitiveType.Cube, Slot(i), Vector3.one * 0.65f, slotColor);
            }
            queueSign = Stage.Add(PrimitiveType.Cube, new Vector3(-5.2f, 0.1f, QueueZ), new Vector3(0.3f, 0.6f, 0.3f), slotColor);

            for (int i = 0; i < Columns; i++)
                columns[i] = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, okColor);
            float limit = LimitMilliseconds * MillisecondHeight;
            // Behind the columns, so that the tall ones visibly cross it
            Stage.Line(new Vector3(-4.6f, limit, ColumnZ + 0.35f), new Vector3(4.6f, limit, ColumnZ + 0.35f), lineColor, 0.05f);
            Stage.Add(PrimitiveType.Cube, new Vector3(-5.2f, limit * 0.5f, ColumnZ + 0.35f), new Vector3(0.12f, limit, 0.12f),
                lineColor, LimitMilliseconds + " ms line");
        }
    }
}
