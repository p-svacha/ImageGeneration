using Svg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public static class FlagGenerator
    {
        public const int FLAG_WIDTH = 1200;
        public const int FLAG_HEIGHT = 800;

        public static SvgDocument GenerateFlag(int seed)
        {
            SvgDocument SvgDoc = new SvgDocument()
            {
                Width = FLAG_WIDTH,
                Height = FLAG_HEIGHT
            };

            new Flag(seed, FLAG_WIDTH, FLAG_HEIGHT, SvgDoc);

            return SvgDoc;
        }
    }
}
