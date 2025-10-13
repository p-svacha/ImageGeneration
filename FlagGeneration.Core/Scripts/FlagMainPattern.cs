using System;
using System.Numerics;

namespace FlagGeneration
{
    public abstract class FlagMainPattern
    {
        // Flag Attributes
        public Flag Flag { get; private set; }
        protected Random R => Flag.R;

        // Area to apply
        public float AreaX { get; private set; }
        public float AreaY { get; private set; }
        public float AreaWidth { get; private set; }
        public float AreaHeight { get; private set; }
        public Vector2 AreaStartPoint { get; private set; }
        public Vector2 AreaEndPoint { get; private set; }
        public Vector2 AreaCenter { get; private set; }
        public float AreaAspectRatio { get; private set; }

        public FlagMainPattern(Flag flag)
        {
            Flag = flag;
        }

        public void ApplyToWholeFlag()
        {
            SetArea(0f, 0f, Flag.Width, Flag.Height);
            DoApply();
        }

        public void ApplyToRect(float x, float y, float w, float h)
        {
            SetArea(x, y, w, h);
            DoApply();
        }

        protected void SetArea(float x, float y, float w, float h)
        {
            AreaX = x;
            AreaY = y;
            AreaWidth = w;
            AreaHeight = h;
            AreaCenter = new Vector2(x + AreaWidth / 2, y + AreaHeight / 2);
            AreaStartPoint = new Vector2(x, y);
            AreaEndPoint = new Vector2(x + w, y + h);
            AreaAspectRatio = AreaWidth / AreaHeight;
        }

        /// <summary>
        /// Applies this pattern to a rectangle in the flag defined by AreaX, AreaY, AreaWidth and AreaHeight.
        /// </summary>
        protected abstract void DoApply();
    }
}
