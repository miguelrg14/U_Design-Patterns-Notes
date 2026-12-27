using System.Collections.Generic;

namespace DesignPatterns.D13_Composite
{
    /// <summary>Composite: holds soldiers and squads alike and passes every order down.</summary>
    public sealed class Squad : IArmyNode
    {
        private readonly List<IArmyNode> members = new List<IArmyNode>();

        public int Count
        {
            get
            {
                int count = 0;
                foreach (IArmyNode member in members) count += member.Count;
                return count;
            }
        }

        /// <summary>False, and nothing added, if the node would close a cycle.</summary>
        public bool Add(IArmyNode node)
        {
            if (node == this || node is Squad squad && squad.Contains(this)) return false;
            members.Add(node);
            return true;
        }

        public void Advance(float metres)
        {
            foreach (IArmyNode member in members) member.Advance(metres);
        }

        private bool Contains(IArmyNode node)
        {
            foreach (IArmyNode member in members)
                if (member == node || member is Squad squad && squad.Contains(node)) return true;
            return false;
        }
    }
}
