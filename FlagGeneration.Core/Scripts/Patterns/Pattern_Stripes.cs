using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class Pattern_Stripes : FlagMainPattern
    {
        private Dictionary<int, int> NumStripesProbabilities = new Dictionary<int, int>()
        {
            {2, 40 },
            {3, 50 },
            {4, 15 },
            {5, 28 },
            {6, 5 },
            {7, 10 },
            {9, 8 },
            {11, 5},
            {13, 8},
            {15, 3},
        };

        public enum StripeDirectionType
        {
            Horizontal,
            Vertical
        }
        private Dictionary<StripeDirectionType, int> StripeDirectionProbabilities = new Dictionary<StripeDirectionType, int>()
        {
            {StripeDirectionType.Horizontal, 60 },
            {StripeDirectionType.Vertical, 40 }
        };

        private enum StripeColorScheme
        {
            AllDifferent,
            Alternating,
            Symmetrical
        }
        private Dictionary<StripeColorScheme, int> StripeColorSchemeProbabilities = new Dictionary<StripeColorScheme, int>()
        {
            {StripeColorScheme.AllDifferent, 15 },
            {StripeColorScheme.Alternating, 35 },
            {StripeColorScheme.Symmetrical, 50 }
        };

        public enum OverlayType
        {
            None,
            LeftTriangle,
            TopLeftRect,
            Antigua
        }
        private Dictionary<OverlayType, int> OverlaysProbabilities = new Dictionary<OverlayType, int>()
        {
            {OverlayType.None, 110 },
            {OverlayType.TopLeftRect, 50 },
            {OverlayType.LeftTriangle, 40 },
            {OverlayType.Antigua, 5 }
        };

        public enum MainStripeLocation
        {
            Center,
            FirstStripe,
            LastStripe,
        }
        private Dictionary<MainStripeLocation, int> MainStripeLocations = new Dictionary<MainStripeLocation, int>()
        {
            { MainStripeLocation.Center, 70 },
            { MainStripeLocation.FirstStripe, 32 },
            { MainStripeLocation.LastStripe, 8 },
        };

        private enum NoOverlayContentLocation
        {
            MainStripe,
            AreaCenter,
        }
        private Dictionary<NoOverlayContentLocation, int> NoOverlayContentLocations = new Dictionary<NoOverlayContentLocation, int>()
        {
            { NoOverlayContentLocation.MainStripe, 100 },   // Main stripe is filled with content
            { NoOverlayContentLocation.AreaCenter, 50 },   // Center of pattern area has content
        };

        private enum NoOverlayContentType
        {
            None,
            SymbolLine,
            CoatOfArms,
        }
        private Dictionary<NoOverlayContentType, int> NoOverlayContentTypes = new Dictionary<NoOverlayContentType, int>()
        {
            { NoOverlayContentType.None, 100 }, // No content
            { NoOverlayContentType.SymbolLine, 100 }, // A line of identical symbols on NoOverlayContentLocation
            { NoOverlayContentType.CoatOfArms, 100 }, // Coat of arms on NoOverlayContentLocation
        };

        private const float WIDE_MAIN_STRIPE_CHANCE = 0.35f;

        private const float FIRST_LAND_MAIN_STRIPE_COVERS_HALF_CHANCE = 0.8f; // Chance that if the main stripe is first or last, it covers exactly 50% of the flag.
        private const float MIN_WIDE_MAIN_STRIPE_SIZE = 0.2f;
        private const float MAX_WIDE_MAIN_STRIPE_SIZE = 0.8f;
        private const float WIDE_MAIN_STRIPE_MIN_DIFFERENCE = 0.15f; // A wide main stripe needs a relative size that is at least this far apart from the average size of other stripes (only for first and last)

        private const float RANDOM_OTHER_STRIPES_SIZE_CHANCE_5 = 0.5f; // Chance that the other stripes get randomized sizes a bit when there is a wide mid main stripe with 5 stripes
        private const float RANDOM_OTHER_STRIPES_SIZE_CHANCE = 0.15f; // Chance that the other stripes get randomized sizes a bit when there is a wide main stripe
        private const float MIN_STRIPE_SIZE = 0.02f; // Minimum relative size of a stripe (0-1)

        // Overlays
        private const int MAIN_STRIPE_SYMBOLS_MIN_AMOUNT = 2;
        private const int MAIN_STRIPE_SYMBOLS_MAX_AMOUNT = 5;
        private const float COA_MIN_SIZE = 0.22f;
        private const float MAIN_STRIPE_COA_OFFSET_CHANCE = 0.25f; // % chance that the coat of arms on the main stripe is not in the center
        private const float MAIN_STRIPE_COA_OFFSET_MIN = FlagGenerator.FLAG_WIDTH / 12f; // absolute minimum offset the coat of arms can have when offset is applied
        private const float MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN = FlagGenerator.FLAG_WIDTH / 48f; // absolute minimum margin to the flag edge the coat of arms must have when offset is applied
        private const float MAIN_STRIPE_COA_OFFSET_LEFT_CHANCE = 0.75f; // % chance that an offset applied to the coat of arms on horizontal stripes is to the left
        private const float MAIN_STRIPE_COA_OFFSET_UP_CHANCE = 0.75f; // % chance that an offset applied to the coat of arms on vertical stripes is to the top
        private const float MAIN_STRIPE_COA_BIG_CHANCE = 0.3f; // % chance that the coat of arms covers adjacent stripes of main stripe as well

        private const float TOP_LEFT_RECT_CONTENT_CHANCE = 0.7f; // % Chance that top left rect overlay is filled with some content
        private const float TOP_LEFT_RECT_HAS_STRIPE_COLOR_CHANCE = 0.3f; // % that top left rect overlay has the same color as a stripe (only applicable on alternating colors with many stripes)

        private const float LEFT_TRIANGLE_MIN_WIDTH = 0.2f; // Relative to flag width
        private const float LEFT_TRIANGLE_MAX_WIDTH = 0.6f; // Relative to flag width
        private const float LEFT_TRIANGLE_FULL_WIDTH_CHANCE = 0.15f;
        private const float LEFT_INNER_TRIANGLE_CHANCE = 0.2f; // Chance that an inner triangle appears (like East Timor)
        private const float LEFT_INNER_TRIANGLE_UNIQUE_COLOR_CHANCE = 0.6f; // Chance that an inner triangle has a unique color
        private const float LEFT_INNER_TRIANGLE_ALL_POINTS_OFFSET_CHANCE = 0.5f; // Chance that the inner triangle has all points offset of the outer triangle instead of just the point to the right
        private const float LEFT_TRIANGLE_COA_CHANCE = 0.5f;

        private const float ANTIGUA_COA_CHANCE = 0.5f;

        // Active values
        public StripeDirectionType StripeDirection;

        public int NumStripes;
        public bool EvenStripes;

        public float[] StripeSizesRel; // Relative size of each stripe (0-1)
        public float[] StripeSizesAbs; // Absolute size of each stripe (px)

        private StripeColorScheme ColorScheme;
        public Color[] StripeColors;

        public MainStripeLocation ChosenMainStripeLocation;
        public bool HasWideMainStripe;

        private NoOverlayContentLocation ChosenNoOverlayContentLocation;
        private NoOverlayContentType ChosenNoOverlayContentType;

        public Pattern_Stripes(Flag flag) : base(flag) { }

        protected override void DoApply()
        {
            NumStripes = NumStripesProbabilities.GetWeightedRandomElement(R);

            StripeColors = new Color[NumStripes];

            StripeDirection = StripeDirectionProbabilities.GetWeightedRandomElement(R);
            EvenStripes = NumStripes % 2 == 0;

            ColorScheme = GetStripleColorScheme();
            FlagGenerator.DebugMessage("Stripe color scheme: " + ColorScheme.ToString());
            // Get stripe colors
            if (ColorScheme == StripeColorScheme.Alternating) // Alternating colored stripes
            {
                Color c1 = Flag.GetRandomColor();
                Color c2 = Flag.GetRandomColor(c1);
                for (int i = 0; i < NumStripes; i++)
                {
                    StripeColors[i] = i % 2 == 0 ? c1 : c2;
                }
            }
            else if (ColorScheme == StripeColorScheme.Symmetrical) // Symmetrical colored stripes
            {
                for (int i = 0; i < NumStripes; i++)
                {
                    if (i < (NumStripes + 1) / 2) StripeColors[i] = Flag.GetRandomColor(StripeColors.Where(x => !x.IsEmpty).ToList());
                    else StripeColors[i] = StripeColors[NumStripes - 1 - i];
                }
            }
            else if(ColorScheme == StripeColorScheme.AllDifferent)  // All stripes different color
            {
                for (int i = 0; i < NumStripes; i++)
                {
                    StripeColors[i] = Flag.GetRandomColor(StripeColors.Where(x => !x.IsEmpty).ToList());
                }
            }
            else throw new Exception("StripeColorScheme not handled");

            // Stripe sizes
            StripeSizesRel = new float[NumStripes]; // Stripe sizes (0-1)

            // Set location of main stripe
            ChosenMainStripeLocation = MainStripeLocations.GetWeightedRandomElement(R);
            HasWideMainStripe = R.Check(WIDE_MAIN_STRIPE_CHANCE);
            if (ChosenMainStripeLocation == MainStripeLocation.Center && HasWideMainStripe) HasWideMainStripe = false; // Can't have a wide center stripe on even amount of stripes
            FlagGenerator.DebugMessage("ChosenMainStripeLocation: " + ChosenMainStripeLocation.ToString() + ", MainStripeIsWide: " + HasWideMainStripe);

            if (HasWideMainStripe)
            {
                float mainStripeSize = R.Range(MIN_WIDE_MAIN_STRIPE_SIZE, MAX_WIDE_MAIN_STRIPE_SIZE);
                float avgOtherStripeSize = (1f - mainStripeSize) / (NumStripes - 1);
                bool randomizeOtherStripes = R.Check(RANDOM_OTHER_STRIPES_SIZE_CHANCE);

                switch (ChosenMainStripeLocation)
                {
                    case MainStripeLocation.Center:
                        if (EvenStripes) throw new Exception("Can't have a wide center stripe on even amount of stripes");

                        // Apply wide center stripe
                        float otherStripesSize = (1f - mainStripeSize) / (NumStripes - 1);
                        for (int i = 0; i < NumStripes; i++)
                        {
                            if (i == NumStripes / 2) StripeSizesRel[i] = mainStripeSize;
                            else StripeSizesRel[i] = otherStripesSize;
                        }

                        // Chance to randomize other stripe sizes a bit
                        if (NumStripes == 5) randomizeOtherStripes = R.Check(RANDOM_OTHER_STRIPES_SIZE_CHANCE_5);
                        if (randomizeOtherStripes)
                        {
                            float sumStripeSizePerSide = (1f - mainStripeSize) / 2f; // Sum of all stripes on each side of the mid stripe
                            int numStripesPerSide = (NumStripes - 1) / 2; // Amount of stripes on each side of the mid stripe
                            float[] randomizedSizes = GenerateRandomStripeSizes(sumStripeSizePerSide, numStripesPerSide, MIN_STRIPE_SIZE);
                            for (int i = 0; i < numStripesPerSide; i++)
                            {
                                StripeSizesRel[i] = randomizedSizes[i];
                                StripeSizesRel[NumStripes - 1 - i] = randomizedSizes[i];
                            }
                        }
                        break;

                    case MainStripeLocation.FirstStripe:
                        if (NumStripes > 2 && R.Check(FIRST_LAND_MAIN_STRIPE_COVERS_HALF_CHANCE)) mainStripeSize = 0.5f; // Cover exactly half of area

                        // Validate that main stripe size is different enough from others
                        if (Math.Abs(mainStripeSize - avgOtherStripeSize) < WIDE_MAIN_STRIPE_MIN_DIFFERENCE)
                        {
                            if (mainStripeSize > avgOtherStripeSize) mainStripeSize += WIDE_MAIN_STRIPE_MIN_DIFFERENCE / 2;
                            else mainStripeSize -= WIDE_MAIN_STRIPE_MIN_DIFFERENCE / 2;
                        }

                        avgOtherStripeSize = (1f - mainStripeSize) / (NumStripes - 1); // recalculate since mainStripeSize may have changed

                        StripeSizesRel[0] = mainStripeSize;

                        if (randomizeOtherStripes)
                        {
                            float[] randomizedSizes = GenerateRandomStripeSizes(1f - mainStripeSize, NumStripes - 1, MIN_STRIPE_SIZE);
                            for (int i = 1; i < NumStripes; i++) StripeSizesRel[i] = randomizedSizes[i - 1];
                        }
                        else
                        {
                            for (int i = 1; i < NumStripes; i++) StripeSizesRel[i] = avgOtherStripeSize;
                        }
                        break;

                    case MainStripeLocation.LastStripe:
                        if (NumStripes > 2 && R.Check(FIRST_LAND_MAIN_STRIPE_COVERS_HALF_CHANCE)) mainStripeSize = 0.5f; // Cover exactly half of area

                        // Validate that main stripe size is different enough from others
                        if (Math.Abs(mainStripeSize - avgOtherStripeSize) < WIDE_MAIN_STRIPE_MIN_DIFFERENCE)
                        {
                            if (mainStripeSize > avgOtherStripeSize) mainStripeSize += WIDE_MAIN_STRIPE_MIN_DIFFERENCE / 2;
                            else mainStripeSize -= WIDE_MAIN_STRIPE_MIN_DIFFERENCE / 2;
                        }

                        avgOtherStripeSize = (1f - mainStripeSize) / (NumStripes - 1); // recalculate since mainStripeSize may have changed

                        StripeSizesRel[NumStripes - 1] = mainStripeSize;

                        if (randomizeOtherStripes)
                        {
                            float[] randomizedSizes = GenerateRandomStripeSizes(1f - mainStripeSize, NumStripes - 1, MIN_STRIPE_SIZE);
                            for (int i = 0; i < NumStripes - 1; i++) StripeSizesRel[i] = randomizedSizes[i];
                        }
                        else
                        {
                            for (int i = 0; i < NumStripes - 1; i++) StripeSizesRel[i] = avgOtherStripeSize;
                        }
                        break;
                }

                FlagGenerator.DebugMessage("MainStripeSize: " + mainStripeSize);
            }

            else // All stripes have equal size
            {
                for (int i = 0; i < NumStripes; i++) StripeSizesRel[i] = 1f / NumStripes;
            }

            StripeSizesAbs = new float[NumStripes];
            for (int i = 0; i < NumStripes; i++)
            {
                StripeSizesAbs[i] = StripeSizesRel[i] * (StripeDirection == StripeDirectionType.Horizontal ? AreaHeight : AreaWidth);
            }

            FlagGenerator.DebugMessage("Stripe sizes: Rel: " + StripeSizesRel.ToList().DebugList() + ", Abs: " + StripeSizesAbs.ToList().DebugList());

            // Draw stripes
            float curRel = 0;
            for(int i = 0; i < NumStripes; i++)
            {
                float stripeSize = StripeSizesRel[i];

                float x = StripeDirection == StripeDirectionType.Horizontal ? AreaX : curRel * AreaWidth;
                float y = StripeDirection == StripeDirectionType.Horizontal ? curRel * AreaHeight : AreaY;
                float w = StripeDirection == StripeDirectionType.Horizontal ? AreaWidth : AreaWidth * stripeSize;
                float h = StripeDirection == StripeDirectionType.Horizontal ? AreaHeight * stripeSize : AreaHeight;

                Flag.DrawRectangle(x, y, w, h, StripeColors[i]);
                curRel += stripeSize;
            }

            // Overlay
            DrawOverlay(StripeColors, StripeSizesRel);
        }

        #region Color Scheme

        private StripeColorScheme GetStripleColorScheme()
        {
            Dictionary<StripeColorScheme, int> candidates = StripeColorSchemeProbabilities.Where(x => CanApplyColorScheme(x.Key)).ToDictionary(x => x.Key, x => x.Value);
            return candidates.GetWeightedRandomElement(R);
        }
        private bool CanApplyColorScheme(StripeColorScheme colorScheme)
        {
            switch (colorScheme)
            {
                case StripeColorScheme.AllDifferent:
                    if (NumStripes > 6) return false;
                    return true;

                case StripeColorScheme.Alternating:
                    return true;

                case StripeColorScheme.Symmetrical:
                    if (EvenStripes) return false;
                    if (NumStripes > 7) return false;
                    return true;

                default:
                    throw new Exception("StripeColorScheme not handled");
            }
        }

        #endregion

        #region Overlay

        /// <summary>
        /// Choses and draws an overlay
        /// </summary>
        private void DrawOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            switch (GetOverlayType())
            {
                case OverlayType.None:
                    DrawNoOverlay(stripeColors, stripeSizes);
                    break;

                case OverlayType.TopLeftRect:
                    DrawTopLeftRectOverlay(stripeColors, stripeSizes);
                    break;

                case OverlayType.LeftTriangle:
                    DrawLeftTriangleOverlay(stripeColors, stripeSizes);
                    break;

                case OverlayType.Antigua:
                    DrawAntiguaOverlay(stripeColors, stripeSizes);
                    break;
            }
        }

        #region No Overlay

        /// <summary>
        /// Draws no overlay but can apply content to the main stripe.
        /// </summary>
        private void DrawNoOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            ChosenNoOverlayContentType = NoOverlayContentTypes.GetWeightedRandomElement(R);
            ChosenNoOverlayContentLocation = NoOverlayContentLocations.GetWeightedRandomElement(R);

            FlagGenerator.DebugMessage("No overlay on stripe pattern --> content type: " + ChosenNoOverlayContentType + ", content location: " + ChosenNoOverlayContentLocation);

            switch(ChosenNoOverlayContentType)
            {
                case NoOverlayContentType.None:
                    break;

                case NoOverlayContentType.SymbolLine:
                    DrawNoOverlaySymbolLine();
                    break;

                case NoOverlayContentType.CoatOfArms:
                    DrawNoOverlayCoatOfArms();
                    break;
            }
        }

        private void DrawNoOverlaySymbolLine()
        {
            int numSymbols = R.Range(MAIN_STRIPE_SYMBOLS_MIN_AMOUNT, MAIN_STRIPE_SYMBOLS_MAX_AMOUNT);
            float maxSymbolSizeByAmount = 1f / (numSymbols + 1);

            // Identify the stripes covered by the symbols
            List<int> coveredStripedIndices = new List<int>();
            float forcedSymbolSizeRel = -1f;
            switch(ChosenNoOverlayContentLocation)
            {
                case NoOverlayContentLocation.MainStripe:
                    if (ChosenMainStripeLocation == MainStripeLocation.FirstStripe) coveredStripedIndices.Add(0);
                    else if (ChosenMainStripeLocation == MainStripeLocation.LastStripe) coveredStripedIndices.Add(NumStripes - 1);
                    else if (ChosenMainStripeLocation == MainStripeLocation.Center)
                    {
                        coveredStripedIndices.Add(NumStripes / 2);
                        if (EvenStripes) coveredStripedIndices.Add(NumStripes / 2 - 1);
                    }
                    else throw new Exception("MainStripeLocation " + ChosenMainStripeLocation.ToString() + " not handled");
                    break;

                case NoOverlayContentLocation.AreaCenter:
                    forcedSymbolSizeRel = R.Range(0.1f, maxSymbolSizeByAmount);
                    float symbolCoverStart = 0.5f - forcedSymbolSizeRel / 2f;
                    float symbolCoverEnd = 0.5f + forcedSymbolSizeRel / 2f;
                    float sizeAcc = 0f;
                    for (int i = 0; i < NumStripes; i++)
                    {
                        sizeAcc += StripeSizesRel[i];
                        if (sizeAcc > symbolCoverStart && sizeAcc < symbolCoverEnd)
                        {
                            if (!coveredStripedIndices.Contains(i)) coveredStripedIndices.Add(i);
                            if (i < NumStripes - 1) coveredStripedIndices.Add(i + 1);
                        }
                    }
                    break;

                default:
                    throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
            }
            FlagGenerator.DebugMessage("Covered stripes: " + coveredStripedIndices.DebugList());

            // Symbol size
            float symbolRelSize;
            if (forcedSymbolSizeRel != -1f) symbolRelSize = forcedSymbolSizeRel;
            else
            {
                float sumStripeSizes = 0f;
                foreach(int index in coveredStripedIndices) sumStripeSizes += StripeSizesRel[index];
                float minSymbolRelSize = Math.Min(sumStripeSizes, 0.1f);
                float maxSymbolRelSize = Math.Min(sumStripeSizes, maxSymbolSizeByAmount);
                symbolRelSize = R.Range(minSymbolRelSize, maxSymbolRelSize);
            }

            // Symbol colors
            List<Color> forbiddenPrimaryColors = new List<Color>();
            foreach (int index in coveredStripedIndices)
            {
                if (!forbiddenPrimaryColors.Contains(StripeColors[index])) forbiddenPrimaryColors.Add(StripeColors[index]);
            }
            Color symbolColor1 = Flag.GetRandomColor(forbiddenPrimaryColors);
            Color symbolColor2 = Flag.GetRandomColor(symbolColor1);

            // Draw symbols
            Symbol symbol = Flag.GetRandomSymbol();
            float relStepSize = 1f / (numSymbols + 1);
            for (int i = 0; i < numSymbols; i++)
            {
                float x, y;
                if (StripeDirection == StripeDirectionType.Horizontal)
                {
                    x = (i + 1) * relStepSize * AreaWidth;

                    switch (ChosenNoOverlayContentLocation)
                    {
                        case NoOverlayContentLocation.MainStripe:
                            if (ChosenMainStripeLocation == MainStripeLocation.FirstStripe) y = StripeSizesAbs[0] / 2f;
                            else if (ChosenMainStripeLocation == MainStripeLocation.LastStripe) y = AreaHeight - (StripeSizesAbs[NumStripes - 1] / 2f);
                            else if (ChosenMainStripeLocation == MainStripeLocation.Center) y = AreaCenter.Y;
                            else throw new Exception("MainStripeLocation " + ChosenMainStripeLocation.ToString() + " not handled");
                            break;

                        case NoOverlayContentLocation.AreaCenter:
                            y = AreaCenter.Y;
                            break;

                        default:
                            throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
                    }
                }
                else
                {
                    y = (i + 1) * relStepSize * AreaHeight;

                    switch (ChosenNoOverlayContentLocation)
                    {
                        case NoOverlayContentLocation.MainStripe:
                            if (ChosenMainStripeLocation == MainStripeLocation.FirstStripe) x = StripeSizesAbs[0] / 2f;
                            else if (ChosenMainStripeLocation == MainStripeLocation.LastStripe) x = AreaWidth - (StripeSizesAbs[NumStripes - 1] / 2f);
                            else if (ChosenMainStripeLocation == MainStripeLocation.Center) x = AreaCenter.X;
                            else throw new Exception("MainStripeLocation " + ChosenMainStripeLocation.ToString() + " not handled");
                            break;

                        case NoOverlayContentLocation.AreaCenter:
                            x = AreaCenter.X;
                            break;

                        default:
                            throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
                    }
                }

                Vector2 position = new Vector2(x, y);
                symbol.Draw(position, StripeDirection == StripeDirectionType.Horizontal ? symbolRelSize * AreaHeight : symbolRelSize * AreaHeight, 0, symbolColor1, symbolColor2);
            }
        }

        private void DrawNoOverlayCoatOfArms()
        {
            // Chance that coa also covers adjacent stripes of ChosenMainStripeLocation
            bool coversAdjacentStripes = R.Check(MAIN_STRIPE_COA_BIG_CHANCE);
            if (HasWideMainStripe && ChosenNoOverlayContentLocation == NoOverlayContentLocation.MainStripe && (ChosenMainStripeLocation == MainStripeLocation.FirstStripe || ChosenMainStripeLocation == MainStripeLocation.LastStripe))
                coversAdjacentStripes = false; // If coat of arms is on a wide first or last stripe, it cannot cover adjacent stripe (looks weird)

            // Identify the stripes covered by the symbols
            List<int> coveredStripedIndices = new List<int>();
            float forcedCoaSizeAbs = -1f;
            switch (ChosenNoOverlayContentLocation)
            {
                case NoOverlayContentLocation.MainStripe:
                    if (ChosenMainStripeLocation == MainStripeLocation.FirstStripe)
                    {
                        coveredStripedIndices.Add(0);
                        if (coversAdjacentStripes) coveredStripedIndices.Add(1);
                    }
                    else if (ChosenMainStripeLocation == MainStripeLocation.LastStripe)
                    {
                        coveredStripedIndices.Add(NumStripes - 1);
                        if (coversAdjacentStripes) coveredStripedIndices.Add(NumStripes - 2);
                    }
                    else if (ChosenMainStripeLocation == MainStripeLocation.Center)
                    {
                        coveredStripedIndices.Add(NumStripes / 2);
                        if (EvenStripes) coveredStripedIndices.Add(NumStripes / 2 - 1);

                        if(coversAdjacentStripes)
                        {
                            if (EvenStripes)
                            {
                                if (NumStripes > 2)
                                {
                                    coveredStripedIndices.Add(NumStripes / 2 - 2);
                                    coveredStripedIndices.Add(NumStripes / 2 + 1);
                                }
                            }
                            else
                            {
                                coveredStripedIndices.Add(NumStripes / 2 - 1);
                                coveredStripedIndices.Add(NumStripes / 2 + 1);
                            }
                        }
                    }
                    else throw new Exception("MainStripeLocation " + ChosenMainStripeLocation.ToString() + " not handled");
                    break;

                case NoOverlayContentLocation.AreaCenter:
                    float forcedCoaSizeRel = R.Range(COA_MIN_SIZE, 0.9f); // of area height
                    forcedCoaSizeAbs = forcedCoaSizeRel * AreaHeight;
                    float coaSizeRel = StripeDirection == StripeDirectionType.Horizontal ? forcedCoaSizeRel : (forcedCoaSizeRel * (AreaHeight / AreaWidth));
                    float symbolCoverStart = 0.5f - coaSizeRel / 2f;
                    float symbolCoverEnd = 0.5f + coaSizeRel / 2f;
                    float sizeAcc = 0f;
                    for (int i = 0; i < NumStripes; i++)
                    {
                        sizeAcc += StripeSizesRel[i];
                        if (sizeAcc > symbolCoverStart && sizeAcc < symbolCoverEnd)
                        {
                            if (!coveredStripedIndices.Contains(i)) coveredStripedIndices.Add(i);
                            if (i < NumStripes - 1) coveredStripedIndices.Add(i + 1);
                        }
                    }
                    break;

                default:
                    throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
            }
            FlagGenerator.DebugMessage("Covers adjacent stripes: " + coversAdjacentStripes + ", Covered stripes: " + coveredStripedIndices.DebugList());

            // Size
            if (forcedCoaSizeAbs != -1f) Flag.CoatOfArmsSize = forcedCoaSizeAbs;
            else
            {
                float sumStripeSizes = 0f;
                foreach (int index in coveredStripedIndices) sumStripeSizes += StripeSizesRel[index];
                float minRelSize = Math.Min(sumStripeSizes, COA_MIN_SIZE);
                float maxRelSize = sumStripeSizes;
                float relSize = R.Range(minRelSize, maxRelSize);
                Flag.CoatOfArmsSize = StripeDirection == StripeDirectionType.Horizontal ? relSize * AreaHeight : relSize * AreaWidth;
                Flag.CoatOfArmsSize = Math.Min(AreaHeight, Flag.CoatOfArmsSize); // safeguard so coa is never bigger than area height
                Flag.CoatOfArmsSize *= 0.9f;
            }

            // Colors
            Flag.CoatOfArmsForbiddenColors = coveredStripedIndices.Select(x => StripeColors[x]).ToList();

            // Position
            Flag.CoatOfArmsPosition = AreaCenter;
            if (StripeDirection == StripeDirectionType.Horizontal)
            {
                Flag.CoatOfArmsPosition.X = AreaCenter.X;

                switch (ChosenNoOverlayContentLocation)
                {
                    case NoOverlayContentLocation.MainStripe:
                        if (ChosenMainStripeLocation == MainStripeLocation.Center) Flag.CoatOfArmsPosition.Y = AreaCenter.Y;
                        else
                        {
                            // Position based on covered stripes (can vary with "coversAdjacentStripes" so we generalize it)
                            float yAcc = 0f;
                            float startY = -1f;
                            float sizeY = 0f;
                            for(int i = 0; i < NumStripes; i++)
                            {
                                if (coveredStripedIndices.Contains(i) && startY == -1f) startY = yAcc;
                                yAcc += StripeSizesAbs[i];
                                if (coveredStripedIndices.Contains(i)) sizeY += StripeSizesAbs[i];
                            }

                            Flag.CoatOfArmsPosition.Y = startY + (sizeY / 2);
                        }
                        break;

                    case NoOverlayContentLocation.AreaCenter:
                        Flag.CoatOfArmsPosition.Y = AreaCenter.Y;
                        break;

                    default:
                        throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
                }
            }
            else
            {
                Flag.CoatOfArmsPosition.Y = AreaCenter.Y;

                switch (ChosenNoOverlayContentLocation)
                {
                    case NoOverlayContentLocation.MainStripe:
                        if (ChosenMainStripeLocation == MainStripeLocation.Center) Flag.CoatOfArmsPosition.X = AreaCenter.X;
                        else
                        {
                            // Position based on covered stripes (can vary with "coversAdjacentStripes" so we generalize it)
                            float xAcc = 0f;
                            float startX = -1f;
                            float sizeX = 0f;
                            for (int i = 0; i < NumStripes; i++)
                            {
                                if (coveredStripedIndices.Contains(i) && startX == -1f) startX = xAcc;
                                xAcc += StripeSizesAbs[i];
                                if (coveredStripedIndices.Contains(i)) sizeX += StripeSizesAbs[i];
                            }

                            Flag.CoatOfArmsPosition.X = startX + (sizeX / 2);
                        }
                        break;

                    case NoOverlayContentLocation.AreaCenter:
                        Flag.CoatOfArmsPosition.X = AreaCenter.X;
                        break;

                    default:
                        throw new Exception("NoOverlayContentLocation not handled: " + ChosenNoOverlayContentLocation.ToString());
                }
            }


            bool applyOffset = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_CHANCE;
            if (applyOffset && StripeDirection == StripeDirectionType.Horizontal) // Offset on horizontal stripes
            {
                float minOffset = MAIN_STRIPE_COA_OFFSET_MIN;
                float maxOffset = (AreaWidth / 2) - (Flag.CoatOfArmsSize / 2) - MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN;
                float offset = R.Range(minOffset, maxOffset);
                if (minOffset > maxOffset) offset = maxOffset;

                bool offsetToLeft = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_LEFT_CHANCE;
                if (offsetToLeft) Flag.CoatOfArmsPosition.X -= offset;
                else Flag.CoatOfArmsPosition.X += offset;
            }
            if (applyOffset && StripeDirection == StripeDirectionType.Vertical) // Offset on vertical stripes
            {
                float minOffset = MAIN_STRIPE_COA_OFFSET_MIN;
                float maxOffset = (AreaHeight / 2) - (Flag.CoatOfArmsSize / 2) - MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN;
                float offset = (minOffset > maxOffset) ? maxOffset : R.Range(minOffset, maxOffset);

                bool offsetToLeft = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_UP_CHANCE;
                if (offsetToLeft) Flag.CoatOfArmsPosition.Y -= offset;
                else Flag.CoatOfArmsPosition.Y += offset;
            }

            // Apply
            Flag.ApplyCoatOfArms();
        }

        #endregion

        /// <summary>
        /// Draws an overlay with a rectangle in the top left corner (like USA, Liberia, Togo)
        /// </summary>
        private void DrawTopLeftRectOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            List<Color> forbiddenColors = new List<Color>();
            for (int i = 0; i <= NumStripes / 2; i++) forbiddenColors.Add(stripeColors[i]); // Disallow stripe colors for overay
            Color rectColor = Flag.GetRandomColor(forbiddenColors);

            // Chance that the rectangle has the same color as a stripe (only applicable on alternating colors with many stripes)
            if (ColorScheme == StripeColorScheme.Alternating && NumStripes >= 6 && R.NextDouble() < TOP_LEFT_RECT_HAS_STRIPE_COLOR_CHANCE)
            {
                rectColor = R.NextDouble() < 0.5f ? StripeColors[0] : StripeColors[1];
            }

            float rectHeight = AreaHeight * 0.5f;
            float rectWidth = AreaWidth * 0.5f;

            // Adjust size if stripes are uneven
            if (!EvenStripes)
            {
                // Calculate how many stripes the rectangle should cover
                int numStripesToCover = (NumStripes / 2);
                if (R.NextDouble() < 0.5f) numStripesToCover += 1; // Randomly include the middle stripe in the height calculation

                // Calculate size
                if (StripeDirection == StripeDirectionType.Horizontal)
                {
                    rectHeight = 0;
                    for (int i = 0; i < numStripesToCover; i++) rectHeight += stripeSizes[i] * AreaHeight;
                }
                else // Vertical
                {
                    rectWidth = 0;
                    for (int i = 0; i < numStripesToCover; i++) rectWidth += stripeSizes[i] * AreaWidth;
                }
            }
            
            Rectangle rect = Flag.DrawRectangle(0, 0, rectWidth, rectHeight, rectColor);

            if (R.NextDouble() < TOP_LEFT_RECT_CONTENT_CHANCE)
            {
                // Fill rectangle
                rect.FillRandomly();
            }
        }

        /// <summary>
        /// Draws an overlay with a triangle on the left edge (like Cuba, Czechia, East Timor)
        /// </summary>
        private void DrawLeftTriangleOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            Color triangleColor = Flag.GetRandomColor(stripeColors.ToList());

            float triangleWidth = R.Range(LEFT_TRIANGLE_MIN_WIDTH, LEFT_TRIANGLE_MAX_WIDTH);
            if (R.NextDouble() < LEFT_TRIANGLE_FULL_WIDTH_CHANCE) triangleWidth = 1f;

            Vector2[] vertices = new Vector2[]
            {
                    new Vector2(0,0), new Vector2(triangleWidth * AreaWidth, AreaHeight/2), new Vector2(0, AreaHeight)
            };
            Flag.DrawPolygon(vertices, triangleColor);

            float coaXPos = (triangleWidth * 0.35f) * AreaWidth; // Set coa position

            // Inner triangle
            if (R.Check(LEFT_INNER_TRIANGLE_CHANCE))
            {
                bool allPointsOffset = R.Check(LEFT_INNER_TRIANGLE_ALL_POINTS_OFFSET_CHANCE);

                Color innerColor = Flag.GetRandomColor(triangleColor);
                if (R.NextDouble() < LEFT_INNER_TRIANGLE_UNIQUE_COLOR_CHANCE) innerColor = Flag.GetRandomUnusedColor();

                float innerTriangleMinWidth = triangleWidth * (allPointsOffset ? 0.75f : 0.5f);
                float innerTriangleMaxWidth = triangleWidth * (allPointsOffset ? 0.95f : 0.9f);
                float innerTriangleWidth = R.Range(innerTriangleMinWidth, innerTriangleMaxWidth);
                List<Vector2> innerVertices;

                if (allPointsOffset)
                {
                    float innerOffsetAbs = ((triangleWidth - innerTriangleWidth) * AreaWidth);
                    innerVertices = new List<Vector2>() { new Vector2(AreaX - innerOffsetAbs, AreaY), new Vector2(innerTriangleWidth * AreaWidth, AreaHeight / 2), new Vector2(AreaX - innerOffsetAbs, AreaHeight) };
                }
                else // Timor-Leste style triangle
                    innerVertices = new List<Vector2>() { new Vector2(AreaX, AreaY), new Vector2(innerTriangleWidth * AreaWidth, AreaHeight / 2), new Vector2(AreaX, AreaHeight) };

                Flag.DrawPolygon(innerVertices.ToArray(), innerColor);

                coaXPos = (innerTriangleWidth * 0.35f) * AreaWidth; // Adjust coa position
            }

            // Coa
            if (R.NextDouble() < LEFT_TRIANGLE_COA_CHANCE)
            {
                Flag.CoatOfArmsPosition = new Vector2(coaXPos, AreaHeight / 2);
                float maxCoaSize = Math.Min(AreaHeight * 0.5f, coaXPos * 1.8f);
                float minCoaSize = maxCoaSize * 0.6f;
                Flag.CoatOfArmsSize = R.Range(minCoaSize, maxCoaSize);

                Flag.CoatOfArmsForbiddenColors = new List<Color>() { triangleColor };

                Flag.ApplyCoatOfArms();
            }
        }

        /// <summary>
        /// Draws an overlay consisting of two triangles in the lower corners (like Antigua and Barbuda)
        /// </summary>
        private void DrawAntiguaOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            Color overlayColor = Flag.GetRandomColor(stripeColors.ToList());
            Vector2[] triangle1 = new Vector2[] { new Vector2(0, 0), new Vector2(AreaWidth / 2, AreaHeight), new Vector2(0, AreaHeight) };
            Vector2[] triangle2 = new Vector2[] { new Vector2(AreaWidth, 0), new Vector2(AreaWidth / 2, AreaHeight), new Vector2(AreaWidth, AreaHeight) };
            Flag.DrawPolygon(triangle1, overlayColor);
            Flag.DrawPolygon(triangle2, overlayColor);

            // Coa
            if (R.NextDouble() < ANTIGUA_COA_CHANCE)
            {
                float height = R.Range(0.2f, 0.4f);
                Flag.CoatOfArmsPosition = new Vector2(AreaWidth / 2, height * AreaHeight);
                float minCoaSize = 0.2f * AreaHeight;
                float maxCoaSize = Math.Min(0.5f, height * 2f) * AreaHeight;
                Flag.CoatOfArmsSize = R.Range(minCoaSize, maxCoaSize);

                Flag.CoatOfArmsForbiddenColors = stripeColors.ToList();

                Flag.ApplyCoatOfArms();
            }
        }

        #endregion

        #region Getters and Helpers

        private OverlayType GetOverlayType()
        {
            Dictionary<OverlayType, int> overlayCandidates = OverlaysProbabilities.Where(x => CanApplyOverlayType(x.Key)).ToDictionary(x => x.Key, x => x.Value);
            return overlayCandidates.GetWeightedRandomElement(R);
        }
        private bool CanApplyOverlayType(OverlayType type)
        {
            switch(type)
            {
                case OverlayType.None:
                    return true;

                case OverlayType.LeftTriangle:
                    if (StripeDirection != StripeDirectionType.Horizontal) return false;
                    return true;

                case OverlayType.TopLeftRect:
                    if (HasWideMainStripe) return false;
                    if (StripeDirection == StripeDirectionType.Vertical && NumStripes == 3) return false;
                    return true;

                case OverlayType.Antigua:
                    return true;

                default:
                    throw new Exception("OverlayType not handled");
            }
        }

        /// <summary>
        /// Generates an array of randomized stripe sizes that together sum up to a given total size, ensuring that each stripe is at least the specified minimum size.
        /// </summary>
        /// <param name="totalSize">The total combined size of all stripes.</param>
        /// <param name="numStripes">The number of stripes to generate.</param>
        /// <param name="minStripeSize">The minimum allowed size for any stripe.</param>
        /// <returns>An array of floats representing stripe sizes that sum to totalSize.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the total size is too small to satisfy the minimum size constraint for all stripes.
        /// </exception>
        public static float[] GenerateRandomStripeSizes(float totalSize, int numStripes, float minStripeSize)
        {
            if (numStripes <= 0) throw new ArgumentException("numStripes must be greater than zero.");
            if (minStripeSize * numStripes > totalSize) // Reduce min size if total size is too small
            {
                minStripeSize = totalSize / numStripes;
            }

            float remaining = totalSize - (minStripeSize * numStripes);
            float[] randomWeights = new float[numStripes];
            float totalWeight = 0f;

            // Generate random weights
            Random rand = new Random();
            for (int i = 0; i < numStripes; i++)
            {
                randomWeights[i] = (float)rand.NextDouble();
                totalWeight += randomWeights[i];
            }

            // Distribute remaining size proportionally to random weights
            float[] stripeSizes = new float[numStripes];
            for (int i = 0; i < numStripes; i++)
            {
                float extra = (totalWeight > 0f) ? (randomWeights[i] / totalWeight) * remaining : 0f;
                stripeSizes[i] = minStripeSize + extra;
            }

            return stripeSizes;
        }

        #endregion
    }
}
