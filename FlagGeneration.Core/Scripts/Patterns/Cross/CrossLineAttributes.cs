using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Reflection;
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

        public CrossLineStyle Style;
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

        public bool HasLineSymbols; // If symbols should be drawn on the line
        public Symbol LineSymbol;
        public float LineSymbolSizeRel; // Relative to thickness
        public int LineSymbolsPerSide; // There is always 1 symbol in the center and this many symbols per line half from center to outside
        public Color SymbolColor1;
        public Color SymbolColor2;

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

            // Set color1 (works the same for all styles)
            if (Color1.IsEmpty) Color1 = Flag.GetRandomColor(Pattern.ActiveBackgroundColors);
            usedColorsMock.Add(Color1);

            switch (Style)
            {
                case CrossLineStyle.Basic:
                case CrossLineStyle.BasicHalf:
                    break;

                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    // Color2 is inner cross color
                    Color2 = Flag.GetRandomColor(forbiddenColors: new List<Color>() { Color1 }, usedColors: usedColorsMock);
                    break;

                case CrossLineStyle.Parallel2:
                case CrossLineStyle.Parallel2Swap:
                    // Color2 must be completely unique
                    Color2 = Flag.GetRandomColor(usedColorsMock);
                    break;

                case CrossLineStyle.Parallel3:
                case CrossLineStyle.Parallel3Swap:
                    // Color2 is center line color, Color3 is outer color other side
                    Color3 = Flag.GetRandomColor(Pattern.ActiveBackgroundColors);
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

            // Define new colors if necessary
            bool needToRedefineColors = false;
            if (Color2.IsEmpty && Style != CrossLineStyle.Basic && Style != CrossLineStyle.BasicHalf) needToRedefineColors = true; // Missing color2
            if (Color3.IsEmpty && (Style == CrossLineStyle.Parallel3 || Style == CrossLineStyle.Parallel3Swap)) needToRedefineColors = true; // Missing color3
            if ((Style == CrossLineStyle.Parallel2 || Style == CrossLineStyle.Parallel2Swap) && (Pattern.ActiveBackgroundColors.Contains(Color1) || Pattern.ActiveBackgroundColors.Contains(Color2))) needToRedefineColors = true; // Interfering with background
            if ((Style == CrossLineStyle.Parallel3 || Style == CrossLineStyle.Parallel3Swap) && (Pattern.ActiveBackgroundColors.Contains(Color1) || Pattern.ActiveBackgroundColors.Contains(Color3))) needToRedefineColors = true; // Interfering with background

            if (needToRedefineColors) DefineColors();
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

        public void SetLineSymbol(Symbol symbol, int numSymbols, float symbolSizeRel, Color symbolColor1, Color symbolColor2)
        {
            HasLineSymbols = true;
            LineSymbol = symbol;
            LineSymbolSizeRel = symbolSizeRel;
            LineSymbolsPerSide = numSymbols;
            SymbolColor1 = symbolColor1;
            SymbolColor2 = symbolColor2;
        }

        #endregion

        #region Getters

        public override string ToString()
        {
            return "Style: " + Style + ", Thickness: " + Thickness + ", Inner Thickness: " + InnerThickness + ", Color1: " + Color1 + ", Color2: " + Color2 + ", Color3: " + Color3 + ", LineModifier: " + LineModifier;
        }

        /// <summary>
        /// Returns all colors covered by the symbol line
        /// </summary>
        /// <returns></returns>
        public List<Color> GetSymbolLineBackgroundColors()
        {
            switch (Style)
            {
                case CrossLineStyle.Basic:
                case CrossLineStyle.BasicHalf:
                    return new List<Color>() { Color1 };

                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    return new List<Color>() { Color2 };

                case CrossLineStyle.Parallel2:
                case CrossLineStyle.Parallel2Swap:
                    return new List<Color>() { Color1, Color2 };

                case CrossLineStyle.Parallel3:
                case CrossLineStyle.Parallel3Swap:
                    return new List<Color>() { Color1, Color2, Color3 };

                default:
                    throw new Exception("CrossStyle " + Style + " not handled.");
            }
        }

        /// <summary>
        /// Returns the absolute size of the symbol on this line based on Thickness values, style and relative size;
        /// </summary>
        public float GetSymbolLineSize()
        {
            float size;

            switch (Style)
            {
                case CrossLineStyle.Basic:
                case CrossLineStyle.Parallel2:
                case CrossLineStyle.Parallel2Swap:
                case CrossLineStyle.Parallel3:
                case CrossLineStyle.Parallel3Swap:
                    size = LineSymbolSizeRel * Thickness;
                    break;

                case CrossLineStyle.WithInner:
                    size = LineSymbolSizeRel * InnerThickness;
                    break;

                default:
                    throw new Exception("CrossStyle " + Style + " not handled.");
            }

            return Math.Max(size, MIN_LINE_SYMBOL_SIZE_ABS * Flag.Height);
        }

        /// <summary>
        /// Returns if style, thicknesses and colors are the same of these attributes.
        /// </summary>
        public bool IsSynchronizedWith(CrossLineAttributes other)
        {
            if (Style != other.Style) return false;
            if (Thickness != other.Thickness) return false;
            if (InnerThickness != other.InnerThickness) return false;
            if (Color1 != other.Color1) return false;
            if (Color2 != other.Color2) return false;
            if (Color3 != other.Color3) return false;
            return true;
        }

        public bool HasParallelNonSwapStyle()
        {
            switch (Style)
            {
                case CrossLineStyle.Parallel2:
                case CrossLineStyle.Parallel3:
                    return true;

                case CrossLineStyle.Parallel2Swap:
                case CrossLineStyle.Parallel3Swap:
                case CrossLineStyle.Basic:
                case CrossLineStyle.BasicHalf:
                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    return false;

                default:
                    throw new Exception("CrossStyle " + Style + " not handled.");
            }
        }

        public bool HasParallelSwapStyle()
        {
            switch (Style)
            {
                case CrossLineStyle.Parallel2Swap:
                case CrossLineStyle.Parallel3Swap:
                    return true;

                case CrossLineStyle.Parallel2:
                case CrossLineStyle.Parallel3:
                case CrossLineStyle.Basic:
                case CrossLineStyle.BasicHalf:
                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    return false;

                default:
                    throw new Exception("CrossStyle " + Style + " not handled.");
            }
        }

        #endregion
    }
}
