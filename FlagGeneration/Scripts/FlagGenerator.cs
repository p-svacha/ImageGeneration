using Svg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class FlagGenerator
    {
        public const int FLAG_WIDTH = 1200;
        public const int FLAG_HEIGHT = 800;

        static Random R = new Random();

        private Dictionary<FlagMainPattern, int> MainPatterns = new Dictionary<FlagMainPattern, int>()
        {
            { new Pattern_Stripes(), 9000 },
            { new Pattern_CoaOnly(), 60 },
            { new Pattern_Diagonal(), 15 },
            { new Pattern_Cross(), 75 },
            { new Pattern_ScatteredStripesAndSymbols(), 50 },
            { new Pattern_Checkers(), 40 },
            { new Pattern_Rays(), 40 }
        };

        public SvgDocument GenerateFlag()
        {
            SvgDocument SvgDoc = new SvgDocument()
            {
                Width = FLAG_WIDTH,
                Height = FLAG_HEIGHT
            };

            FlagMainPattern mainPattern = MainPatterns.GetWeightedRandomElement(R);
            mainPattern.ApplyPattern(SvgDoc, R);

            return SvgDoc;
        }

        public SvgDocument GenerateFlag(int seed)
        {
            R = new Random(seed);
            return GenerateFlag();
        }
    }
}
