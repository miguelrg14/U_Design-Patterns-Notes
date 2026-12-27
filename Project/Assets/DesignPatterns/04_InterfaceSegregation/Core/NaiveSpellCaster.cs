using System;
using System.Collections.Generic;

namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>Cannot know what a prop supports, so it tries and catches.</summary>
    public sealed class NaiveSpellCaster
    {
        public CastReport OpenAll(IEnumerable<INaiveProp> props) => Cast(props, prop => prop.Open());

        public CastReport IgniteAll(IEnumerable<INaiveProp> props) => Cast(props, prop => prop.Ignite());

        public CastReport BreakAll(IEnumerable<INaiveProp> props) => Cast(props, prop => prop.Break());

        private static CastReport Cast(IEnumerable<INaiveProp> props, Action<INaiveProp> spell)
        {
            var report = new CastReport();
            foreach (INaiveProp prop in props)
            {
                try
                {
                    spell(prop);
                    report.Succeeded(prop);
                }
                catch (NotSupportedException)
                {
                    report.Refused(prop);
                }
            }
            return report;
        }
    }
}
