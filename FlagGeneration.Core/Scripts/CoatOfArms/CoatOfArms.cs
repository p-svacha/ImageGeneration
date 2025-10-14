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
        protected Flag Flag;
        protected Random R => Flag.R;

        protected Vector2 Position;
        protected float Size;
        protected Color PrimaryColor;

        public void Draw(Flag flag, Vector2 pos, float size, List<Color> forbiddenPrimaryColors)
        {
            Flag = flag;
            Position = pos;
            Size = size;
            PrimaryColor = Flag.GetRandomColor(forbiddenPrimaryColors);
            OnDraw();
        }

        public abstract void OnDraw();
    }
}
