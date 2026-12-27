using System.Collections.Generic;

namespace DesignPatterns.D25_Strategy
{
    /// <summary>Strategy: which of the creeps in range to shoot.</summary>
    public interface ITargeting
    {
        /// <summary>Null when the list is empty.</summary>
        Creep Pick(Tower tower, IReadOnlyList<Creep> inRange);
    }
}
