using Svg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    /// <summary>
    /// Object representing the flag during the generation process.
    /// <br/>Keeps track of useful information such as used colors.
    /// <br/>Provides useful functions to draw various elements on the flag.
    /// </summary>
    public abstract class Flag
    {
        protected SvgDocument Svg;
        protected Random R;

        public Flag(SvgDocument svg, Random r)
        {
            Svg = svg;
            R = r;
        }
    }
}
