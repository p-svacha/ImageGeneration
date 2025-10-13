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

        private static bool DEBUG;

        public static SvgDocument GenerateFlag(int seed, bool debug = false)
        {
            Console.WriteLine("Generating flag with seed " + seed);
            DEBUG = debug;

            SvgDocument SvgDoc = new SvgDocument()
            {
                Width = FLAG_WIDTH,
                Height = FLAG_HEIGHT
            };

            new Flag(seed, FLAG_WIDTH, FLAG_HEIGHT, SvgDoc);

            return SvgDoc;
        }

        public static void DebugMessage(string msg)
        {
            if (DEBUG) Console.WriteLine("## DEBUG: " + msg);
        }

        public static void DebugMessageWarn(string msg)
        {
            if (DEBUG) Console.WriteLine("!!! ## DEBUG WARNING: " + msg);
        }
    }
}
