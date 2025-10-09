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
    public abstract class CoatOfArms
    {
        protected FlagMainPattern Flag;
        protected SvgDocument Svg => Flag.Svg;
        protected Random R => Flag.R;

        protected Vector2 Position;
        protected float Size;
        protected Color PrimaryColor;
        protected Color SecondaryColor;

        public void Draw(FlagMainPattern flag, Vector2 pos, float size, Color primaryColor, Color? secondaryColor)
        {
            Flag = flag;
            Position = pos;
            Size = size;
            PrimaryColor = primaryColor;
            SecondaryColor = secondaryColor ?? flag.ColorManager.GetSecondaryColor(primaryColor, flag.FlagColors);
            OnDraw();
        }

        public abstract void OnDraw();
    }
}
