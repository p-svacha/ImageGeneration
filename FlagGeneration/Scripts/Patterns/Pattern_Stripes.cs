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
    class Pattern_Stripes : FlagMainPattern
    {
        private Dictionary<int, int> NumStripesProbabilities = new Dictionary<int, int>()
        {
            {2, 50 },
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

        public enum OverlayType
        {
            None,
            LeftTriangle,
            TopLeftRect,
            Antigua
        }
        private Dictionary<OverlayType, int> OverlaysProbabilities = new Dictionary<OverlayType, int>()
        {
            {OverlayType.None, 105 },
            {OverlayType.TopLeftRect, 50 },
            {OverlayType.LeftTriangle, 50 },
            {OverlayType.Antigua, 5 }
        };

        private enum MainStripeContent
        {
            None,
            SymbolLine,
            CoatOfArms,
        }
        private Dictionary<MainStripeContent, int> MainStripeContentProbabilities = new Dictionary<MainStripeContent, int>()
        {
            { MainStripeContent.None, 100 }, // Main stripe is empty
            { MainStripeContent.SymbolLine, 100 }, // Main stripe has a line of identical symbols
            { MainStripeContent.CoatOfArms, 100 }, // Main stripe has a coat of arms
        };

        private const float ALTERNATING_COLORS_CHANCE = 0.6f; // Chance that two colors alternate
        private const float UNEVEN_SYMMETRY_CHANCE = 0.8f; // Chance that colors are symmetrical when there is an uneven amount of stripes

        private const float WIDE_MID_STRIPE_CHANCE = 0.35f;
        private const float MIN_MID_STRIPE_SIZE = 0.2f;
        private const float MAX_MID_STRIPE_SIZE = 0.8f;
        private const float RANDOM_OTHER_STRIPES_SIZE_CHANCE_5 = 0.5f; // Chance that the other stripes get randomized sizes a bit when there is a wide mid stripe with 5 stripes
        private const float RANDOM_OTHER_STRIPES_SIZE_CHANCE_MANY = 0.15f; // Chance that the other stripes get randomized sizes a bit when there is a wide mid stripe with >5 stripes
        private const float MIN_STRIPE_SIZE = 0.02f; // Minimum relative size of a stripe (0-1)

        // Overlays
        private const int MID_STRIPE_SYMBOLS_MIN_AMOUNT = 2;
        private const int MID_STRIPE_SYMBOLS_MAX_AMOUNT = 5;
        private const float MAIN_STRIPE_COA_OFFSET_CHANCE = 0.25f; // % chance that the coat of arms on the main stripe is not in the center
        private const float MAIN_STRIPE_COA_OFFSET_MIN = FlagWidth / 12f; // absolute minimum offset the coat of arms can have when offset is applied
        private const float MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN = FlagWidth / 48f; // absolute minimum margin to the flag edge the coat of arms must have when offset is applied
        private const float MAIN_STRIPE_COA_OFFSET_LEFT_CHANCE = 0.75f; // % chance that an offset applied to the coat of arms on horizontal stripes is to the left
        private const float MAIN_STRIPE_COA_OFFSET_UP_CHANCE = 0.75f; // % chance that an offset applied to the coat of arms on vertical stripes is to the top
        private const float MAIN_STRIPE_COA_BIG_CHANCE = 0.4f; // % chance that the coat of arms covers adjacent stripes of main stripe as well

        private const float TOP_LEFT_RECT_CONTENT_CHANCE = 0.7f; // % Chance that top left rect overlay is filled with some content
        private const float TOP_LEFT_RECT_HAS_STRIPE_COLOR_CHANCE = 0.3f; // % that top left rect overlay has the same color as a stripe (only applicable on alternating colors with many stripes)

        private const float LEFT_TRIANGLE_MIN_WIDTH = 0.2f; // Relative to flag width
        private const float LEFT_TRIANGLE_MAX_WIDTH = 0.6f; // Relative to flag width
        private const float LEFT_TRIANGLE_FULL_WIDTH_CHANCE = 0.15f;
        private const float LEFT_INNER_TRIANGLE_CHANCE = 0.14f; // Chance that an inner triangle appears (like East Timor)
        private const float LEFT_INNER_TRIANGLE_UNIQUE_COLOR_CHANCE = 0.7f; // Chance that an inner triangle has a unique color
        private const float LEFT_TRIANGLE_COA_CHANCE = 0.5f;

        private const float ANTIGUA_COA_CHANCE = 0.5f;

        // Active values
        public int NumStripes;
        public float[] StripeSizes; // Relative size of each stripe (0-1)
        public Color[] StripeColors;
        public bool EvenStripes;
        public bool HasWideMidStripe;
        public StripeDirectionType StripeDirection;

        public override void DoApply()
        {
            NumStripes = NumStripesProbabilities.GetWeightedRandomElement(R);

            StripeColors = new Color[NumStripes];

            StripeDirection = StripeDirectionProbabilities.GetWeightedRandomElement(R);
            EvenStripes = NumStripes % 2 == 0;
            bool alternate = R.NextDouble() < ALTERNATING_COLORS_CHANCE;

            // Get stripe colors
            if (alternate || NumStripes >= 8 || (EvenStripes && NumStripes == 6)) // Alternating colored stripes
            {
                Color c1 = ColorManager.GetRandomColor();
                Color c2 = ColorManager.GetRandomColor(new List<Color>() { c1 });
                for (int i = 0; i < NumStripes; i++)
                    StripeColors[i] = i % 2 == 0 ? c1 : c2;

            }
            else if (!EvenStripes && (R.NextDouble() < UNEVEN_SYMMETRY_CHANCE || NumStripes >= 7)) // Symmetrical colored stripes
            {
                for (int i = 0; i < NumStripes; i++)
                {
                    if (i < (NumStripes + 1) / 2) StripeColors[i] = ColorManager.GetRandomColor(StripeColors.Where(x => x != null).ToList());
                    else StripeColors[i] = StripeColors[NumStripes - 1 - i];
                }
            }
            else // All stripes different color
            {
                for (int i = 0; i < NumStripes; i++)
                {
                    StripeColors[i] = ColorManager.GetRandomColor(StripeColors.Where(x => x != null).ToList());
                }
            }

            StripeSizes = new float[NumStripes]; // Stripe size (0-1)

            // Check if a wide mid stripe should be applied
            if (!EvenStripes && R.NextDouble() < WIDE_MID_STRIPE_CHANCE)
            {
                HasWideMidStripe = true;
                float midStripeSize = RandomRange(MIN_MID_STRIPE_SIZE, MAX_MID_STRIPE_SIZE);
                float otherStripesSize = (1f - midStripeSize) / (NumStripes - 1);
                for (int i = 0; i < NumStripes; i++)
                {
                    if (i == NumStripes / 2) StripeSizes[i] = midStripeSize;
                    else StripeSizes[i] = otherStripesSize;
                }

                // Chance to randomize other stripe sizes a bit
                bool randomizeOtherStripes = R.NextDouble() < (NumStripes == 5 ? RANDOM_OTHER_STRIPES_SIZE_CHANCE_5 : RANDOM_OTHER_STRIPES_SIZE_CHANCE_MANY);
                if (randomizeOtherStripes)
                {
                    float sumStripeSizePerSide = (1f - midStripeSize) / 2f; // Sum of all stripes on each side of the mid stripe
                    int numStripesPerSide = (NumStripes - 1) / 2; // Amount of stripes on each side of the mid stripe
                    float[] randomizedSizes = GenerateRandomStripeSizes(sumStripeSizePerSide, numStripesPerSide, MIN_STRIPE_SIZE);
                    for (int i = 0; i < numStripesPerSide; i++)
                    {
                        StripeSizes[i] = randomizedSizes[i];
                        StripeSizes[NumStripes - 1 - i] = randomizedSizes[i];
                    }
                }

            }
            else
            {
                for (int i = 0; i < NumStripes; i++) StripeSizes[i] = 1f / NumStripes;
            }

            // Draw stripes
            float curRel = 0;
            for(int i = 0; i < NumStripes; i++)
            {
                float stripeSize = StripeSizes[i];
                
                DrawRectangle(
                    StripeDirection == StripeDirectionType.Horizontal ? 0 : curRel * FlagWidth,
                    StripeDirection == StripeDirectionType.Horizontal ? curRel * FlagHeight : 0,
                    StripeDirection == StripeDirectionType.Horizontal ? FlagWidth : FlagWidth * stripeSize,
                    StripeDirection == StripeDirectionType.Horizontal ? FlagHeight * stripeSize : FlagHeight,
                    StripeColors[i]);
                curRel += stripeSize;
            }

            // Overlay
            DrawOverlay(StripeColors, StripeSizes);
        }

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

        /// <summary>
        /// Draws no overlay but can apply content to the main stripe.
        /// </summary>
        private void DrawNoOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            // todo: north korea offset

            MainStripeContent mainStripeContent = MainStripeContentProbabilities.GetWeightedRandomElement(R);

            switch(mainStripeContent)
            {
                case MainStripeContent.SymbolLine:
                    DrawSymbolLineOnMainStripe();
                    break;

                case MainStripeContent.CoatOfArms:
                    DrawCoatOfArmsOnMainStripe();
                    break;
            }
        }

        private void DrawSymbolLineOnMainStripe()
        {
            int numSymbols = RandomRange(MID_STRIPE_SYMBOLS_MIN_AMOUNT, MID_STRIPE_SYMBOLS_MAX_AMOUNT);

            List<Color> candidateColors = new List<Color>();
            foreach (Color c in StripeColors) if (!candidateColors.Contains(c)) candidateColors.Add(c);
            candidateColors.Add(ColorManager.GetRandomColor(new List<Color>() { StripeColors[NumStripes / 2] }));
            if (candidateColors.Contains(StripeColors[NumStripes / 2])) candidateColors.Remove(StripeColors[NumStripes / 2]);
            Color symbolColor = candidateColors[R.Next(0, candidateColors.Count)];
            Color symbolSecondaryColor = ColorManager.GetSecondaryColor(symbolColor, FlagColors);

            float midStripeWidth = StripeSizes[(NumStripes / 2)];
            float minSymbolRelSize = Math.Min(midStripeWidth, 0.1f);
            float maxSymbolRelSize = Math.Min(midStripeWidth, 1f / (numSymbols + 1));
            float symbolRelSize = RandomRange(minSymbolRelSize, maxSymbolRelSize);

            Symbol symbol = GetRandomSymbol();
            float relStepSize = 1f / (numSymbols + 1);
            for (int i = 0; i < numSymbols; i++)
            {
                Vector2 position = new Vector2(StripeDirection == StripeDirectionType.Horizontal ? (i + 1) * relStepSize * FlagWidth : FlagCenter.X, StripeDirection == StripeDirectionType.Horizontal ? FlagCenter.Y : (i + 1) * relStepSize * FlagHeight);
                symbol.Draw(Svg, position, StripeDirection == StripeDirectionType.Horizontal ? symbolRelSize * FlagHeight : symbolRelSize * FlagHeight, 0, symbolColor, symbolSecondaryColor);
            }
        }

        private void DrawCoatOfArmsOnMainStripe()
        {
            // todo: allow all colors on big coa with alternating colors
            // todo: change coa color so it (1. is not a forbidden color, 2. prefers an existing flag color, 3. can also be a new color).

            // Initial forbidden colors
            List<Color> forbiddenCoaColors = EvenStripes ? new List<Color>() { StripeColors[NumStripes / 2 - 1], StripeColors[NumStripes / 2] } : new List<Color>() { StripeColors[NumStripes / 2] };

            // Size
            float coaSizeRel = EvenStripes ? StripeSizes[0] * 2 : StripeSizes[NumStripes / 2];
            if (!EvenStripes && R.NextDouble() < MAIN_STRIPE_COA_BIG_CHANCE) // Chance for covering 3 stripes
            {
                coaSizeRel = StripeSizes[(NumStripes / 2) - 1] + StripeSizes[(NumStripes / 2)] + StripeSizes[(NumStripes / 2) + 1];
                forbiddenCoaColors.Add(StripeColors[(NumStripes / 2) - 1]);
                forbiddenCoaColors.Add(StripeColors[(NumStripes / 2) + 1]);
            }

            CoatOfArmsSize = StripeDirection == StripeDirectionType.Horizontal ? coaSizeRel * FlagHeight : coaSizeRel * FlagWidth;
            CoatOfArmsSize = Math.Min(FlagHeight, CoatOfArmsSize);
            CoatOfArmsSize *= 0.9f;

            // Position
            CoatOfArmsPosition = FlagCenter;
            bool applyOffset = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_CHANCE;
            if (applyOffset && StripeDirection == StripeDirectionType.Horizontal) // Offset on horizontal stripes
            {
                float minOffset = MAIN_STRIPE_COA_OFFSET_MIN;
                float maxOffset = (FlagWidth / 2) - (CoatOfArmsSize / 2) - MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN;
                float offset = RandomRange(minOffset, maxOffset);
                if (minOffset > maxOffset) offset = maxOffset;

                bool offsetToLeft = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_LEFT_CHANCE;
                if (offsetToLeft) CoatOfArmsPosition.X -= offset;
                else CoatOfArmsPosition.X += offset;
            }
            if (applyOffset && StripeDirection == StripeDirectionType.Vertical) // Offset on vertical stripes
            {
                float minOffset = MAIN_STRIPE_COA_OFFSET_MIN;
                float maxOffset = (FlagHeight / 2) - (CoatOfArmsSize / 2) - MAIN_STRIPE_COA_OFFSET_MIN_EDGE_MARGIN;
                float offset = RandomRange(minOffset, maxOffset);
                if (minOffset > maxOffset) offset = maxOffset;

                bool offsetToLeft = R.NextDouble() < MAIN_STRIPE_COA_OFFSET_UP_CHANCE;
                if (offsetToLeft) CoatOfArmsPosition.Y -= offset;
                else CoatOfArmsPosition.Y += offset;
            }

            // Color
            List<Color> candidateColors = new List<Color>();
            foreach (Color c in StripeColors.Except(forbiddenCoaColors)) if (!candidateColors.Contains(c)) candidateColors.Add(c);
            candidateColors.Add(ColorManager.GetRandomColor(forbiddenCoaColors));
            CoatOfArmsPrimaryColor = candidateColors[R.Next(0, candidateColors.Count)];

            ApplyCoatOfArms();
        }

        /// <summary>
        /// Draws an overlay with a rectangle in the top left corner (like USA, Liberia, Togo)
        /// </summary>
        private void DrawTopLeftRectOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            List<Color> forbiddenColors = new List<Color>();
            for (int i = 0; i <= NumStripes / 2; i++) forbiddenColors.Add(stripeColors[i]); // Disallow stripe colors for overay
            Color rectColor = ColorManager.GetRandomColor(forbiddenColors);

            // Chance that the rectangle has the same color as a stripe (only applicable on alternating colors with many stripes)
            if (FlagColors.Count == 2 && NumStripes >= 6 && R.NextDouble() < TOP_LEFT_RECT_HAS_STRIPE_COLOR_CHANCE)
            {
                rectColor = R.NextDouble() < 0.5f ? FlagColors[0] : FlagColors[1];
            }

            float rectHeight = FlagHeight * 0.5f;
            float rectWidth = FlagWidth * 0.5f;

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
                    for (int i = 0; i < numStripesToCover; i++) rectHeight += stripeSizes[i] * FlagHeight;
                }
                else // Vertical
                {
                    rectWidth = 0;
                    for (int i = 0; i < numStripesToCover; i++) rectWidth += stripeSizes[i] * FlagWidth;
                }
            }
            
            Rectangle rect = DrawRectangle(0, 0, rectWidth, rectHeight, rectColor);

            if (R.NextDouble() < TOP_LEFT_RECT_CONTENT_CHANCE)
            {
                // Set content color chances
                Dictionary<Color, int> contentColorChances = new Dictionary<Color, int>();
                foreach (Color c in stripeColors) if (c != rectColor) contentColorChances[c] = 100; // Each stripe color has a chance of 100
                contentColorChances[ColorManager.GetRandomColor(new List<Color>() { rectColor })] = 50; // Set the chance of a random color that is not the square color to 50
                rect.SetContentColors(contentColorChances);

                // Fill rectangle
                rect.FillRandomly();
            }
        }

        /// <summary>
        /// Draws an overlay with a triangle on the left edge (like Cuba, Czechia, East Timor)
        /// </summary>
        private void DrawLeftTriangleOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            Color triangleColor = ColorManager.GetRandomColor(stripeColors.ToList());

            float triangleWidth = RandomRange(LEFT_TRIANGLE_MIN_WIDTH, LEFT_TRIANGLE_MAX_WIDTH);
            if (R.NextDouble() < LEFT_TRIANGLE_FULL_WIDTH_CHANCE) triangleWidth = 1f;

            Vector2[] vertices = new Vector2[]
            {
                    new Vector2(0,0), new Vector2(triangleWidth * FlagWidth, FlagHeight/2), new Vector2(0, FlagHeight)
            };
            DrawPolygon(Svg, vertices, triangleColor);

            float coaXPos = (triangleWidth * 0.35f) * FlagWidth; // Set coa position

            // Inner triangle
            if (R.NextDouble() < LEFT_INNER_TRIANGLE_CHANCE)
            {
                float innerTriangleMinWidth = triangleWidth * 0.5f;
                float innerTriangleMaxWidth = triangleWidth * 0.9f;
                float innerTriangleWidth = RandomRange(innerTriangleMinWidth, innerTriangleMaxWidth);
                Vector2[] innerVertices = new Vector2[]
                {
                    new Vector2(0,0), new Vector2(innerTriangleWidth * FlagWidth, FlagHeight/2), new Vector2(0, FlagHeight)
                };

                Color innerColor = ColorManager.GetSecondaryColor(triangleColor, FlagColors);
                if (R.NextDouble() < LEFT_INNER_TRIANGLE_UNIQUE_COLOR_CHANCE) innerColor = ColorManager.GetRandomColor(FlagColors);

                DrawPolygon(Svg, innerVertices, innerColor);

                coaXPos = (innerTriangleWidth * 0.35f) * FlagWidth; // Adjust coa position
            }

            // Coa
            if (R.NextDouble() < LEFT_TRIANGLE_COA_CHANCE)
            {
                CoatOfArmsPosition = new Vector2(coaXPos, FlagHeight / 2);
                float maxCoaSize = Math.Min(FlagHeight * 0.5f, coaXPos * 1.8f);
                float minCoaSize = maxCoaSize * 0.6f;
                CoatOfArmsSize = RandomRange(minCoaSize, maxCoaSize);

                CoatOfArmsPrimaryColor = ColorManager.GetRandomColor(new List<Color>() { triangleColor });

                ApplyCoatOfArms();
            }
        }

        /// <summary>
        /// Draws an overlay consisting of two triangles in the lower corners (like Antigua and Barbuda)
        /// </summary>
        private void DrawAntiguaOverlay(Color[] stripeColors, float[] stripeSizes)
        {
            Color overlayColor = ColorManager.GetRandomColor(stripeColors.ToList());
            Vector2[] triangle1 = new Vector2[] { new Vector2(0, 0), new Vector2(FlagWidth / 2, FlagHeight), new Vector2(0, FlagHeight) };
            Vector2[] triangle2 = new Vector2[] { new Vector2(FlagWidth, 0), new Vector2(FlagWidth / 2, FlagHeight), new Vector2(FlagWidth, FlagHeight) };
            DrawPolygon(Svg, triangle1, overlayColor);
            DrawPolygon(Svg, triangle2, overlayColor);

            // Coa
            if (R.NextDouble() < ANTIGUA_COA_CHANCE)
            {
                float height = RandomRange(0.2f, 0.4f);
                CoatOfArmsPosition = new Vector2(FlagWidth / 2, height * FlagHeight);
                float minCoaSize = 0.2f * FlagHeight;
                float maxCoaSize = Math.Min(0.5f, height * 2f) * FlagHeight;
                CoatOfArmsSize = RandomRange(minCoaSize, maxCoaSize);

                CoatOfArmsPrimaryColor = ColorManager.GetRandomColor(stripeColors.ToList());

                ApplyCoatOfArms();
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
                    if (HasWideMidStripe) return false;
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
