using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public abstract class CrossElement
    {
        protected Pattern_Cross Pattern;
        protected Flag Flag => Pattern.Flag;
        protected Random R => Flag.R;

        public CrossElement(Pattern_Cross pattern)
        {
            Pattern = pattern;
        }

        public abstract void DrawOuterLayer();
        public abstract void DrawInnerLayer();
    }
}
