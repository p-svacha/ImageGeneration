using Svg;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class Pattern_Cross : FlagMainPattern
    {
        public const float MIN_CROSS_WIDTH = 0.05f; // relative to area width
        public const float MAX_CROSS_WIDTH = 0.27f; // relative to area width

        private const float SYNCHRONIZE_CROSS_STYLES_CHANCE = 0.8f; // Chance that diagonal cross style is same as straight cross style
        private const float SYNCHRONIZE_CROSS_COLORS_CHANCE = 0.8f; // Chance that diagonal cross colors are same as straight cross colors
        private const float SYNCHRONIZE_CROSS_WIDTHS_CHANCE = 0.8f; // Chance that diagonal cross widths are same as straight cross colors
        private const float SYNCHRONIZE_CROSS_LINE_MOD_CHANCE = 0.8f; // Chance that diagonal cross line modifiers are same as straight cross colors

        private const float TWO_BG_COLORS_CHANCE = 0.25f;
        private const float TWO_BG_COLORS_CHANCE_SIMPLE_VERSION = 0.08f;

        public const float INNER_CROSS_MIN_WIDTH = 0.3f; // relative from outer width
        public const float INNER_CROSS_MAX_WIDTH = 0.8f; // relative from outer width

        private const float CENTER_CIRCLE_CHANCE = 0.30f;
        private const float CENTER_CIRCLE_CHANCE_PARALLEL = 0.60f; // Chance for a center circle with any parallelXS lines
        private const float CENTER_CIRCLE_CHANCE_PARALLEL_SWAP = 0.90f; // Chance for a center circle with any parallelXSwap lines
        private const float INNER_CENTER_CIRCLE_CHANCE = 0.35f;
        private const float CENTER_CIRCLE_CHANCE_SIMPLE_VERSION = 0.09f;
        private const float CENTER_CIRCLE_MIN_RADIUS = 0.1f; // % of area width
        private const float CENTER_CIRCLE_MAX_RADIUS = 0.3f; // % of area width
        private const float CENTER_CIRCLE_BEHIND_LINES_CHANCE = 0.03f; // Chance that the center circle appears behind at least any 1 cross line.

        private const float CENTER_CIRCLE_COA_CHANCE = 0.6f;

        public const float NORDIC_SHIFT_FACTOR = 0.35f; // relative to width how much on the left it is (0 = full left)

        private const float CORNER_SYMBOL_CHANCE = 0.2f; // Chance that symbols are drawn on the background between the lines

        private const float LINE_SYMBOL_CHANCE = 0.3f; // Chance that symbols are drawn on the lines (if supported)
        private const float LINE_SYMBOL_CHANCE_SIMPLE_VERSION = 0.08f; // Chance that symbols are drawn on the lines (if supported)
        private const float MIN_LINE_SYMBOL_SIZE = 0.3f; // Relative to line thickness
        public const float MIN_LINE_SYMBOL_SIZE_ABS = 0.025f; // Relative to flag height
        private const float MAX_LINE_SYMBOL_SIZE = 0.9f; // Relative to line thickness
        private const float ALL_LINES_SYMBOL_CHANCE = 0.3f; // If style, width and colors of straight and diagonal are synchronized, this is the chance that they all have symbols

        public const int MIN_MODIFY_REPEATS = 2;
        public const int MAX_MODIFY_REPEATS = 16;
        public const float MIN_MODIFIER_SIZE = 8;
        public const float MAX_MODIFIER_SIZE = 35;

        private const float COA_MIN_SIZE = 0.5f; // relative to middle circle diameter
        private const float COA_MAX_SIZE = 0.85f; // relative to middle circle diameter

        private Dictionary<CrossLayout, int> Layouts = new Dictionary<CrossLayout, int>()
        {
            {CrossLayout.Nordic, 120 },
            {CrossLayout.England, 110 },
            {CrossLayout.Scotland, 110 },
            {CrossLayout.ScotlandPlusHorizontal, 30 },
            {CrossLayout.ScotlandPlusVertical, 30 },
            {CrossLayout.HorizontalStripe, 50 },
            {CrossLayout.VerticalStripe, 20 },
            {CrossLayout.DiagonalStripeNWSE, 30 },
            {CrossLayout.DiagonalStripeNESW, 30 },
            {CrossLayout.UnionJack, 100 },
        };

        public Dictionary<CrossLineStyle, int> CrossStyles = new Dictionary<CrossLineStyle, int>()
        {
            {CrossLineStyle.Basic, 60 },
            {CrossLineStyle.BasicHalf, 10 },
            {CrossLineStyle.WithInner, 50 },
            {CrossLineStyle.WithInnerHalf, 15 },
            {CrossLineStyle.Parallel2, 12 },
            {CrossLineStyle.Parallel2Swap, 5 },
            {CrossLineStyle.Parallel3, 12 },
            {CrossLineStyle.Parallel3Swap, 5 },
        };

        public enum LayerLayout
        {
            AllSame,            // Straight and diagonal cross merge at center
            StraightInFront,    // Straight cross is drawn fully over diagonal cross
            DiagonalInFront,    // Diagonal cross is drawn fully over straight cross
        }
        private Dictionary<LayerLayout, int> LayerLayouts = new Dictionary<LayerLayout, int>()
        {
            { LayerLayout.AllSame, 60 },
            { LayerLayout.StraightInFront, 20 },
            { LayerLayout.DiagonalInFront, 20 },
        };

        public Dictionary<LineModifierType, int> LineModifierChances = new Dictionary<LineModifierType, int>()
        {
            { LineModifierType.None, 90 },
            { LineModifierType.Rectangles, 5 },
            { LineModifierType.Hook, 4 },
            { LineModifierType.Spikes, 3 },
        };

        private Dictionary<int, int> NumLineSymbolsPerLineChances = new Dictionary<int, int>()
        {
            { 2, 40 },
            { 3, 70 },
            { 4, 30 },
            { 5, 90 },
            { 7, 110 },
            { 9, 90 },
            { 11, 70 },
            { 13, 20 },
        };

        // Elements
        public VerticalLine VerticalLine;
        public HorizontalLine HorizontalLine;
        public DiagonalLine_NE_SW DiagLine_NESW;
        public DiagonalLine_NW_SE DiagLine_NWSE;
        public CenterElement CenterElement;

        // Active values
        private bool IsSimpleVersion;

        public CrossLayout ChosenCrossLayout;
        public LayerLayout ChosenLayerLayout;

        private CrossLineAttributes StraightCrossAttributes;
        private CrossLineAttributes DiagonalCrossAttributes;

        public float GreaterCrossThickness;
        public float GreaterCrossInnerThickness;

        private bool BackgroundColorIsForced;
        public bool HasTwoBackgroundColors;
        public Color BackgroundColor;
        public Color BackgroundColor2;
        public List<Color> ActiveBackgroundColors;

        public Vector2 CrossCenter;
        public bool HasCenterCircle;
        public bool HasInnerCenterCircle;
        public Color CenterCircleColor;
        public Color InnerCenterCircleColor;
        public bool HasCenterCircleCoa;
        public float CenterCircleRadius;
        public float CenterCircleDiameter => CenterCircleRadius * 2;

        public bool HasLineSymbols;

        public Pattern_Cross(Flag flag) : base(flag) { }

        public void SetAsSimpleVersion(Color forcedBackgroundColor)
        {
            IsSimpleVersion = true;
            BackgroundColor = forcedBackgroundColor;
            BackgroundColorIsForced = true;
        }

        protected override void DoApply()
        {
            // Background
            HasTwoBackgroundColors = R.NextDouble() < (IsSimpleVersion ? TWO_BG_COLORS_CHANCE_SIMPLE_VERSION : TWO_BG_COLORS_CHANCE);
            if (!BackgroundColorIsForced) BackgroundColor = Flag.GetRandomColor();
            ActiveBackgroundColors = new List<Color>() { BackgroundColor };

            if (HasTwoBackgroundColors)
            {
                BackgroundColor2 = Flag.GetRandomColor(BackgroundColor);
                ActiveBackgroundColors.Add(BackgroundColor2);
            }

            Flag.DrawRectangle(0f, 0f, AreaWidth, AreaHeight, BackgroundColor);

            // Layout
            Dictionary<CrossLayout, int> simpleVersionLayouts = new Dictionary<CrossLayout, int>(Layouts);
            simpleVersionLayouts[CrossLayout.Nordic] /= 10;
            ChosenCrossLayout = IsSimpleVersion ? simpleVersionLayouts.GetWeightedRandomElement(R) : Layouts.GetWeightedRandomElement(R);
            ChosenLayerLayout = LayerLayouts.GetWeightedRandomElement(R);

            // Define cross center
            CrossCenter = AreaCenter;
            if (ChosenCrossLayout == CrossLayout.Nordic) CrossCenter = new Vector2(AreaWidth * NORDIC_SHIFT_FACTOR, AreaCenter.Y);

            FlagGenerator.DebugMessage("Chosen Cross Layout: " + ChosenCrossLayout.ToString() + ", Chosen Layer Layout: " + ChosenLayerLayout.ToString());

            // Cross line styles
            StraightCrossAttributes = new CrossLineAttributes(this);
            DiagonalCrossAttributes = new CrossLineAttributes(this);

            Dictionary<CrossLineStyle, int> crossStylesSimple = new Dictionary<CrossLineStyle, int>(CrossStyles);
            crossStylesSimple[CrossLineStyle.Basic] = 200;

            StraightCrossAttributes.Style = IsSimpleVersion ? crossStylesSimple.GetWeightedRandomElement(R) : CrossStyles.GetWeightedRandomElement(R);
            if (R.Check(SYNCHRONIZE_CROSS_STYLES_CHANCE)) DiagonalCrossAttributes.Style = StraightCrossAttributes.Style;
            else DiagonalCrossAttributes.Style = IsSimpleVersion ? crossStylesSimple.GetWeightedRandomElement(R) : CrossStyles.GetWeightedRandomElement(R);

            StraightCrossAttributes.DefineColors();
            if (R.Check(SYNCHRONIZE_CROSS_COLORS_CHANCE)) DiagonalCrossAttributes.CopyColorsFrom(StraightCrossAttributes);
            else DiagonalCrossAttributes.DefineColors();

            StraightCrossAttributes.DefineWidths();
            if (R.Check(SYNCHRONIZE_CROSS_WIDTHS_CHANCE)) DiagonalCrossAttributes.CopyWidthsFrom(StraightCrossAttributes);
            else DiagonalCrossAttributes.DefineWidths();
            GreaterCrossThickness = Math.Max(StraightCrossAttributes.Thickness, DiagonalCrossAttributes.Thickness);
            GreaterCrossInnerThickness = Math.Max(StraightCrossAttributes.InnerThickness, DiagonalCrossAttributes.InnerThickness);

            StraightCrossAttributes.DefineLineModifiers();
            if (R.Check(SYNCHRONIZE_CROSS_LINE_MOD_CHANCE)) DiagonalCrossAttributes.CopyLineModifiersFrom(StraightCrossAttributes);
            else DiagonalCrossAttributes.DefineLineModifiers();

            bool styleVariant = R.Bool();
            StraightCrossAttributes.Variant = styleVariant;
            DiagonalCrossAttributes.Variant = styleVariant;

            if (ChosenCrossLayout == CrossLayout.UnionJack && StraightCrossAttributes.Style == CrossLineStyle.WithInner && DiagonalCrossAttributes.Style == CrossLineStyle.WithInner)
            {
                if (R.Check(0.5f)) DiagonalCrossAttributes.Style = CrossLineStyle.WithInnerHalf; // Manual chance enforcement for classic union jack
            }

            // Center style
            float centerCircleChance = CENTER_CIRCLE_CHANCE;
            if (IsSimpleVersion) centerCircleChance = CENTER_CIRCLE_CHANCE_SIMPLE_VERSION;
            if (HasParellelNonSwapLines()) centerCircleChance = CENTER_CIRCLE_CHANCE_PARALLEL;
            if (HasParellelSwapLines()) centerCircleChance = CENTER_CIRCLE_CHANCE_PARALLEL_SWAP;
            HasCenterCircle = R.Check(centerCircleChance);
            HasCenterCircleCoa = HasCenterCircle && R.NextDouble() < CENTER_CIRCLE_COA_CHANCE;
            if (HasCenterCircle)
            {
                HasInnerCenterCircle = R.Check(INNER_CENTER_CIRCLE_CHANCE);
                float minRadius = Math.Max(CENTER_CIRCLE_MIN_RADIUS * AreaWidth, Math.Max(StraightCrossAttributes.Thickness, DiagonalCrossAttributes.Thickness));
                CenterCircleRadius = R.Range(minRadius, CENTER_CIRCLE_MAX_RADIUS * AreaWidth);
            }

            // Line symbols (only possible if no center circle and non-nordic layout)
            HasLineSymbols = (!HasCenterCircle && ChosenCrossLayout != CrossLayout.Nordic && R.Check(IsSimpleVersion ? LINE_SYMBOL_CHANCE_SIMPLE_VERSION : LINE_SYMBOL_CHANCE));
            if (HasLineSymbols)
            {
                Symbol lineSymbol = Flag.GetRandomSymbol();
                int numSymbols = NumLineSymbolsPerLineChances.GetWeightedRandomElement(R);
                float symbolSizeRel = R.Range(MIN_LINE_SYMBOL_SIZE, MAX_LINE_SYMBOL_SIZE);

                Color symbolCol1, symbolCol2;

                // Decide if symbols should be on straight or diagonal lines (or both)
                if (
                    DoesLineStyleSupportLineSymbols(StraightCrossAttributes.Style) && 
                    StraightCrossAttributes.IsSynchronizedWith(DiagonalCrossAttributes) &&
                    ChosenLayerLayout == LayerLayout.AllSame &&
                    R.Check(ALL_LINES_SYMBOL_CHANCE))
                {
                    symbolCol1 = Flag.GetRandomColor(StraightCrossAttributes.GetSymbolLineBackgroundColors()); // Symbols on all lines
                    symbolCol2 = Flag.GetRandomColor(symbolCol1);
                    StraightCrossAttributes.SetLineSymbol(lineSymbol, numSymbols, symbolSizeRel, symbolCol1, symbolCol2);
                    DiagonalCrossAttributes.SetLineSymbol(lineSymbol, numSymbols, symbolSizeRel, symbolCol1, symbolCol2);
                }
                else
                {
                    bool canAppearOnStraight = DoesLineStyleSupportLineSymbols(StraightCrossAttributes.Style) && HasStraightLine(ChosenCrossLayout) && ChosenLayerLayout != LayerLayout.DiagonalInFront;
                    bool canAppearOnDiag = DoesLineStyleSupportLineSymbols(DiagonalCrossAttributes.Style) && HasDiagonalLine(ChosenCrossLayout) && ChosenLayerLayout != LayerLayout.StraightInFront;

                    if ((canAppearOnStraight && !canAppearOnDiag) || (canAppearOnStraight && R.Bool()))// Symbol line is on straight lines
                    {
                        symbolCol1 = Flag.GetRandomColor(StraightCrossAttributes.GetSymbolLineBackgroundColors());
                        symbolCol2 = Flag.GetRandomColor(symbolCol1);
                        StraightCrossAttributes.SetLineSymbol(lineSymbol, numSymbols, symbolSizeRel, symbolCol1, symbolCol2);
                    }
                    else if(canAppearOnDiag) // Symbol line is on diagonal lines
                    {
                        symbolCol1 = Flag.GetRandomColor(DiagonalCrossAttributes.GetSymbolLineBackgroundColors());
                        symbolCol2 = Flag.GetRandomColor(symbolCol1);
                        DiagonalCrossAttributes.SetLineSymbol(lineSymbol, numSymbols, symbolSizeRel, symbolCol1, symbolCol2);
                    }
                    else // Symbols not supported
                    {
                        HasLineSymbols = false;
                    }
                }
            }

            // Overrides for simple version
            if (IsSimpleVersion) 
            {
                StraightCrossAttributes.LineModifier = LineModifierType.None;
                DiagonalCrossAttributes.LineModifier = LineModifierType.None;
            }

            FlagGenerator.DebugMessage("[STRT] " + StraightCrossAttributes);
            FlagGenerator.DebugMessage("[DIAG] " + DiagonalCrossAttributes);

            // Create elements and assign attributes
            HorizontalLine = new HorizontalLine(this, StraightCrossAttributes, new Vector2(AreaX, CrossCenter.Y), new Vector2(AreaX + AreaWidth, CrossCenter.Y));
            VerticalLine = new VerticalLine(this, StraightCrossAttributes, new Vector2(CrossCenter.X, AreaY), new Vector2(CrossCenter.X, AreaY + AreaHeight));
            DiagLine_NWSE = new DiagonalLine_NW_SE(this, DiagonalCrossAttributes, new Vector2(AreaWidth, AreaHeight), new Vector2(AreaX, AreaY));
            DiagLine_NESW = new DiagonalLine_NE_SW(this, DiagonalCrossAttributes, new Vector2(AreaX, AreaHeight), new Vector2(AreaWidth, AreaY));
            CenterElement = new CenterElement(this);

            switch (ChosenCrossLayout)
            {
                case CrossLayout.Nordic:
                    DrawNordic();
                    break;

                case CrossLayout.England:
                    DrawEngland();
                    break;

                case CrossLayout.Scotland:
                    DrawScotland();
                    break;

                case CrossLayout.ScotlandPlusHorizontal:
                    DrawScotlandPlusHorizontal();
                    break;

                case CrossLayout.ScotlandPlusVertical:
                    DrawScotlandPlusVertical();
                    break;

                case CrossLayout.HorizontalStripe:
                    DrawHorizontalStripe();
                    break;

                case CrossLayout.VerticalStripe:
                    DrawVerticalStripe();
                    break;

                case CrossLayout.DiagonalStripeNWSE:
                    DrawDiagonalStripe1();
                    break;

                case CrossLayout.DiagonalStripeNESW:
                    DrawDiagonalStripe2();
                    break;

                case CrossLayout.UnionJack:
                    DrawUnionJack();
                    break;
            }

            if (!IsSimpleVersion)
            {
                Flag.CoatOfArmsPosition = AreaCenter;
                DrawCoatOfArms();
            }
        }

        private void DrawNordic()
        {
            if (HasTwoBackgroundColors) Flag.DrawRectangle(AreaX, AreaY, AreaWidth, AreaHeight / 2, BackgroundColor2);

            DrawCrossElements();
        }
        private void DrawEngland()
        {
            bool topDownSplit = false;
            if (HasTwoBackgroundColors)
            {
                topDownSplit = R.Bool();
                if (topDownSplit) Flag.DrawRectangle(AreaX, AreaY, AreaWidth, AreaHeight / 2, BackgroundColor2);
                else Flag.DrawRectangle(AreaX, AreaY, AreaWidth / 2, AreaHeight, BackgroundColor2);
            }

            DrawCrossElements();

            // Symbols
            if (R.NextDouble() < CORNER_SYMBOL_CHANCE)
            {
                Symbol symbol = Flag.GetRandomSymbol();

                Color topSymbolColor, botSymbolColor;
                Color topSymbolColorSecondary, botSymbolColorSecondary;

                if (!HasTwoBackgroundColors || R.NextDouble() < 0.5f)
                {
                    List<Color> candidateColors = new List<Color>() { StraightCrossAttributes.Color1 };
                    if (StraightCrossAttributes.Style == CrossLineStyle.WithInner) candidateColors.Add(StraightCrossAttributes.Color2);
                    topSymbolColor = candidateColors[R.Next(0, candidateColors.Count)];
                    botSymbolColor = topSymbolColor;
                    topSymbolColorSecondary = Flag.GetRandomColor(topSymbolColor);
                    botSymbolColorSecondary = topSymbolColorSecondary;
                }
                else
                {
                    topSymbolColor = BackgroundColor2;
                    botSymbolColor = BackgroundColor;
                    topSymbolColorSecondary = BackgroundColor;
                    botSymbolColorSecondary = BackgroundColor2;
                }

                // Position
                float left = (CrossCenter.X - StraightCrossAttributes.Thickness / 2) * 0.5f;
                float right = (CrossCenter.X - StraightCrossAttributes.Thickness / 2) + StraightCrossAttributes.Thickness + ((AreaWidth - (CrossCenter.X - StraightCrossAttributes.Thickness / 2) - StraightCrossAttributes.Thickness) * 0.5f);
                float top = (CrossCenter.Y - StraightCrossAttributes.Thickness / 2) * 0.5f;
                float bottom = (CrossCenter.Y - StraightCrossAttributes.Thickness / 2) + StraightCrossAttributes.Thickness + ((AreaHeight - (CrossCenter.Y - StraightCrossAttributes.Thickness / 2) - StraightCrossAttributes.Thickness) * 0.5f);

                // Size
                float symbolMaxSize = AreaHeight * 0.5f - StraightCrossAttributes.Thickness * 0.5f;
                float symbolMinSize = symbolMaxSize * 0.5f;

                if (HasCenterCircle)
                {
                    float maxByCenterCircle = AreaWidth / 2 - CenterCircleRadius;
                    if (maxByCenterCircle < symbolMaxSize) symbolMaxSize = maxByCenterCircle;

                    float outsidePushFactor = 0.66f; // How much the symbols are pushed to the left and right edge from the center circle, lower = more (min = 0.5, max = 1)

                    left = (AreaX + AreaWidth / 2 - CenterCircleRadius) * outsidePushFactor;
                    right = AreaWidth - ((AreaWidth / 2 - CenterCircleRadius) * outsidePushFactor);
                }

                float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

                if (topDownSplit)
                {
                    symbol.Draw(new Vector2(left, top), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                    symbol.Draw(new Vector2(right, top), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                    symbol.Draw(new Vector2(left, bottom), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
                    symbol.Draw(new Vector2(right, bottom), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
                }
                else
                {
                    symbol.Draw(new Vector2(left, top), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
                    symbol.Draw(new Vector2(right, top), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                    symbol.Draw(new Vector2(left, bottom), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
                    symbol.Draw(new Vector2(right, bottom), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                }
            }
        }
        private void DrawScotland()
        {
            if (HasTwoBackgroundColors)
            {
                Vector2[] leftTriangle = new Vector2[] { new Vector2(0, 0), AreaCenter, new Vector2(0, AreaHeight) };
                Vector2[] rightTriangle = new Vector2[] { new Vector2(AreaWidth, 0), AreaCenter, new Vector2(AreaWidth, AreaHeight) };
                Flag.DrawPolygon(leftTriangle, BackgroundColor2);
                Flag.DrawPolygon(rightTriangle, BackgroundColor2);
            }

            DrawCrossElements();

            // Symbols
            if (R.NextDouble() < CORNER_SYMBOL_CHANCE && !HasCenterCircle)
            {
                Symbol symbol = Flag.GetRandomSymbol();

                Color topSymbolColor, botSymbolColor;
                Color topSymbolColorSecondary, botSymbolColorSecondary;

                if (!HasTwoBackgroundColors || R.NextDouble() < 0.5f)
                {
                    List<Color> candidateColors = new List<Color>() { DiagonalCrossAttributes.Color1 };
                    if (DiagonalCrossAttributes.Style == CrossLineStyle.WithInner) candidateColors.Add(DiagonalCrossAttributes.Color2);
                    topSymbolColor = candidateColors[R.Next(0, candidateColors.Count)];
                    botSymbolColor = topSymbolColor;
                    topSymbolColorSecondary = Flag.GetRandomColor(topSymbolColor);
                    botSymbolColorSecondary = topSymbolColorSecondary;
                }
                else
                {
                    topSymbolColor = BackgroundColor2;
                    botSymbolColor = BackgroundColor;
                    topSymbolColorSecondary = BackgroundColor;
                    botSymbolColorSecondary = BackgroundColor2;
                }

                float symbolMaxSize = AreaHeight * 0.5f - DiagonalCrossAttributes.Thickness;
                float symbolMinSize = symbolMaxSize * 0.5f;
                float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

                float left = (AreaWidth / 2 - DiagonalCrossAttributes.Thickness * 1.5f) / 2;
                float right = AreaWidth - ((AreaWidth / 2 - DiagonalCrossAttributes.Thickness * 1.5f) / 2);
                float top = (AreaHeight / 2 - DiagonalCrossAttributes.Thickness * 0.9f) / 2;
                float bottom = AreaHeight - (AreaHeight / 2 - DiagonalCrossAttributes.Thickness * 0.9f) / 2;

                symbol.Draw(new Vector2(left, AreaCenter.Y), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
                symbol.Draw(new Vector2(AreaCenter.X, top), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                symbol.Draw(new Vector2(AreaCenter.X, bottom), symbolSize, 0f, topSymbolColor, topSymbolColorSecondary);
                symbol.Draw(new Vector2(right, AreaCenter.Y), symbolSize, 0f, botSymbolColor, botSymbolColorSecondary);
            }
        }
        private void DrawScotlandPlusHorizontal()
        {
            StraightCrossAttributes.ScaleThickness(0.75f);
            DiagonalCrossAttributes.ScaleThickness(0.75f);

            if (HasTwoBackgroundColors)
            {
                Vector2[] leftTriangle = new Vector2[] { new Vector2(0, 0), AreaCenter, new Vector2(0, AreaHeight) };
                Vector2[] rightTriangle = new Vector2[] { new Vector2(AreaWidth, 0), AreaCenter, new Vector2(AreaWidth, AreaHeight) };
                Flag.DrawPolygon(leftTriangle, BackgroundColor2);
                Flag.DrawPolygon(rightTriangle, BackgroundColor2);
            }

            DrawCrossElements();

            // Corner symbol
            if (R.NextDouble() < CORNER_SYMBOL_CHANCE && !HasCenterCircle)
            {
                Symbol symbol = Flag.GetRandomSymbol();

                Color symbolColor = Flag.GetRandomColor(ActiveBackgroundColors);
                Color symbolColor2 = Flag.GetRandomColor(symbolColor);

                float symbolMaxSize = AreaHeight * 0.5f - DiagonalCrossAttributes.Thickness * 0.8f;
                float symbolMinSize = symbolMaxSize * 0.5f;
                float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

                float top = (AreaHeight / 2 - DiagonalCrossAttributes.Thickness * 0.9f) / 2;
                float bottom = AreaHeight - (AreaHeight / 2 - DiagonalCrossAttributes.Thickness * 0.9f) / 2;

                symbol.Draw(new Vector2(AreaCenter.X, top), symbolSize, 0f, symbolColor, symbolColor2);
                symbol.Draw(new Vector2(AreaCenter.X, bottom), symbolSize, 0f, symbolColor, symbolColor2);
            }
        }
        private void DrawScotlandPlusVertical()
        {
            StraightCrossAttributes.ScaleThickness(0.75f);
            DiagonalCrossAttributes.ScaleThickness(0.75f);

            if (HasTwoBackgroundColors)
            {
                Vector2[] topTriangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), AreaCenter };
                Vector2[] botTriangle = new Vector2[] { new Vector2(0, AreaHeight), AreaCenter, new Vector2(AreaWidth, AreaHeight) };
                Flag.DrawPolygon(topTriangle, BackgroundColor2);
                Flag.DrawPolygon(botTriangle, BackgroundColor2);
            }

            DrawCrossElements();

            // Symbols
            if (R.NextDouble() < CORNER_SYMBOL_CHANCE && !HasCenterCircle)
            {
                Symbol symbol = Flag.GetRandomSymbol();

                Color symbolColor = Flag.GetRandomColor(ActiveBackgroundColors);
                Color symbolColor2 = Flag.GetRandomColor(symbolColor);

                float symbolMaxSize = AreaHeight * 0.5f - DiagonalCrossAttributes.Thickness * 0.8f;
                float symbolMinSize = symbolMaxSize * 0.5f;
                float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

                float left = (AreaWidth / 2 - DiagonalCrossAttributes.Thickness * 1.5f) / 2;
                float right = AreaWidth - ((AreaWidth / 2 - DiagonalCrossAttributes.Thickness * 1.5f) / 2);

                symbol.Draw(new Vector2(left, AreaCenter.Y), symbolSize, 0f, symbolColor, symbolColor2);
                symbol.Draw(new Vector2(right, AreaCenter.Y), symbolSize, 0f, symbolColor, symbolColor2);
            }
        }
        private void DrawVerticalStripe()
        {
            if (HasTwoBackgroundColors)
            {
                if (R.NextDouble() < 0.3f) Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight / 2, BackgroundColor2);
                else Flag.DrawRectangle(0, 0, AreaWidth / 2, AreaHeight, BackgroundColor2);
            }

            DrawCrossElements();
        }
        private void DrawHorizontalStripe()
        {
            if (HasTwoBackgroundColors)
            {
                if (R.NextDouble() < 0.2f) Flag.DrawRectangle(0, 0, AreaWidth / 2, AreaHeight, BackgroundColor2);
                else Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight / 2, BackgroundColor2);
            }

            DrawCrossElements();
        }
        private void DrawDiagonalStripe1()
        {
            if (HasTwoBackgroundColors)
            {
                if (R.NextDouble() < 0.2f)
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(0, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
                else
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(AreaWidth, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
            }

            DrawCrossElements();
        }
        private void DrawDiagonalStripe2()
        {
            if (HasTwoBackgroundColors)
            {
                if (R.NextDouble() < 0.2f)
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(AreaWidth, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
                else
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(0, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
            }

            DrawCrossElements();
        }
        private void DrawUnionJack()
        {
            StraightCrossAttributes.ScaleThickness(0.7f);
            DiagonalCrossAttributes.ScaleThickness(0.7f);

            if (HasTwoBackgroundColors)
            {
                double ujColorRng = R.NextDouble();
                if (ujColorRng < 0.14f) // Left|Right
                {
                    Flag.DrawRectangle(0, 0, AreaWidth / 2, AreaHeight, BackgroundColor2);
                }
                else if (ujColorRng < 0.28f) // Top|Bot
                {
                    Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight / 2, BackgroundColor2);
                }
                else if (ujColorRng < 0.42f) // Diag1
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(0, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
                else if (ujColorRng < 0.57f) // Diag2
                {
                    Vector2[] triangle = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth, 0), new Vector2(AreaWidth, AreaHeight) };
                    Flag.DrawPolygon(triangle, BackgroundColor2);
                }
                else if (ujColorRng < 0.71f) // Bot|Top Triangle
                {
                    Vector2[] leftTriangle = new Vector2[] { new Vector2(0, 0), AreaCenter, new Vector2(0, AreaHeight) };
                    Vector2[] rightTriangle = new Vector2[] { new Vector2(AreaWidth, 0), AreaCenter, new Vector2(AreaWidth, AreaHeight) };
                    Flag.DrawPolygon(leftTriangle, BackgroundColor2);
                    Flag.DrawPolygon(rightTriangle, BackgroundColor2);
                }
                else if (ujColorRng < 0.85f) // Corners
                {
                    Flag.DrawRectangle(0, 0, AreaWidth / 2, AreaHeight / 2, BackgroundColor2);
                    Flag.DrawRectangle(AreaCenter.X, AreaCenter.Y, AreaWidth / 2, AreaHeight / 2, BackgroundColor2);
                }
                else // Alternating
                {
                    Vector2[] tri1 = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth / 2, 0), AreaCenter };
                    Vector2[] tri2 = new Vector2[] { new Vector2(AreaWidth, 0), new Vector2(AreaWidth, AreaHeight / 2), AreaCenter };
                    Vector2[] tri3 = new Vector2[] { new Vector2(AreaWidth, AreaHeight), new Vector2(AreaWidth / 2, AreaHeight), AreaCenter };
                    Vector2[] tri4 = new Vector2[] { new Vector2(0, AreaHeight / 2), new Vector2(0, AreaHeight), AreaCenter };
                    Flag.DrawPolygon(tri1, BackgroundColor2);
                    Flag.DrawPolygon(tri2, BackgroundColor2);
                    Flag.DrawPolygon(tri3, BackgroundColor2);
                    Flag.DrawPolygon(tri4, BackgroundColor2);
                }
            }

            DrawCrossElements();
        }

        private void DrawCoatOfArms()
        {
            if (HasCenterCircleCoa)
            {
                Flag.CoatOfArmsPosition = CrossCenter;

                float targetCircleDiameter = HasInnerCenterCircle ? CenterCircleDiameter - (2 * (GreaterCrossThickness - GreaterCrossInnerThickness)) : CenterCircleDiameter;
                float coaMinSize = targetCircleDiameter * COA_MIN_SIZE;
                float coaMaxSize = targetCircleDiameter * COA_MAX_SIZE;


                Flag.CoatOfArmsSize = R.Range(coaMinSize, coaMaxSize);
                List<Color> forbiddenCoaColors = new List<Color>();
                if (HasInnerCenterCircle) forbiddenCoaColors.Add(InnerCenterCircleColor);
                else forbiddenCoaColors.Add(CenterCircleColor);
                Flag.CoatOfArmsForbiddenColors = forbiddenCoaColors;
                Flag.ApplyCoatOfArms();
            }
        }

        /// <summary>
        /// Draws all straight cross lines, diagonal cross lines, and center circle according to the defined cross layout and styles and layer layouts.
        /// </summary>
        private void DrawCrossElements()
        {
            List<CrossLine> crossElements = GetElementsForLayout(ChosenCrossLayout);

            List<Action> DrawActions = new List<Action>();

            // Decide prio of horizontal / vertical line
            CrossLine straightLineFront, straightLineBack;
            bool horizontalInFront = R.Bool();
            if (horizontalInFront)
            {
                straightLineFront = HorizontalLine;
                straightLineBack = VerticalLine;
            }
            else
            {
                straightLineFront = VerticalLine;
                straightLineBack = HorizontalLine;
            }

            // Decide prio of diagonal lines
            CrossLine diagLineFront, diagLineBack;
            bool diagNWSEInFront = R.Bool();
            if (diagNWSEInFront)
            {
                diagLineFront = DiagLine_NWSE;
                diagLineBack = DiagLine_NESW;
            }
            else
            {
                diagLineFront = DiagLine_NESW;
                diagLineBack = DiagLine_NWSE;
            }


            switch (ChosenLayerLayout)
            {
                case LayerLayout.AllSame:
                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawOuterLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawOuterLayer);
                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawOuterLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawOuterLayer);

                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawInnerLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawInnerLayer);
                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawInnerLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawInnerLayer);
                    break;

                case LayerLayout.StraightInFront:

                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawOuterLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawOuterLayer);
                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawInnerLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawInnerLayer);

                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawOuterLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawOuterLayer);
                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawInnerLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawInnerLayer);
                    break;

                case LayerLayout.DiagonalInFront:

                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawOuterLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawOuterLayer);
                    if (crossElements.Contains(straightLineBack)) DrawActions.Add(straightLineBack.DrawInnerLayer);
                    if (crossElements.Contains(straightLineFront)) DrawActions.Add(straightLineFront.DrawInnerLayer);

                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawOuterLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawOuterLayer);
                    if (crossElements.Contains(diagLineBack)) DrawActions.Add(diagLineBack.DrawInnerLayer);
                    if (crossElements.Contains(diagLineFront)) DrawActions.Add(diagLineFront.DrawInnerLayer);
                    break;
            }

            if (HasCenterCircle)
            {
                bool drawCenterCircleInFront = R.Check(1f - CENTER_CIRCLE_BEHIND_LINES_CHANCE);
                if (drawCenterCircleInFront)
                {
                    DrawActions.Add(CenterElement.DrawOuterLayer);
                    if (HasInnerCenterCircle) DrawActions.Add(CenterElement.DrawInnerLayer);
                }
                else
                {
                    int drawIndex = R.Range(0, DrawActions.Count - 1);
                    DrawActions.Insert(drawIndex, CenterElement.DrawOuterLayer);
                    if (HasInnerCenterCircle) DrawActions.Insert(drawIndex + 1, CenterElement.DrawOuterLayer);
                }
            }

            // Execute drawing all cross elements (lines and center circle)
            foreach (Action a in DrawActions) a.Invoke();

            // Line symbols
            if (HasLineSymbols)
            {
                if (crossElements.Contains(HorizontalLine)) HorizontalLine.DrawSymbols();
                if (crossElements.Contains(VerticalLine)) VerticalLine.DrawSymbols();
                if (crossElements.Contains(DiagLine_NESW)) DiagLine_NESW.DrawSymbols();
                if (crossElements.Contains(DiagLine_NWSE)) DiagLine_NWSE.DrawSymbols();
            }
        }

        /// <summary>
        /// Returns the list containing all cross elements that should be drawn for the given layout.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private List<CrossLine> GetElementsForLayout(CrossLayout layout)
        {
            switch (layout)
            {
                case CrossLayout.HorizontalStripe:
                    return new List<CrossLine>() { HorizontalLine };

                case CrossLayout.VerticalStripe:
                    return new List<CrossLine>() { VerticalLine };

                case CrossLayout.Nordic:
                case CrossLayout.England:
                    return new List<CrossLine>() { VerticalLine, HorizontalLine };

                case CrossLayout.DiagonalStripeNWSE:
                    return new List<CrossLine>() { DiagLine_NWSE };

                case CrossLayout.DiagonalStripeNESW:
                    return new List<CrossLine>() { DiagLine_NESW };

                case CrossLayout.Scotland:
                    return new List<CrossLine>() { DiagLine_NESW, DiagLine_NWSE };

                case CrossLayout.ScotlandPlusHorizontal:
                    return new List<CrossLine>() { DiagLine_NESW, DiagLine_NWSE, HorizontalLine };

                case CrossLayout.ScotlandPlusVertical:
                    return new List<CrossLine>() { DiagLine_NESW, DiagLine_NWSE, VerticalLine };

                case CrossLayout.UnionJack:
                    return new List<CrossLine>() { DiagLine_NESW, DiagLine_NWSE, HorizontalLine, VerticalLine };

                default:
                    throw new Exception("Cross Layout " + ChosenCrossLayout.ToString() + " not handled.");
            }
        }

        public bool HasStraightLine(CrossLayout layout)
        {
            switch (layout)
            {
                case CrossLayout.HorizontalStripe:
                case CrossLayout.VerticalStripe:
                case CrossLayout.Nordic:
                case CrossLayout.England:
                case CrossLayout.ScotlandPlusHorizontal:
                case CrossLayout.ScotlandPlusVertical:
                case CrossLayout.UnionJack:
                    return true;

                case CrossLayout.DiagonalStripeNWSE:
                case CrossLayout.DiagonalStripeNESW:
                case CrossLayout.Scotland:
                    return false;

                default:
                    throw new Exception("Cross Layout " + ChosenCrossLayout.ToString() + " not handled.");
            }
        }
        public bool HasDiagonalLine(CrossLayout layout)
        {
            switch (layout)
            {
                case CrossLayout.DiagonalStripeNWSE:
                case CrossLayout.DiagonalStripeNESW:
                case CrossLayout.Scotland:
                case CrossLayout.ScotlandPlusHorizontal:
                case CrossLayout.ScotlandPlusVertical:
                case CrossLayout.UnionJack:
                    return true;

                case CrossLayout.HorizontalStripe:
                case CrossLayout.VerticalStripe:
                case CrossLayout.Nordic:
                case CrossLayout.England:
                    return false;

                default:
                    throw new Exception("Cross Layout " + ChosenCrossLayout.ToString() + " not handled.");
            }
        }

        public bool HasParellelNonSwapLines()
        {
            if (HasStraightLine(ChosenCrossLayout) && StraightCrossAttributes.HasParallelNonSwapStyle()) return true;
            if (HasDiagonalLine(ChosenCrossLayout) && DiagonalCrossAttributes.HasParallelNonSwapStyle()) return true;
            return false;
        }
        public bool HasParellelSwapLines()
        {
            if (HasStraightLine(ChosenCrossLayout) && StraightCrossAttributes.HasParallelSwapStyle()) return true;
            if (HasDiagonalLine(ChosenCrossLayout) && DiagonalCrossAttributes.HasParallelSwapStyle()) return true;
            return false;
        }

        private bool DoesLineStyleSupportLineSymbols(CrossLineStyle style)
        {
            if (style == CrossLineStyle.BasicHalf) return false;
            if (style == CrossLineStyle.WithInnerHalf) return false;
            return true;
        }
    }
}
