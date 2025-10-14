using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class ColorManager
    {
        private Random R;

        private const int FULL_RANDOM_COLOR_PROBABILITY = 10;

        public ColorManager(Random r)
        {
            R = r;
            ResolveColors();
        }

        private List<ColorDef> ColorDefs = new List<ColorDef>()
        {
            new ColorDef()
            {
                Id = ColorId.Red,
                Probability = 100,
                Shades = new List<Color>()
                {
                    Color.FromArgb(176,39,53),
                    Color.FromArgb(199,4,44),
                    Color.FromArgb(206,17,38),
                    Color.FromArgb(238,21,31),
                    Color.FromArgb(208,53,49),
                }
            },
            new ColorDef()
            {
                Id = ColorId.White,
                Probability = 90,
                Shades = new List<Color>()
                {
                    Color.FromArgb(255,255,255),
                }
            },
            new ColorDef()
            {
                Id = ColorId.Blue,
                Probability = 80,
                Shades = new List<Color>()
                {
                    Color.FromArgb(0,85,164),
                    Color.FromArgb(0,77,163),
                    Color.FromArgb(0,43,127),
                    Color.FromArgb(13,39,101),
                    Color.FromArgb(1,105,161),
                }
            },
            new ColorDef()
            {
                Id = ColorId.Green,
                Probability = 70,
                Shades = new List<Color>()
                {
                    Color.FromArgb(0,140,69),
                }
            },
            new ColorDef()
            {
                Id = ColorId.Yellow,
                Probability = 70,
                Shades = new List<Color>()
                {
                    Color.FromArgb(255,205,0),
                    Color.FromArgb(255,222,0),
                    Color.FromArgb(251,219,50),
                }
            },
            new ColorDef()
            {
                Id = ColorId.Black,
                Probability = 70,
                Shades = new List<Color>()
                {
                    Color.FromArgb(0,0,0),
                }
            },
            new ColorDef()
            {
                Id = ColorId.LightBlue,
                Probability = 25,
                Shades = new List<Color>()
                {
                    Color.FromArgb(117,170,219),
                }
            },

            new ColorDef()
            {
                Id = ColorId.Orange,
                Probability = 20,
                Shades = new List<Color>()
                {
                    Color.FromArgb(235,116,0),
                }
            },

            new ColorDef()
            {
                Id = ColorId.DarkRed,
                Probability = 18,
                Shades = new List<Color>()
                {
                    Color.FromArgb(104,1,1),
                }
            },

            new ColorDef()
            {
                Id = ColorId.JungleGreen,
                Probability = 16,
                Shades = new List<Color>()
                {
                    Color.FromArgb(0,83,78),
                }
            },

            new ColorDef()
            {
                Id = ColorId.NavyBlue,
                Probability = 16,
                Shades = new List<Color>()
                {
                    Color.FromArgb(6,0,106),
                }
            },

            new ColorDef()
            {
                Id = ColorId.Pink,
                Probability = 12,
                Shades = new List<Color>()
                {
                    Color.FromArgb(247,168,184),
                }
            },
        };
        private Dictionary<ColorId, Color> Colors;
        private Dictionary<Color, ColorId> ColorIdsByColor;
        private Dictionary<ColorId, int> ColorProbabilities;

        /// <summary>
        /// Resolves each ColorId to rbg values and creates the probability table. Should be called once at the start of each flag generation.
        /// </summary>
        private void ResolveColors()
        {
            Colors = new Dictionary<ColorId, Color>();
            ColorIdsByColor = new Dictionary<Color, ColorId>();
            ColorProbabilities = new Dictionary<ColorId, int>();

            foreach (ColorDef def in ColorDefs)
            {
                Color resolvedColor = def.Shades.RandomElement(R);
                Colors.Add(def.Id, resolvedColor);
                ColorIdsByColor.Add(resolvedColor, def.Id);
                ColorProbabilities.Add(def.Id, def.Probability);
            }

            // Full random color
            Color fullRandomColor = Color.FromArgb(R.Next(0, 256), R.Next(0, 256), R.Next(0, 256));
            Colors.Add(ColorId.FullRandom, fullRandomColor);
            ColorIdsByColor.Add(fullRandomColor, ColorId.FullRandom);
            ColorProbabilities.Add(ColorId.FullRandom, FULL_RANDOM_COLOR_PROBABILITY);
        }

        /// <summary>
        /// Returns any random color that is not forbidden, weighted by color probabilities.
        /// </summary>
        public Color GetRandomColor(List<Color> excludedColors = null)
        {
            if (excludedColors == null) excludedColors = new List<Color>();
            excludedColors = excludedColors.Where(x => !x.IsEmpty).ToList();
            List<ColorId> excludedIds = excludedColors.Select(c => ColorIdsByColor[c]).ToList();

            Dictionary<ColorId, int> colorCandidates = ColorProbabilities.Where(x => !excludedIds.Contains(x.Key)).ToDictionary(x => x.Key, y => y.Value);
            ColorId chosenId = colorCandidates.GetWeightedRandomElement(R);
            if (chosenId == ColorId.FullRandom) FlagGenerator.DebugMessage("USING FULL RANDOM COLOR");

            return Colors[chosenId];
        }
    }
}
