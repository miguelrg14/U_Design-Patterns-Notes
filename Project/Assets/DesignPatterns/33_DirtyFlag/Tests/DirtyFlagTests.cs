using System;
using System.Linq;
using NUnit.Framework;

namespace DesignPatterns.D33_DirtyFlag
{
    public class DirtyFlagTests
    {
        private static ICraneNode[] Build(bool flag)
        {
            var counter = new WorkCounter();
            var nodes = new ICraneNode[CraneLayout.Parts.Length];
            for (int i = 0; i < nodes.Length; i++)
            {
                (int parent, float x, float y, PartKind _) = CraneLayout.Parts[i];
                if (flag) nodes[i] = new CraneNode(parent < 0 ? null : (CraneNode)nodes[parent], x, y, counter);
                else nodes[i] = new NaiveNode(parent < 0 ? null : (NaiveNode)nodes[parent], x, y, counter);
            }
            ReadAll(nodes);
            return nodes;
        }

        private static void ReadAll(ICraneNode[] nodes)
        {
            foreach (ICraneNode node in nodes) _ = node.World;
        }

        private static int[] Counts(ICraneNode[] nodes) => nodes.Select(node => node.Recalculations).ToArray();

        private static void MoveFive(ICraneNode[] nodes)
        {
            nodes[CraneLayout.Base].Slide(1f, 1f);
            for (int i = CraneLayout.Mast; i <= CraneLayout.HighArm; i++) nodes[i].Turn(5f);
        }

        [Test]
        public void RandomChanges_GiveTheSamePoses()
        {
            ICraneNode[] naive = Build(false), flag = Build(true);
            var random = new Random(7);
            for (int step = 0; step < 200; step++)
            {
                int i = random.Next(naive.Length);
                float value = random.Next(-30, 30);
                foreach (ICraneNode[] nodes in new[] { naive, flag })
                    if (step % 3 == 0) nodes[i].Slide(value / 10f, 1f);
                    else nodes[i].Turn(value);

                // Reads in between, in any order, leave some branches clean and others dirty
                int read = random.Next(naive.Length);
                Assert.That(flag[read].World.X, Is.EqualTo(naive[read].World.X).Within(1e-4f));
                Assert.That(flag[read].World.Y, Is.EqualTo(naive[read].World.Y).Within(1e-4f));
            }
            for (int i = 0; i < naive.Length; i++)
            {
                Assert.That(flag[i].World.X, Is.EqualTo(naive[i].World.X).Within(1e-4f));
                Assert.That(flag[i].World.Y, Is.EqualTo(naive[i].World.Y).Within(1e-4f));
            }
        }

        [Test]
        public void Flag_RecalculatesOncePerReadPass_AndNothingOnASecondRead()
        {
            ICraneNode[] nodes = Build(true);
            int[] start = Counts(nodes);

            MoveFive(nodes);
            Assert.That(Counts(nodes), Is.EqualTo(start));
            ReadAll(nodes);
            ReadAll(nodes);

            Assert.That(Counts(nodes), Is.EqualTo(start.Select(count => count + 1)));
        }

        [Test]
        public void Naive_RepeatsTheSharedParts()
        {
            ICraneNode[] nodes = Build(false);
            int before = nodes[14].Recalculations;

            MoveFive(nodes);

            Assert.That(nodes[14].Recalculations - before, Is.EqualTo(5));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ChangeInOneBranch_LeavesTheSiblingAlone(bool flag)
        {
            ICraneNode[] nodes = Build(flag);
            int changed = nodes[10].Recalculations, sibling = nodes[12].Recalculations;

            nodes[9].Turn(10f);
            ReadAll(nodes);

            Assert.That(nodes[10].Recalculations, Is.EqualTo(changed + 1));
            Assert.That(nodes[12].Recalculations, Is.EqualTo(sibling));
        }
    }
}
