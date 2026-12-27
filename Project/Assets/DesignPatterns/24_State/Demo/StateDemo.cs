using UnityEngine;

namespace DesignPatterns.D24_State
{
    /// <summary>A guard patrols, chases the thief, searches and goes back.</summary>
    public sealed partial class StateDemo : DemoBase
    {
        private const float VisionSize = 4f;

        private static readonly Vector3[] waypoints =
        {
            new Vector3(-4f, 0f, -2.5f), new Vector3(4f, 0f, -2.5f), new Vector3(4f, 0f, 2.5f), new Vector3(-4f, 0f, 2.5f)
        };
        private static readonly Vector3[] hideouts = { new Vector3(2f, 0f, 1.2f), new Vector3(-3f, 0f, 0.4f) };

        private static readonly Color floorColor = DemoUI.Hex(0x39405A);
        private static readonly Color wallColor = DemoUI.Hex(0x565D75);
        private static readonly Color postColor = DemoUI.Hex(0x9AA0AE);
        private static readonly Color skinColor = DemoUI.Hex(0xE8C39E);
        private static readonly Color patrolColor = DemoUI.Hex(0x4C8FD6);
        private static readonly Color chaseColor = DemoUI.Hex(0xE0533D);
        private static readonly Color searchColor = DemoUI.Hex(0xE0A458);
        private static readonly Color brokenColor = DemoUI.Hex(0xC04CD6);
        private static readonly Color thiefColor = DemoUI.Hex(0x2E2A3A);
        private static readonly Color hiddenColor = DemoUI.Hex(0x565066);
        private static readonly Color bushColor = DemoUI.Hex(0x3F7A4A);
        private static readonly Color visionColor = DemoUI.Hex(0x4A5578);
        private static readonly Color alertColor = DemoUI.Hex(0x7A4A55);

        private Guard guard;
        private NaiveGuard naive;
        private Transform body, head, hat, thiefBody, thiefHead, vision;
        private Transform patrolLine, chaseLine, searchLine;
        private Vector3 guardAt, thiefAt, lastSeen;
        private bool visible;
        private int waypoint, hideout, mask;
        private float impossible;

        protected override void Build(DemoMode mode)
        {
            guard = null;
            naive = null;
            if (mode == DemoMode.With)
            {
                guard = new Guard();
                guard.StateChanged += OnStateChanged;
            }
            else naive = new NaiveGuard();

            visible = false;
            waypoint = 1;
            hideout = hideouts.Length - 1;
            impossible = 0f;
            mask = 1;
            guardAt = waypoints[0];
            thiefAt = hideouts[0];
            lastSeen = thiefAt;

            BuildScene();
            Place();
            Stage.Frame(new Vector3(0f, 0f, 0f), 8.4f);
            ShowFlags();
        }

        protected override void Tick(float dt)
        {
            if (Mode == DemoMode.With)
            {
                guard.Tick(dt, visible);
                Walk(guard.Goal, guard.Speed, dt);
            }
            else
            {
                naive.Tick(dt, visible);
                // Every flag that is on runs its own movement
                if (naive.IsPatrolling) Walk(GuardGoal.Waypoint, 1.8f, dt);
                if (naive.IsSearching) Walk(GuardGoal.LastSeen, 2.2f, dt);
                if (naive.IsChasing) Walk(GuardGoal.Thief, 3.2f, dt);
                CheckFlags(dt);
            }
            Place();
        }

        protected override void DrawControls()
        {
            Toggle("Thief visible", visible, SetVisible);
            Button("Script: see, lose, see", Script);
        }

        protected override void Showcase() => Script();

        private void Script()
        {
            SetVisible(true);
            Stage.After(0.8f, () => SetVisible(false));
            Stage.After(1.6f, () => SetVisible(true));
        }

        private void SetVisible(bool value)
        {
            if (value == visible) return;
            visible = value;
            if (value)
            {
                // The thief shows up somewhere else every time
                hideout = (hideout + 1) % hideouts.Length;
                thiefAt = hideouts[hideout];
                Log("Thief in sight");
            }
            else
            {
                lastSeen = thiefAt;
                Log("Thief gone");
            }
            Stage.Tint(thiefBody, value ? thiefColor : hiddenColor);
            Stage.Tint(vision, value ? alertColor : visionColor);
            Stage.SetLabel(thiefHead, value ? "thief" : "thief (hidden)");
            Stage.Punch(thiefHead);
        }

        private void Walk(GuardGoal goal, float speed, float dt)
        {
            Vector3 target = goal == GuardGoal.Thief ? thiefAt : goal == GuardGoal.LastSeen ? lastSeen : waypoints[waypoint];
            float stop = goal == GuardGoal.Thief ? 1f : 0f;
            if (Vector3.Distance(guardAt, target) > stop)
                guardAt = Vector3.MoveTowards(guardAt, target, speed * dt);
            else if (goal == GuardGoal.Waypoint)
                waypoint = (waypoint + 1) % waypoints.Length;
        }

        private void OnStateChanged(GuardState state)
        {
            Flash(guard);
            Flash(state);
            Stage.Tint(body, state is Chasing ? chaseColor : state is Searching ? searchColor : patrolColor);
            Stage.SetLabel(head, "guard: " + state.GetType().Name);
            Stage.Punch(head);
            Log("Guard is now " + state.GetType().Name);
        }

        private void CheckFlags(float dt)
        {
            int flags = naive.ActiveFlags;
            if (flags != 1)
            {
                impossible += dt;
                ShowFlags();
            }
            int now = (naive.IsPatrolling ? 1 : 0) | (naive.IsChasing ? 2 : 0) | (naive.IsSearching ? 4 : 0);
            if (now == mask) return;
            mask = now;

            Flash(naive);
            string names = (naive.IsPatrolling ? " patrolling" : "") + (naive.IsChasing ? " chasing" : "")
                + (naive.IsSearching ? " searching" : "");
            Stage.Tint(body, flags != 1 ? brokenColor : naive.IsChasing ? chaseColor : naive.IsSearching ? searchColor : patrolColor);
            Stage.SetLabel(head, "guard:" + names);
            Log("Flags on:" + names, flags == 1 ? LogKind.Info : LogKind.Bad);
            ShowFlags();
        }

        private void ShowFlags()
        {
            int flags = Mode == DemoMode.With ? 1 : naive.ActiveFlags;
            Metric("active flags (1 ok)", flags.ToString(), flags != 1);
            Metric("impossible state", impossible.ToString("0.0") + " s", impossible > 0f);
        }

        private void Place()
        {
            body.position = guardAt + Vector3.up * 0.65f;
            head.position = guardAt + Vector3.up * 1.45f;
            hat.position = guardAt + Vector3.up * 1.75f;
            vision.position = guardAt + Vector3.up * 0.01f;
            float height = visible ? 0f : -0.3f;
            thiefBody.position = thiefAt + Vector3.up * (0.55f + height);
            thiefHead.position = thiefAt + Vector3.up * (1.25f + height);

            bool patrol = Mode == DemoMode.With ? guard.Goal == GuardGoal.Waypoint : naive.IsPatrolling;
            bool chase = Mode == DemoMode.With ? guard.Goal == GuardGoal.Thief : naive.IsChasing;
            bool search = Mode == DemoMode.With ? guard.Goal == GuardGoal.LastSeen : naive.IsSearching;
            Aim(patrolLine, patrol, waypoints[waypoint]);
            Aim(chaseLine, chase, thiefAt);
            Aim(searchLine, search, lastSeen);
        }

        private void Aim(Transform line, bool shown, Vector3 target)
        {
            Vector3 buried = Vector3.down * 3f;
            Vector3 lift = Vector3.up * 0.12f;
            Stage.Stretch(line, shown ? guardAt + lift : buried, shown ? target + lift : buried, 0.08f);
        }

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(11f, 0.2f, 8f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.5f, 4f), new Vector3(11f, 1.4f, 0.3f), wallColor);
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(side * 5.5f, 0.2f, 0f), new Vector3(0.3f, 0.8f, 8f), wallColor);
            vision = Stage.Add(PrimitiveType.Cylinder, Vector3.zero, new Vector3(VisionSize, 0.01f, VisionSize), visionColor);
            for (int i = 0; i < waypoints.Length; i++)
            {
                Stage.Add(PrimitiveType.Cylinder, waypoints[i] + Vector3.up * 0.25f, new Vector3(0.18f, 0.35f, 0.18f), postColor);
                Stage.Add(PrimitiveType.Sphere, waypoints[i] + Vector3.up * 0.7f, Vector3.one * 0.25f, searchColor);
            }
            foreach (Vector3 spot in hideouts)
                for (int i = -1; i <= 1; i++)
                    Stage.Add(PrimitiveType.Sphere, spot + new Vector3(i * 0.45f, 0.25f, 0.6f), Vector3.one * (i == 0 ? 0.85f : 0.65f), bushColor);

            patrolLine = Stage.Line(Vector3.zero, Vector3.one, patrolColor);
            chaseLine = Stage.Line(Vector3.zero, Vector3.one, chaseColor);
            searchLine = Stage.Line(Vector3.zero, Vector3.one, searchColor);

            body = Stage.Add(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.75f, 0.55f, 0.75f), patrolColor);
            head = Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.55f, skinColor, "guard");
            hat = Stage.Add(PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.65f, 0.07f, 0.65f), thiefColor);
            thiefBody = Stage.Add(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.6f, 0.45f, 0.6f), hiddenColor);
            thiefHead = Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.45f, skinColor, "thief (hidden)");
        }
    }
}
