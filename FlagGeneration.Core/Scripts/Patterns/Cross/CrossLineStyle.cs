using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public enum CrossLineStyle
    {
        Basic,          // Single line (Sweden)
        BasicHalf,          // Single line, but only 1 half is drawn
        WithInner,      // Two lines, a thicker outer one and a thinner inner one (Norway)
        WithInnerHalf,  // Two lines, a thicker outer one and a thinner inner one, but only 1 half of the inner is drawn (UnionJack)
        Parallel2,      // Two parallel lines next to each other
        Parallel2Swap,  // Two parallel lines next to each other that swap colors at center
        Parallel3,      // Three parallel lines next to each other (Dominica)
        Parallel3Swap,  // Three parallel lines next to each other that mirror colors at center
    }
}
