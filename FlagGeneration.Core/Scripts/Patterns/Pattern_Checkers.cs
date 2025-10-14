using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class Pattern_Checkers : FlagMainPattern
    {
        private const float SYMMETRICAL_TILES_CHANCE = 0.9f; // Chance that there are the same amount of x and y tiles
        private const float DIAGONAL_SHIFT_CHANCE = 0.5f;
        private const float CIRCLE_PATTERN_REVERSED_CHANCE_VERTICAL = 0.2f; // % chance that the circle pattern is drawn bottom to top instead of top to bottom (if vertical)
        private const float CIRCLE_PATTERN_REVERSED_CHANCE_HORIZONTAL = 0.65f; // % chance that the circle pattern is drawn right to left instead of left to right (if horizontal)

        private const float EARLY_STOP_CHANCE = 0.2f; // Chance that the pattern stops at a certain point and gets extruded from there

        private const float MIN_CENTER_AREA_COA_SIZE = 0.43f; // Relative to area height
        private const float MAX_CENTER_AREA_COA_SIZE = 0.83f; // Relative to area height

        private enum Axis
        {
            Straight,
            Diagonal,
            Circles
        }
        private Dictionary<Axis, int> AxisChances = new Dictionary<Axis, int>()
        {
            {Axis.Straight, 10 },
            {Axis.Diagonal, 10 },
            {Axis.Circles, 5 },
        };

        private Dictionary<int, int> NumTiles = new Dictionary<int, int>()
        {
            {1, 60 }, // only for circles
            {2, 300 },
            {3, 200 },
            {4, 50 },
            {5, 85 },
        };

        private enum SpecialShift
        {
            None,
            XAxis,
            YAxis
        }
        private Dictionary<SpecialShift, int> SpecialShifts = new Dictionary<SpecialShift, int>()
        {
            {SpecialShift.None, 90 },
            {SpecialShift.XAxis, 5 },
            {SpecialShift.YAxis, 5 }
        };

        private enum ColorScheme
        {
            Alternating,
            AlternatingPlus,
            AllDifferent,       // only applicable if number of tiles is very low
        }
        private Dictionary<ColorScheme, int> ColorSchemes = new Dictionary<ColorScheme, int>()
        {
            {ColorScheme.Alternating, 75 },
            {ColorScheme.AlternatingPlus, 25 },
            {ColorScheme.AllDifferent, 10 }
        };
        private const int MAX_TILES_FOR_ALL_DIFFERENT_COLORS = 4;

        private enum Content
        {
            None,
            SymbolInCorners,
            AlternatingSymbols,
            SymbolsOnEveryTile,
            SymbolOrCoaInCenterTiles,
            CoaInCenter
        }
        private Dictionary<Content, int> Contents = new Dictionary<Content, int>()
        {
            {Content.None, 50 },
            {Content.SymbolInCorners, 25 },
            {Content.AlternatingSymbols, 15 },
            {Content.SymbolsOnEveryTile, 15 },
            {Content.SymbolOrCoaInCenterTiles, 50 },
            {Content.CoaInCenter, 20 },
        };

        private enum EarlyStopColorMode
        {
            None,
            InversedCircles,
            InversedCirclesAlternating,
        }
        private Dictionary<EarlyStopColorMode, int> EarlyStopColorModes = new Dictionary<EarlyStopColorMode, int>()
        {
            {EarlyStopColorMode.None, 100 },
            {EarlyStopColorMode.InversedCircles, 25 },
            {EarlyStopColorMode.InversedCirclesAlternating, 25 },
        };

        // Active values
        private Color[] CheckersColor;
        private List<Color> UsedColors;
        private Axis ChosenAxis;
        private bool IsSymmetrical;
        private int NumTilesX, NumTilesY;
        private SpecialShift ChosenSpecialShift;
        private ColorScheme ChosenColorScheme;
        private Content ChosenContent;

        private bool DoEarlyStop; // only implemented for circles
        private int EarlyStopAt;
        private EarlyStopColorMode ChosenEarlyStopColorMode;

        public Pattern_Checkers(Flag flag) : base(flag) { }

        protected override void DoApply()
        {
            CheckersColor = new Color[MAX_TILES_FOR_ALL_DIFFERENT_COLORS];
            for (int i = 0; i < CheckersColor.Length; i++) CheckersColor[i] = i == 0 ? Flag.GetRandomColor() : Flag.GetRandomColor(CheckersColor.Take(i).ToList());
            Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight, CheckersColor[0]);

            // 1. Choose axis
            ChosenAxis = AxisChances.GetWeightedRandomElement(R);

            // 2. Choose num tiles X and Y
            if (ChosenAxis != Axis.Circles) NumTiles.Remove(1);
            IsSymmetrical = R.NextDouble() < SYMMETRICAL_TILES_CHANCE;
            NumTilesX = NumTiles.GetWeightedRandomElement(R);
            NumTilesY = IsSymmetrical ? NumTilesX : NumTiles.GetWeightedRandomElement(R);

            // 3. Choose color scheme
            ChosenColorScheme = GetRandomColorScheme();
            UsedColors = GetUsedColors();

            // 4. Choose special shift
            ChosenSpecialShift = SpecialShifts.GetWeightedRandomElement(R);
            if (ChosenColorScheme == ColorScheme.AlternatingPlus && ChosenAxis != Axis.Circles) ChosenSpecialShift = SpecialShift.None;

            // 5. Choose content
            ChosenContent = Contents.GetWeightedRandomElement(R);

            ChosenEarlyStopColorMode = EarlyStopColorModes.GetWeightedRandomElement(R);

            FlagGenerator.DebugMessage("Chosen axis: " + ChosenAxis.ToString());
            FlagGenerator.DebugMessage("Num tiles X: " + NumTilesX + ", Num tiles Y: " + NumTilesY);
            FlagGenerator.DebugMessage("Chosen color scheme: " + ChosenColorScheme.ToString());
            FlagGenerator.DebugMessage("Chosen special shift: " + ChosenSpecialShift.ToString());
            FlagGenerator.DebugMessage("Chosen content: " + ChosenContent.ToString());

            switch (ChosenAxis)
            {
                case Axis.Straight:
                    DrawStraightAxis();
                    break;

                case Axis.Diagonal:
                    DrawDiagonalAxis();
                    break;

                case Axis.Circles:
                    DrawCircleAxis();
                    break;
            }

            // Center coa works same for all
            if (ChosenContent == Content.CoaInCenter)
            {
                float sizeRel = R.Range(MIN_CENTER_AREA_COA_SIZE, MAX_CENTER_AREA_COA_SIZE);
                Flag.CoatOfArmsSize = sizeRel * AreaHeight;
                Flag.CoatOfArmsPosition = AreaCenter;
                Flag.CoatOfArmsForbiddenColors = GetUsedColors();
                Flag.ApplyCoatOfArms();
            }
        }

        private ColorScheme GetRandomColorScheme()
        {
            Dictionary<ColorScheme, int> candidates = ColorSchemes.Where(x => CanApplyColorScheme(x.Key)).ToDictionary(x => x.Key, x => x.Value);
            return candidates.GetWeightedRandomElement(R);
        }
        private bool CanApplyColorScheme(ColorScheme colorScheme)
        {
            switch(colorScheme)
            {
                case ColorScheme.Alternating:
                case ColorScheme.AlternatingPlus:
                    return true;

                case ColorScheme.AllDifferent:
                    if (ChosenAxis != Axis.Straight) return false;
                    if (NumTilesX * NumTilesY > MAX_TILES_FOR_ALL_DIFFERENT_COLORS) return false;
                    return true;

                default:
                    throw new Exception("ColorScheme " + colorScheme + " not handled");
            }
        }

        /// <summary>
        /// Returns used checker tile colors based on color scheme
        /// </summary>
        private List<Color> GetUsedColors()
        {
            switch (ChosenColorScheme)
            {
                case ColorScheme.Alternating:
                    return new List<Color>() { CheckersColor[0], CheckersColor[1] };

                case ColorScheme.AlternatingPlus:
                    return new List<Color>() { CheckersColor[0], CheckersColor[1], CheckersColor[2] };

                case ColorScheme.AllDifferent:
                    return new List<Color>() { CheckersColor[0], CheckersColor[1], CheckersColor[2], CheckersColor[3] };

                default:
                    throw new Exception("ColorScheme " + ChosenColorScheme + " not handled");
            }
        }

        #region Straight Axis

        /// <summary>
        /// Draws symbols on a straight checker pattern according to the given modifiers
        /// </summary>
        private void DrawStraightAxis()
        {
            float tileWidth = AreaWidth / NumTilesX;
            float tileHeight = AreaHeight / NumTilesY;
            for (int y = 0; y < NumTilesY + 1; y++)
            {
                for (int x = 0; x < NumTilesX + 1; x++)
                {
                    float xPos = x * tileWidth;
                    float yPos = y * tileHeight;
                    Color color = GetStraightAxisRectColor(x, y);

                    if ((x + y) % 2 == 0)
                    {
                        if (ChosenSpecialShift == SpecialShift.XAxis && y % 2 == 1 && NumTilesY > 2) xPos -= tileWidth / 2;
                        if (ChosenSpecialShift == SpecialShift.YAxis && x % 2 == 1 && NumTilesX > 2) yPos -= tileHeight / 2;
                    }

                    Flag.DrawRectangle(xPos, yPos, tileWidth, tileHeight, color);
                }
            }

            if (ChosenSpecialShift != SpecialShift.None) return; // Don't draw symbols on special shifted patterns

            // Symbols
            Symbol symbol = Flag.GetRandomSymbol();
            float symbolMaxSize = Math.Min(tileWidth, tileHeight) * 0.95f;
            float symbolMinSize = symbolMaxSize * 0.6f;
            float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

            switch (ChosenContent)
            {
                case Content.SymbolOrCoaInCenterTiles:

                    int xCoordCenter = NumTilesX / 2;
                    int yCoordCenter = NumTilesY / 2;
                    bool hasSingleCenter = (NumTilesX % 2 == 1 && NumTilesY == 1);
                    if (hasSingleCenter) // If there is only one center checker field, we take a coa instead of symbol
                    {
                        CoatOfArms coa = Flag.GetRandomCoa();
                        DrawStraightCoaOnCheckerField(coa, symbolSize, tileWidth, tileHeight, xCoordCenter, yCoordCenter);
                    }
                    else
                    {
                        DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, xCoordCenter, yCoordCenter);
                        if (NumTilesX % 2 == 0) DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, xCoordCenter - 1, yCoordCenter);
                        if (NumTilesY % 2 == 0) DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, xCoordCenter, yCoordCenter - 1);
                        if (NumTilesX % 2 == 0 && NumTilesY % 2 == 0) DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, xCoordCenter - 1, yCoordCenter - 1);
                    }
                    break;

                case Content.SymbolInCorners:
                    DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, 0, 0);
                    DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, NumTilesX - 1, 0);
                    DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, 0, NumTilesY - 1);
                    DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, NumTilesX - 1, NumTilesY - 1);
                    break;

                case Content.AlternatingSymbols:
                    int alternatePattern = R.Next(0, 2);
                    for (int y = 0; y < NumTilesY + 1; y++)
                    {
                        for (int x = 0; x < NumTilesX + 1; x++)
                        {
                            if ((x + y) % 2 == alternatePattern)
                            {
                                DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, x, y);
                            }
                        }
                    }
                    break;

                case Content.SymbolsOnEveryTile:
                    for (int y = 0; y < NumTilesY + 1; y++)
                    {
                        for (int x = 0; x < NumTilesX + 1; x++)
                        {
                            DrawStraightSymbolOnCheckerField(symbol, symbolSize, tileWidth, tileHeight, x, y);
                        }
                    }
                    break;
            }
        }

        private Color GetStraightAxisRectColor(int x, int y)
        {
            Color color = CheckersColor[0];
            if ((x + y) % 2 == 0)
            {
                color = CheckersColor[1];
                if (ChosenColorScheme == ColorScheme.AlternatingPlus && y % 2 == 1) color = CheckersColor[2];
            }
            if (ChosenColorScheme == ColorScheme.AllDifferent)
            {
                int index = x * NumTilesY + y;
                FlagGenerator.DebugMessage("Index for " + x + "/" + y + " is " + index + ".");
                if (index >= CheckersColor.Length)
                {
                    FlagGenerator.DebugMessageWarn("Index is greater than number of colors. Returning first color.");
                    return CheckersColor[0];
                }
                color = CheckersColor[index];
            }

            return color;
        }

        /// <summary>
        /// Draws a symbol on a straight checker field at the given coordinates
        /// </summary>
        private void DrawStraightSymbolOnCheckerField(Symbol symbol, float symbolSize, float tileWidth, float tileHeight, int xCoord, int yCoord)
        {
            float xPos = xCoord * tileWidth + tileWidth / 2;
            float yPos = yCoord * tileHeight + tileHeight / 2;

            Color symbolColor = ((xCoord + yCoord) % 2 == 0) ? CheckersColor[0] : CheckersColor[1];
            Color symbolColor2 = symbolColor == CheckersColor[0] ? CheckersColor[1] : CheckersColor[0];

            if (ChosenColorScheme == ColorScheme.AllDifferent)
            {
                symbolColor = Flag.GetRandomColor(GetStraightAxisRectColor(xCoord, yCoord));
                symbolColor2 = Flag.GetRandomColor(symbolColor);
            }

            symbol.Draw(new Vector2(xPos, yPos), symbolSize, 0, symbolColor, symbolColor2);
        }

        /// <summary>
        /// Draws a coat of arms on a straight checker field at the given coordinates
        /// </summary>
        private void DrawStraightCoaOnCheckerField(CoatOfArms coa, float coaSize, float tileWidth, float tileHeight, int xCoord, int yCoord)
        {
            float xPos = xCoord * tileWidth + tileWidth / 2;
            float yPos = yCoord * tileHeight + tileHeight / 2;
            coa.Draw(Flag, new Vector2(xPos, yPos), coaSize, new List<Color>() { GetStraightAxisRectColor(xCoord, yCoord) });
        }

        #endregion

        #region Diagonal Axis

        /// <summary>
        /// Draws symbols on a diagonal checker pattern according to the given modifiers
        /// </summary>
        private void DrawDiagonalAxis()
        {
            bool isShifted = R.NextDouble() < DIAGONAL_SHIFT_CHANCE;

            float diamondWidth = AreaWidth / (NumTilesX - 1);
            float diamondHeight = AreaHeight / (NumTilesY - 1);
            for (int y = 0; y < NumTilesY; y++)
            {
                for (int x = 0; x < NumTilesX; x++)
                {
                    Color color = CheckersColor[1];
                    if (ChosenColorScheme == ColorScheme.AlternatingPlus && (x + y) % 2 == 0) color = CheckersColor[2];

                    Vector2 center = GetDiagonalCheckerPosition(x, y, diamondWidth, diamondHeight, false, isShifted, ChosenSpecialShift);

                    Vector2[] vertices = new Vector2[] {
                                new Vector2(center.X - diamondWidth / 2, center.Y),
                                new Vector2(center.X, center.Y - diamondHeight / 2),
                                new Vector2(center.X + diamondWidth / 2, center.Y),
                                new Vector2(center.X, center.Y + diamondHeight / 2)
                            };
                    Flag.DrawPolygon(vertices, color);

                }
            }

            if (ChosenSpecialShift != SpecialShift.None) return; // Don't draw symbols on special shifted patterns

            Symbol symbol = Flag.GetRandomSymbol();

            float symbolMaxSize = Geometry.GetTriangleHeight(new Vector2(diamondWidth, 0), new Vector2(0, diamondHeight), new Vector2(0, 0));
            float symbolMinSize = symbolMaxSize * 0.4f;
            float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

            switch (ChosenContent)
            {
                case Content.SymbolOrCoaInCenterTiles:
                    int xCoordCenter = NumTilesX / 2;
                    int yCoordCenter = NumTilesY / 2;
                    bool singleCenter = (isShifted && (NumTilesX % 2 == NumTilesY % 2)) || (!isShifted && (NumTilesX % 2 != NumTilesY % 2)); // (((NumTilesX % 2 == 1 && isShifted) || (NumTilesX % 2 == 0 && !isShifted)) && ((NumTilesY % 2 == 1 && isShifted) || (NumTilesY % 2 == 0 && !isShifted)));
                    if (singleCenter) // If there is only one center checker field, we take a coa instead of symbol
                    {
                        bool halfShift = NumTilesX % 2 == 0;

                        if (!isShifted && (NumTilesX % 2 != NumTilesY % 2))
                        {
                            if (NumTilesX % 2 == 0)
                            {
                                xCoordCenter--;
                                halfShift = false;
                            }
                            else
                            {
                                halfShift = true;
                            }
                        }

                        CoatOfArms coa = Flag.GetRandomCoa();
                        DrawDiagonalCoaOnCheckerField(coa, symbolSize, diamondWidth, diamondHeight, xCoordCenter, yCoordCenter, halfShift, isShifted);
                    }
                    else if (NumTilesX > 2 && NumTilesY > 2)
                    {
                        if (NumTilesX % 2 == 0)
                        {
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter, yCoordCenter, true, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter - 1, yCoordCenter, true, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter - 1, yCoordCenter - 1, false, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter - 1, yCoordCenter, false, isShifted);
                        }
                        else
                        {
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter, yCoordCenter, true, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter, yCoordCenter + 1, true, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter, yCoordCenter, false, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, xCoordCenter - 1, yCoordCenter, false, isShifted);
                        }

                    }
                    break;

                case Content.SymbolInCorners:
                    if (!isShifted || NumTilesX <= 2 || NumTilesY <= 2) break;
                    DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, 1, 1, true, isShifted);
                    DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, NumTilesX - 1, 1, true, isShifted);
                    DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, 1, NumTilesY - 1, true, isShifted);
                    DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, NumTilesX - 1, NumTilesY - 1, true, isShifted);
                    break;

                case Content.AlternatingSymbols:
                    bool fullAlternating = R.NextDouble() < 0.5f; // Full alternating means every second tile gets a symbol, otherwise only every second of each color gets a symbol
                    if(fullAlternating)
                    {
                        bool halfShift = R.NextDouble() < 0.5f;
                        for (int y = 0; y < NumTilesY; y++)
                        {
                            for (int x = 0; x < NumTilesX; x++)
                            {
                                DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, x, y, halfShift, isShifted);
                            }
                        }
                    }
                    else
                    {
                        int alternatePattern = R.Next(0, 2);
                        int startX = isShifted ? 1 : 0;
                        for (int y = 1; y < NumTilesY - 1; y++)
                        {
                            for (int x = startX; x < NumTilesX - 1; x++)
                            {
                                if ((x + y) % 2 == alternatePattern)
                                {
                                    DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, x, y, false, isShifted);
                                }
                            }
                        }
                    }
                    break;

                case Content.SymbolsOnEveryTile:
                    for (int y = 0; y < NumTilesY; y++)
                    {
                        for (int x = 0; x < NumTilesX; x++)
                        {
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, x, y, true, isShifted);
                            DrawDiagonalSymbolOnCheckerField(symbol, symbolSize, diamondWidth, diamondHeight, x, y, false, isShifted);
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// Draws a symbol on a diagonal checker field at the given coordinates
        /// </summary>
        private void DrawDiagonalSymbolOnCheckerField(Symbol symbol, float symbolSize, float diamondWidth, float diamondHeight, int xCoord, int yCoord, bool halfShift, bool isShifted)
        {
            Vector2 center = GetDiagonalCheckerPosition(xCoord, yCoord, diamondWidth, diamondHeight, halfShift, isShifted, SpecialShift.None);
            Color symbolColor = halfShift ? CheckersColor[1] : CheckersColor[0];
            Color symbolColor2 = symbolColor == CheckersColor[0] ? CheckersColor[1] : CheckersColor[0];
            symbol.Draw(new Vector2(center.X, center.Y), symbolSize, 0, symbolColor, symbolColor2);
        }

        /// <summary>
        /// Draws a coat of arms on a diagonal checker field at the given coordinates
        /// </summary>
        private void DrawDiagonalCoaOnCheckerField(CoatOfArms coa, float coaSize, float diamondWidth, float diamondHeight, int xCoord, int yCoord, bool halfShift, bool isShifted)
        {
            Vector2 center = GetDiagonalCheckerPosition(xCoord, yCoord, diamondWidth, diamondHeight, halfShift, isShifted, SpecialShift.None);
            Color forbiddenColor = halfShift ? CheckersColor[0] : CheckersColor[1];
            coa.Draw(Flag, new Vector2(center.X, center.Y), coaSize, new List<Color>() { forbiddenColor });
        }

        /// <summary>
        /// Returns the position of the center of a diagonal checker field given its coordinates and modifiers
        /// </summary>
        private Vector2 GetDiagonalCheckerPosition(int x, int y, float diamondWidth, float diamondHeight, bool halfShift, bool isShifted, SpecialShift ChosenSpecialShift)
        {
            float xPosCenter = x * diamondWidth + diamondWidth / 2;
            if (ChosenSpecialShift == SpecialShift.XAxis && y % 2 == 1) xPosCenter -= diamondWidth / 2;
            if (isShifted) xPosCenter -= diamondWidth / 2;

            float yPosCenter = y * diamondHeight;
            if (ChosenSpecialShift == SpecialShift.YAxis && x % 2 == 1) yPosCenter -= diamondHeight / 2;

            if(halfShift)
            {
                xPosCenter -= diamondWidth / 2;
                yPosCenter -= diamondHeight / 2;
            }

            return new Vector2(xPosCenter, yPosCenter);
        }

        #endregion

        #region Circle "Axis"

        private void DrawCircleAxis()
        {
            bool isOverlapVertical = R.Bool();
            bool isOverlapReversed = isOverlapVertical ? R.Check(CIRCLE_PATTERN_REVERSED_CHANCE_VERTICAL) : R.Check(CIRCLE_PATTERN_REVERSED_CHANCE_HORIZONTAL);

            float radius = isOverlapVertical ? (AreaWidth / NumTilesX / 2f) : (AreaHeight / NumTilesY / 2f);
            float diameter = 2 * radius;

            int numCirclesX = (int)(isOverlapVertical ? AreaWidth / diameter : AreaWidth / radius);
            int numCirclesY = (int)(isOverlapVertical ? AreaHeight / radius : AreaHeight / diameter);

            // Add 2 because circles start and end halfway off screen
            numCirclesX += 2;
            numCirclesY += 2;

            FlagGenerator.DebugMessage("NumCirclesX: " + numCirclesX + ", NumCirclesY: " + numCirclesY);

            float stepX = isOverlapVertical ? diameter : radius;
            float stepY = isOverlapVertical ? radius : diameter;

            int alternatePatternStep = R.Bool() ? 3 : 4;

            // Early stop with extrusion
            DoEarlyStop = R.Check(EARLY_STOP_CHANCE);

            // Never do early stop on even amount of circles (looks weird)
            if (isOverlapVertical && numCirclesX % 2 == 0) DoEarlyStop = false;
            if (!isOverlapVertical && numCirclesY % 2 == 0) DoEarlyStop = false;

            int earliestEarlyStop = 3;
            int latestEarlyStop = 2;
            EarlyStopAt = isOverlapVertical ? R.Range(earliestEarlyStop, numCirclesY - latestEarlyStop) : R.Range(earliestEarlyStop, numCirclesX - latestEarlyStop);
            if (EarlyStopAt % 2 == 1) EarlyStopAt++; // Never do early stops at even rows/cols (for alternating extrusion symmetry)

            if (isOverlapVertical) // Do row by row
            {
                for (int y = 0; y < numCirclesY + 1; y++)
                {
                    if (DoEarlyStop && y > EarlyStopAt) break;

                    for (int x = 0; x < numCirclesX + 1; x++)
                    {
                        Vector2 circleCenter = GetCircleCenter(isOverlapVertical, isOverlapReversed, x, y, stepX, stepY, radius);
                        Color circleColor = GetCircleColor(isOverlapVertical, x, y, alternatePatternStep);
                        Flag.DrawCircle(circleCenter, radius, circleColor);

                        if (DoEarlyStop && y == EarlyStopAt)
                        {
                            if (isOverlapReversed) Flag.DrawRectangle(circleCenter.X - radius, 0, diameter, circleCenter.Y, circleColor);
                            else Flag.DrawRectangle(circleCenter.X - radius, circleCenter.Y, diameter, AreaHeight, circleColor);

                            if (ChosenEarlyStopColorMode == EarlyStopColorMode.InversedCircles)
                                Flag.DrawCircle(circleCenter, radius, GetCircleColor(isOverlapVertical, x - 1, y, alternatePatternStep));
                            if (ChosenEarlyStopColorMode == EarlyStopColorMode.InversedCirclesAlternating && x % 2 == 0)
                                Flag.DrawCircle(circleCenter, radius, GetCircleColor(isOverlapVertical, x - 1, y, alternatePatternStep));
                        }
                    }
                }
            }
            else if(!isOverlapVertical) // Do col by col
            {
                for (int x = 0; x < numCirclesX + 1; x++)
                {
                    if (DoEarlyStop && x > EarlyStopAt) break;

                    for (int y = 0; y < numCirclesY + 1; y++)
                    {
                        Vector2 circleCenter = GetCircleCenter(isOverlapVertical, isOverlapReversed, x, y, stepX, stepY, radius);
                        Color circleColor = GetCircleColor(isOverlapVertical, x, y, alternatePatternStep);
                        Flag.DrawCircle(circleCenter, radius, circleColor);

                        if (DoEarlyStop && x == EarlyStopAt)
                        {
                            if (isOverlapReversed) Flag.DrawRectangle(0, circleCenter.Y - radius, circleCenter.X, diameter, circleColor);
                            else Flag.DrawRectangle(circleCenter.X, circleCenter.Y - radius, AreaWidth, diameter, circleColor);

                            if (ChosenEarlyStopColorMode == EarlyStopColorMode.InversedCircles)
                                Flag.DrawCircle(circleCenter, radius, GetCircleColor(isOverlapVertical, x, y - 1, alternatePatternStep));
                            if (ChosenEarlyStopColorMode == EarlyStopColorMode.InversedCirclesAlternating && y % 2 == 0)
                                Flag.DrawCircle(circleCenter, radius, GetCircleColor(isOverlapVertical, x, y - 1, alternatePatternStep));
                        }
                    }
                }
            }

            // Symbols
            Symbol symbol = Flag.GetRandomSymbol();
            float symbolMaxSize = diameter * 0.6f;
            float symbolMinSize = diameter * 0.3f;
            float symbolSize = R.Range(symbolMinSize, symbolMaxSize);

            switch (ChosenContent)
            {
                case Content.SymbolOrCoaInCenterTiles:
                    // Position
                    int xCoordCenter = numCirclesX / 2;
                    int yCoordCenter = numCirclesY / 2;

                    // Adjust center for certain configurations
                    if (isOverlapVertical && NumTilesX <= 3) yCoordCenter++;
                    if (!isOverlapVertical && (NumTilesY == 2 || NumTilesY == 3)) xCoordCenter++;

                    Vector2 pos = GetCircleContentPosition(isOverlapVertical, isOverlapReversed, xCoordCenter, yCoordCenter, stepX, stepY, radius);

                    // Color
                    Color forbiddenColor = GetCircleColor(isOverlapVertical, xCoordCenter, yCoordCenter, alternatePatternStep);

                    // Draw
                    CoatOfArms coa = Flag.GetRandomCoa();
                    coa.Draw(Flag, pos, symbolSize, new List<Color>() { forbiddenColor });
                    break;

                case Content.SymbolInCorners:
                    // Not applicable for circles
                    break;

                case Content.SymbolsOnEveryTile:
                    Dictionary<Color, Color> symbolColor1Map = new Dictionary<Color, Color>();
                    Dictionary<Color, Color> symbolColor2Map = new Dictionary<Color, Color>();
                    Color symbolColor1;
                    Color symbolColor2;

                    for (int x = 0; x < numCirclesX + 1; x++)
                    {
                        for (int y = 0; y < numCirclesY + 1; y++)
                        {
                            if (DoEarlyStop && isOverlapVertical && y >= EarlyStopAt) continue;
                            if (DoEarlyStop && !isOverlapVertical && x >= EarlyStopAt) continue;

                            Vector2 symbolPos = GetCircleContentPosition(isOverlapVertical, isOverlapReversed, x, y, stepX, stepY, radius);

                            // Color
                            Color circleColor = GetCircleColor(isOverlapVertical, x, y, alternatePatternStep);
                            if (symbolColor1Map.ContainsKey(circleColor)) symbolColor1 = symbolColor1Map[circleColor];
                            else
                            {
                                symbolColor1 = Flag.GetRandomColor(circleColor);
                                symbolColor1Map.Add(circleColor, symbolColor1);
                            }
                            if(symbolColor2Map.ContainsKey(symbolColor1)) symbolColor2 = symbolColor2Map[symbolColor1];
                            else
                            {
                                symbolColor2 = Flag.GetRandomColor(symbolColor1);
                                symbolColor2Map.Add(symbolColor1, symbolColor2);
                            }

                            // Draw
                            symbol.Draw(symbolPos, symbolSize, 0f, symbolColor1, symbolColor2);
                        }
                    }
                    break;

                case Content.AlternatingSymbols:
                    int alternatePattern = R.Range(2, 3);
                    symbolColor1Map = new Dictionary<Color, Color>();
                    symbolColor2Map = new Dictionary<Color, Color>();

                    for (int x = 0; x < numCirclesX + 1; x++)
                    {
                        for (int y = 0; y < numCirclesY + 1; y++)
                        {
                            if (DoEarlyStop && isOverlapVertical && y >= EarlyStopAt) continue;
                            if (DoEarlyStop && !isOverlapVertical && x >= EarlyStopAt) continue;

                            if (isOverlapVertical && y % alternatePattern != 0) continue;
                            if (!isOverlapVertical && x % alternatePattern != 0) continue;

                            Vector2 symbolPos = GetCircleContentPosition(isOverlapVertical, isOverlapReversed, x, y, stepX, stepY, radius);

                            // Color
                            Color circleColor = GetCircleColor(isOverlapVertical, x, y, alternatePatternStep);
                            if (symbolColor1Map.ContainsKey(circleColor)) symbolColor1 = symbolColor1Map[circleColor];
                            else
                            {
                                symbolColor1 = Flag.GetRandomColor(circleColor);
                                symbolColor1Map.Add(circleColor, symbolColor1);
                            }
                            if (symbolColor2Map.ContainsKey(symbolColor1)) symbolColor2 = symbolColor2Map[symbolColor1];
                            else
                            {
                                symbolColor2 = Flag.GetRandomColor(symbolColor1);
                                symbolColor2Map.Add(symbolColor1, symbolColor2);
                            }

                            // Draw
                            symbol.Draw(symbolPos, symbolSize, 0f, symbolColor1, symbolColor2);
                        }
                    }
                    break;
            }

        }

        private Vector2 GetCircleCenter(bool isOverlapVertical, bool isReversed, int x, int y, float stepX, float stepY, float radius)
        {
            float xPos = -radius + (x * stepX);
            float yPos = -radius + (y * stepY);

            if (isOverlapVertical && y % 2 == 1) xPos -= radius;
            if (!isOverlapVertical && x % 2 == 1) yPos -= radius;

            if (isReversed)
            {
                xPos = AreaWidth - xPos;
                yPos = AreaHeight - yPos;
            }

            return new Vector2(xPos, yPos);
        }

        private Vector2 GetCircleContentPosition(bool isOverlapVertical, bool isOverlapReversed, int x, int y, float stepX, float stepY, float radius)
        {
            Vector2 pos = GetCircleCenter(isOverlapVertical, isOverlapReversed, x, y, stepX, stepY, radius);

            // Move position a bit because of overlap
            float moveDistance = radius * 0.3f;
            if (isOverlapVertical && !isOverlapReversed) pos.Y -= moveDistance;
            if (isOverlapVertical && isOverlapReversed) pos.Y += moveDistance;
            if (!isOverlapVertical && !isOverlapReversed) pos.X -= moveDistance;
            if (!isOverlapVertical && isOverlapReversed) pos.X += moveDistance;

            return pos;
        }

        private Color GetCircleColor(bool isOverlapVertical, int x, int y, int alternatePatternStep)
        {
            Color color = CheckersColor[0];
            if (isOverlapVertical && y % 2 == 1) color = CheckersColor[1];
            if (!isOverlapVertical && x % 2 == 1) color = CheckersColor[1];
            if (isOverlapVertical && ChosenColorScheme == ColorScheme.AlternatingPlus && y % alternatePatternStep == 1) color = CheckersColor[2];
            if (!isOverlapVertical && ChosenColorScheme == ColorScheme.AlternatingPlus && x % alternatePatternStep == 1) color = CheckersColor[2];

            
            if (DoEarlyStop)
            {
                if (isOverlapVertical && y >= EarlyStopAt && x % 2 == 0)
                {
                    color = CheckersColor[2];
                }
                if (!isOverlapVertical && x >= EarlyStopAt && y % 2 == 0)
                {
                    color = CheckersColor[2];
                }
            }
            

            return color;
        }

        #endregion
    }
}
