            using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static FlagGeneration.Geometry;

namespace FlagGeneration
{
    class Coa_SymbolCircle : CoatOfArms
    {

        private const int MIN_SYMBOLS = 2;
        private const int MAX_SYMBOLS = 14;

        private const float STATIC_ANGLE_CHANCE = 0.4f; 

        public override void OnDraw()
        {
            Symbol symbol = Flag.GetRandomSymbol();

            Color secondaryColor = Flag.GetRandomColor(PrimaryColor);

            bool hasStaticAngle = R.NextDouble() < STATIC_ANGLE_CHANCE;

            int numSymbols = R.Range(MIN_SYMBOLS, MAX_SYMBOLS);
            float minSymbolSize = Size * 0.1f + (Math.Min((MAX_SYMBOLS - numSymbols), 10) * Size * 0.02f);
            float maxSymbolSize = Size * 0.1f + (Math.Min((MAX_SYMBOLS - numSymbols), 10) * Size * 0.02f);
            float symbolSize = R.Range(minSymbolSize, maxSymbolSize);
            float angleStep = 360f / numSymbols;
            float radius = Size * 0.5f - symbolSize * 0.5f;

            int startAngle = R.Next(0, 3) * 90;

            for(int i = 0; i < numSymbols; i++)
            {
                float angle = startAngle + i * angleStep;
                Vector2 position = Geometry.GetPointOnCircle(Position, radius, angle);
                float symbolAngle = hasStaticAngle ? 0 : angle;
                symbol.Draw(position, symbolSize, symbolAngle, PrimaryColor, secondaryColor);
            }
        }
    }
}
