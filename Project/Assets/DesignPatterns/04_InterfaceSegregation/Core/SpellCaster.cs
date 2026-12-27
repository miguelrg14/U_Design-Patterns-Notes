using System;
using System.Collections.Generic;

namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>Asks each spell only of the props that offer it.</summary>
    public sealed class SpellCaster
    {
        public CastReport OpenAll(IEnumerable<object> props) => Cast<IOpenable>(props, prop => prop.Open());

        public CastReport IgniteAll(IEnumerable<object> props) => Cast<IIgnitable>(props, prop => prop.Ignite());

        public CastReport BreakAll(IEnumerable<object> props) => Cast<IBreakable>(props, prop => prop.Break());

        private static CastReport Cast<T>(IEnumerable<object> props, Action<T> spell)
        {
            var report = new CastReport();
            foreach (object prop in props)
            {
                if (!(prop is T target)) continue;
                spell(target);
                report.Succeeded(prop);
            }
            return report;
        }
    }
}
