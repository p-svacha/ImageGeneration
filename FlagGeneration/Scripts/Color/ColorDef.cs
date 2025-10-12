using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    /// <summary>
    /// The definition of a color that can appear in flags including all its shades.
    /// </summary>
    public class ColorDef
    {
        public ColorId Id;
        public int Probability;
        public List<Color> Shades;
    }
}
