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

        private Dictionary<MainPatternId, int> MainPatterns = new Dictionary<MainPatternId, int>() // New patterns also need to be handled in GetMainPatternFromId()
        {
            { MainPatternId.Stripes, 100000 },
            { MainPatternId.CoaOnly, 55 },
            { MainPatternId.Diagonal, 15 },
            { MainPatternId.Cross, 70 },
            { MainPatternId.ScatteredStripesAndSymbols, 35 },
            { MainPatternId.Checkers, 40 },
            { MainPatternId.Rays, 35 }
        };

        public SvgDocument GenerateFlag()
        {
            SvgDocument SvgDoc = new SvgDocument()
            {
                Width = FLAG_WIDTH,
                Height = FLAG_HEIGHT
            };

            MainPatternId mainPatternId = MainPatterns.GetWeightedRandomElement(R);
            FlagMainPattern mainPattern = GetMainPatternFromId(mainPatternId);
            mainPattern.ApplyPattern(SvgDoc, R);

            return SvgDoc;
        }

        public SvgDocument GenerateFlag(int seed)
        {
            R = new Random(seed);
            return GenerateFlag();
        }

        private FlagMainPattern GetMainPatternFromId(MainPatternId id)
        {
            switch(id)
            {
                case MainPatternId.Checkers:
                    return new Pattern_Checkers();
                case MainPatternId.CoaOnly:
                    return new Pattern_CoaOnly();
                case MainPatternId.Cross:
                    return new Pattern_Cross();
                case MainPatternId.Diagonal:
                    return new Pattern_Diagonal();
                case MainPatternId.Rays:
                    return new Pattern_Rays();
                case MainPatternId.ScatteredStripesAndSymbols:
                    return new Pattern_ScatteredStripesAndSymbols();
                case MainPatternId.Stripes:
                    return new Pattern_Stripes();
                default:
                    throw new Exception("Unknown MainPatternId: " + id.ToString());
            }
        }
    }
}
