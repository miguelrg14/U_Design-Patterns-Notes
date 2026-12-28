using System.Collections.Generic;

namespace DesignPatterns.D31_Component
{
    /// <summary>Only a list of parts. It never asks which concrete parts it has.</summary>
    public sealed class Robot
    {
        private readonly List<IRobotPart> parts = new List<IRobotPart>();

        public void Add(IRobotPart part)
        {
            if (!parts.Contains(part)) parts.Add(part);
        }

        public void Remove(IRobotPart part) => parts.Remove(part);

        public IRobotPart PartFor(Zone zone) => parts.Find(part => part.Handles(zone));

        public bool Handles(Zone zone) => PartFor(zone) != null;
    }
}
