namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>The rule shared by both fields: only where they read and write differs.</summary>
    public static class FireRules
    {
        public static Cell Next(Cell[] read, int size, int index)
        {
            Cell cell = read[index];
            if (cell == Cell.Burning) return Cell.Ash;
            if (cell != Cell.Grass) return cell;

            int x = index % size, y = index / size;
            bool lit = x > 0 && read[index - 1] == Cell.Burning
                || x < size - 1 && read[index + 1] == Cell.Burning
                || y > 0 && read[index - size] == Cell.Burning
                || y < size - 1 && read[index + size] == Cell.Burning;
            return lit ? Cell.Burning : Cell.Grass;
        }
    }
}
