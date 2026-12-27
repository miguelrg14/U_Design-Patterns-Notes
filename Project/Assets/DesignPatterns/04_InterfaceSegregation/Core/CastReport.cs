using System.Collections.Generic;

namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>Which props a spell was called on, and how each call ended.</summary>
    public sealed class CastReport
    {
        private readonly List<object> affected = new List<object>();
        private readonly List<object> failed = new List<object>();

        public IReadOnlyList<object> Affected => affected;
        public IReadOnlyList<object> Failed => failed;
        public int Calls => affected.Count + failed.Count;

        internal void Succeeded(object prop) => affected.Add(prop);

        internal void Refused(object prop) => failed.Add(prop);
    }
}
