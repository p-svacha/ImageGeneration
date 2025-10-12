using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    /// <summary>
    /// Rectangle anywhere on the flag. Contains functions for filling the rectangle with various methods.
    /// </summary>
    public class Rectangle
    {
        private Flag Flag;
        private Random R => Flag.R;

        private SvgRectangle SvgRect;

        public float X;
        public float Y;
        public float Width;
        public float Height;
        public Color RectangleColor;

        private enum FillMethod
        {
            SymbolGrid,
            CoatOfArms,
            Cross,
        }
        private Dictionary<FillMethod, int> FillMethods = new Dictionary<FillMethod, int>()
        {
            { FillMethod.SymbolGrid, 90 },
            { FillMethod.CoatOfArms, 100 },
            { FillMethod.Cross, 80  },
        };

        private const float MIN_SYMBOL_SIZE = FlagGenerator.FLAG_HEIGHT * 0.05f;
        private const float SYMBOL_OFFSET_CHANCE = 0.3f; // % chance that every 2nd row or col in the symbol grid has a half offset

        public Rectangle(Flag flag, SvgRectangle svgRect, float x, float y, float width, float height, Color color)
        {
            Flag = flag;
            SvgRect = svgRect;

            X = x;
            Y = y;
            Width = width;
            Height = height;
            RectangleColor = color;
        }

        public void FillRandomly()
        {
            FillMethod fillMethod = FillMethods.GetWeightedRandomElement(R);

            switch(fillMethod)
            {
                case FillMethod.SymbolGrid:
                    FillWithSymbolGrid();
                    return;

                case FillMethod.CoatOfArms:
                    FillWithCoatOfArms();
                    return;

                case FillMethod.Cross:
                    FillWithCross();
                    return;

                default:
                    throw new Exception("FillMethod " + fillMethod.ToString() + " not handled.");
            }
        }

        /// <summary>
        /// Fills the rectangle with a grid of identical symbols.
        /// </summary>
        private void FillWithSymbolGrid()
        {
            // Define symbol and size
            Symbol symbol = Flag.GetRandomSymbol();

            float maxSymbolSize = Math.Min(Width, Height) * 0.5f; // Set max size so at least 2 symbols fit
            if (maxSymbolSize < MIN_SYMBOL_SIZE) return;
            float symbolSize = R.Range(MIN_SYMBOL_SIZE, maxSymbolSize);

            // Decide if every 2nd row or col should have a half offset
            bool applyOffset = R.NextDouble() < SYMBOL_OFFSET_CHANCE;
            bool applyRowOffset = false;
            bool applyColOffset = false;
            if (applyOffset)
            {
                if(R.NextDouble() < 0.5f) applyRowOffset = true;
                else applyColOffset = true;
            }

            // Calculate rows and cols, margins and steps
            int rows = (int)(Height / symbolSize);
            float totalRowMargin = Height - rows * symbolSize;
            float rowStep = totalRowMargin / (rows + 1);

            int cols = (int)(Width / symbolSize);
            float totalColMargin = Width - cols * symbolSize;
            float colStep = totalColMargin / (cols + 1);

            // Colors
            Color symbolColor1 = Flag.GetRandomColor(RectangleColor);
            Color symbolColor2 = Flag.GetRandomColor(symbolColor1);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    float yPos = rowStep + y * (rowStep + symbolSize);
                    float xPos = colStep + x * (colStep + symbolSize);

                    // Apply offset
                    if (applyRowOffset && y % 2 == 1) xPos += (colStep + symbolSize) * 0.5f;
                    if (applyColOffset && x % 2 == 1) yPos += (rowStep + symbolSize) * 0.5f;

                    // Skip last symbol if offset is applied and it would go out of bounds
                    if (applyRowOffset && y % 2 == 1 && x == cols - 1) continue; 
                    if (applyColOffset && x % 2 == 1 && y == rows - 1) continue;

                    Vector2 symbolPos = new Vector2(xPos + symbolSize * 0.5f, yPos + symbolSize * 0.5f);
                    symbol.Draw(symbolPos, symbolSize * 0.8f, 0f, symbolColor1, symbolColor2);
                }
            }
        }

        private void FillWithCoatOfArms()
        {
            // Position
            Flag.CoatOfArmsPosition = new Vector2(Width * 0.5f, Height * 0.5f);

            // Size
            float minCoaSize = Height * 0.5f;
            float maxCoaSize = Height;
            Flag.CoatOfArmsSize = R.Range(minCoaSize, maxCoaSize);

            // Color
            Flag.CoatOfArmsForbiddenColors = new List<Color>() { RectangleColor };

            // Apply
            Flag.ApplyCoatOfArms();
        }

        private void FillWithCross()
        {
            Pattern_Cross cross = new Pattern_Cross(Flag);
            cross.SetAsSimpleVersion(RectangleColor);

            SvgGroup g = Flag.BeginClippedGroupAbove(SvgRect);
            cross.ApplyToRect(X, Y, Width, Height);
            Flag.PopTarget();
        }
    }
}
