using System.Collections.Generic;

namespace DesignPatterns.D20_Iterator
{
    /// <summary>The map remembers where "the" explorer is, as if there could only be one.</summary>
    public sealed class NaiveDungeonMap
    {
        private readonly List<Room> order;
        private int cursor;

        public NaiveDungeonMap(DungeonMap map) => order = new List<Room>(map.NearestFirst());

        /// <summary>Null when the walk is over.</summary>
        public Room Next() => cursor < order.Count ? order[cursor++] : null;
    }
}
