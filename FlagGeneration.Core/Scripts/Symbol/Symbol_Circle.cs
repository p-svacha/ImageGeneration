using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static FlagGeneration.Geometry;

namespace FlagGeneration
{
    class Symbol_Circle : Symbol
    {
        public Symbol_Circle(Flag flag) : base(flag) { }

        public override void Draw(Vector2 center, float size, float angle, Color primaryColor, Color secondaryColor)
        {
            Flag.DrawCircle(center, size / 2, primaryColor);

            if (HasFrame)
            {
                Flag.DrawCircle(center, (size / 2) * FrameWidth, secondaryColor);
            }
        }
    }
}
