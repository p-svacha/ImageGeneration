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

namespace FlagGeneration
{
    class Coa_SingleSymbol : CoatOfArms
    {
        private const float TILT_CHANCE = 0.1f; // Chance that the symbol is rotated a random amount

        public override void OnDraw()
        {
            Symbol symbol = Flag.GetRandomSymbol();

            float angle = 0f;
            if (R.NextDouble() < TILT_CHANCE) angle = R.Next(0, 360);

            symbol.Draw(Position, Size, angle, PrimaryColor, Flag.GetRandomColor(PrimaryColor));
        }
    }
}
