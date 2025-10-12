using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public enum CrossStyle
    {
        Basic,          // Cross is made out of a single color (england style)
        WithInner,      // Cross is made out of two colors, with an outer one and an inner one (norway style)
        Parallel2,      // Cross is made out of two parallel lines
        Parallel3,      // Cross is made out of three parallel lines (dominica style)
    }
}
