using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static FlagGeneration.Pattern_Cross;

namespace FlagGeneration
{
    public class CrossLineAttributes
    {
        private Pattern_Cross Pattern;
        private Flag Flag => Pattern.Flag;
        private Random R => Flag.R;

        public CrossStyle Style;
        public Color Color1;
        public Color Color2;
        public Color Color3;
        public float ThicknessRelative; // Relative to area height
        public float Thickness; // Absolute value in px
        public float InnerThicknessRelative; // Relative from full width
        public float InnerThickness; // Absolute value in px
        public LineModifierType LineModifier;
        public int LineModifierRepeats;
        public float LineModifierSize; // Absolute value in px
        public bool Variant; // Some styles like WithInnerHalf have two variants

        public CrossLineAttributes(Pattern_Cross pattern)
        {
            Pattern = pattern;
        }

        #region Attributes

        /// <summary>
        /// Defines the colors of this cross according to its stlye and to the background color(s)
        /// </summary>
        public void DefineColors()
        {
            // Set up a mock list containing all used colors
            List<Color> usedColorsMock = new List<Color>() { Pattern.BackgroundColor };

            // Get all background colors (they are always forbidden for anything that touches background)
            List<Color> backgroundColors = new List<Color>() { Pattern.BackgroundColor };
            if (Pattern.HasTwoBackgroundColors)
            {
                backgroundColors.Add(Pattern.BackgroundColor2);
                usedColorsMock.Add(Pattern.BackgroundColor2);
            }

            // Set color1 (works the same for all styles)
            if (Color1.IsEmpty) Color1 = Flag.GetRandomColor(backgroundColors);
            usedColorsMock.Add(Color1);

            switch (Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.BasicHalf:
                    break;

                case CrossStyle.WithInner:
                case CrossStyle.WithInnerHalf:
                    // Color2 is inner cross color
                    Color2 = Flag.GetRandomColor(forbiddenColors: new List<Color>() { Color1 }, usedColors: usedColorsMock);
                    break;

                case CrossStyle.Parallel2:
                case CrossStyle.Parallel2Swap:
                    // Color2 must be completely unique
                    Color2 = Flag.GetRandomColor(usedColorsMock);
                    break;

                case CrossStyle.Parallel3:
                case CrossStyle.Parallel3Swap:
                    // Color2 is center line color, Color3 is outer color other side
                    Color3 = Flag.GetRandomColor(backgroundColors);
                    Color2 = Flag.GetRandomColor(forbiddenColors: new List<Color>() { Color1, Color3 }, usedColors: usedColorsMock);
                    break;

                default:
                    throw new Exception("CrossStyle " + Style.ToString() + " not handled.");
            }

        }
        public void CopyColorsFrom(CrossLineAttributes c)
        {
            Color1 = c.Color1;
            Color2 = c.Color2;
            Color3 = c.Color3;

            // Define new colors if there are some required ones missing
            bool hasMissingColors = false;
            if (Color2.IsEmpty && Style != CrossStyle.Basic) hasMissingColors = true;
            if (Color3.IsEmpty && (Style == CrossStyle.Parallel3)) hasMissingColors = true;

            if (hasMissingColors) DefineColors();
        }


        public void DefineWidths()
        {
            ThicknessRelative = R.Range(MIN_CROSS_WIDTH, MAX_CROSS_WIDTH);
            Thickness = ThicknessRelative * Pattern.AreaWidth;
            InnerThicknessRelative = R.Range(INNER_CROSS_MIN_WIDTH, INNER_CROSS_MAX_WIDTH);
            InnerThickness = Thickness * InnerThicknessRelative;
        }
        public void CopyWidthsFrom(CrossLineAttributes c)
        {
            ThicknessRelative = c.ThicknessRelative;
            Thickness = c.Thickness;
            InnerThicknessRelative = c.InnerThicknessRelative;
            InnerThickness = c.InnerThickness;
        }

        public void DefineLineModifiers()
        {
            LineModifier = Pattern.LineModifierChances.GetWeightedRandomElement(R);
            LineModifierRepeats = R.Range(MIN_MODIFY_REPEATS, MAX_MODIFY_REPEATS);
            LineModifierSize = R.Range(MIN_MODIFIER_SIZE, MAX_MODIFIER_SIZE);
        }
        public void CopyLineModifiersFrom(CrossLineAttributes c)
        {
            LineModifier = c.LineModifier;
            LineModifierRepeats = c.LineModifierRepeats;
            LineModifierSize = c.LineModifierSize;
        }

        public void ScaleThickness(float factor)
        {
            ThicknessRelative *= factor;
            Thickness *= factor;
            InnerThickness = Thickness * InnerThicknessRelative;
        }

        #endregion
    }
}
