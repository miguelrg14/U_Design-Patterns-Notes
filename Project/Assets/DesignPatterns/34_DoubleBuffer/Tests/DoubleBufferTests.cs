using System;
using System.Linq;
using NUnit.Framework;

namespace DesignPatterns.D34_DoubleBuffer
{
    public class DoubleBufferTests
    {
        private const int Size = 17;
        private const int Middle = Size / 2;
        private const int Centre = Middle * Size + Middle;

        private static Cell[] All(IFireField field) => Enumerable.Range(0, Size * Size).Select(i => field[i]).ToArray();

        private static int Distance(int i) => Math.Abs(i % Size - Middle) + Math.Abs(i / Size - Middle);

        [Test]
        public void Buffered_FireIsADiamond_AndNoOldDataComesBack()
        {
            var field = new FireField(Size);
            field[Centre] = Cell.Burning;

            for (int step = 1; step <= 7; step++)
            {
                field.Step();
                for (int i = 0; i < Size * Size; i++)
                {
                    int distance = Distance(i);
                    Cell expected = distance < step ? Cell.Ash : distance == step ? Cell.Burning : Cell.Grass;
                    Assert.That(field[i], Is.EqualTo(expected), "step " + step + ", cell " + i);
                }
            }
        }

        [Test]
        public void Naive_ReachesTheEdgesInOneStep_OnlyOnOneSide()
        {
            var field = new NaiveFireField(Size);
            field[Centre] = Cell.Burning;

            field.Step();

            Assert.That(field[Middle * Size - 1], Is.EqualTo(Cell.Burning), "right edge, row above");
            Assert.That(field[(Size - 1) * Size + Middle - 1], Is.EqualTo(Cell.Burning), "bottom edge");
            Assert.That(field[Centre - 3], Is.EqualTo(Cell.Grass), "left");
        }

        [Test]
        public void Buffered_MirroredStart_GivesMirroredField()
        {
            // A result that depended on the scan order would not mirror
            FireField left = new FireField(Size), right = new FireField(Size);
            left[3 * Size + 2] = Cell.Burning;
            right[3 * Size + Size - 3] = Cell.Burning;

            for (int step = 0; step < 6; step++)
            {
                left.Step();
                right.Step();
            }

            for (int i = 0; i < Size * Size; i++)
                Assert.That(right[i], Is.EqualTo(left[i - i % Size + Size - 1 - i % Size]));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WaterWall_StopsTheFire(bool buffered)
        {
            IFireField field = buffered ? (IFireField)new FireField(Size) : new NaiveFireField(Size);
            for (int y = 0; y < Size; y++) field[y * Size + 10] = Cell.Water;
            field[Centre] = Cell.Burning;

            for (int step = 0; step < 40; step++) field.Step();

            Cell[] cells = All(field);
            Assert.That(cells.Where((_, i) => i % Size > 10), Is.All.EqualTo(Cell.Grass));
            Assert.That(cells, Has.None.EqualTo(Cell.Burning));
        }
    }
}
