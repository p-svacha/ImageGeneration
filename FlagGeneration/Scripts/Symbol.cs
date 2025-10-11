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
    public abstract class Symbol
    {
        protected Flag Flag;
        protected Random R => Flag.R;

        protected const float FRAME_CHANCE = 0.1f;
        protected float MIN_FRAME_WIDTH = 0.5f; // relative to outer
        protected float MAX_FRAME_WIDTH = 0.9f; // relative to outer

        protected bool HasFrame;
        protected float FrameWidth;

        protected Symbol(Flag flag)
        {
            Flag = flag;
            OverrideValues();

            if (R.Check(FRAME_CHANCE))
            {
                HasFrame = true;
                FrameWidth = R.Range(MIN_FRAME_WIDTH, MAX_FRAME_WIDTH);
            }
        }

        protected virtual void OverrideValues() { }
        public abstract void Draw(Vector2 pos, float size, float angle, Color primaryColor, Color secondaryColor);
        public void Draw(Vector2 pos, float size, float angle, Color primaryColor)
        {
            Color secondaryColor = Flag.GetRandomColor(primaryColor);
            Draw(pos, size, angle, primaryColor, secondaryColor);
        }
    }
}
