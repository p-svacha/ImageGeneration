using Svg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public abstract class CrossLine
    {
        protected Pattern_Cross Pattern;
        protected Flag Flag => Pattern.Flag;
        protected Random R => Flag.R;

        public CrossLineAttributes Att;

        public Vector2 StartPoint;
        public Vector2 EndPoint;
        public float Length;

        public CrossLine(Pattern_Cross pattern, CrossLineAttributes att, Vector2 startPoint, Vector2 endPoint)
        {
            Pattern = pattern;

            Att = att;

            StartPoint = startPoint;
            EndPoint = endPoint;
            Length = (endPoint - startPoint).Length();
        }

        public abstract void DrawOuterLayer();
        public abstract void DrawInnerLayer();
        public void DrawSymbols()
        {
            if (!Att.HasLineSymbols) return;

            // General values
            float symbolSizeAbs = Att.GetSymbolLineSize();

            // Define symbol line start and end points based on style
            Vector2 lineStart = StartPoint;
            Vector2 lineEnd = EndPoint;

            // Calculate number of symbols
            int numSymbols = Att.LineSymbolsPerSide;
            bool originalNumIsOdd = numSymbols % 2 == 1;

            // Reduce number to avoid overlap
            while (symbolSizeAbs * numSymbols > Length)
            {
                numSymbols--;
            }
            if (originalNumIsOdd && numSymbols % 2 != 1) numSymbols--; // Make sure we stay on odd number if we were before

            Flag.DrawSymbolLine(lineStart, lineEnd, numSymbols, Att.LineSymbol, symbolSizeAbs, Att.SymbolColor1, Att.SymbolColor2);
        }
    }
}
