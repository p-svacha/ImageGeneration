using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class HorizontalLine : CrossElement
    {
        public CrossLineAttributes Att;

        public HorizontalLine(Pattern_Cross pattern) : base(pattern) { }

        public override void DrawOuterLayer()
        {
            // Define rectangle covered by line
            float x = Pattern.AreaX;
            float y = Pattern.CrossCenter.Y - Att.Thickness / 2;
            float w = Pattern.AreaWidth;
            float h = Att.Thickness;

            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    h /= 2;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, w, h, Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    h /= 3;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, w, h, Att.Color2);
                    Flag.DrawRectangle(x, y + 2 * h, w, h, Att.Color3);
                    break;
            }

            // Line modification
            if (Att.Style == CrossStyle.Basic || Att.Style == CrossStyle.WithInner)
            {
                Flag.EnhanceLine(new Vector2(Pattern.AreaX, Pattern.AreaCenter.Y), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, Pattern.ChosenCrossLayout == CrossLayout.Nordic ? (int)(Att.LineModifierRepeats * Pattern_Cross.NORDIC_SHIFT_FACTOR) : Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.AreaWidth, Pattern.AreaCenter.Y), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, Pattern.ChosenCrossLayout == CrossLayout.Nordic ? (int)(Att.LineModifierRepeats * (1 - Pattern_Cross.NORDIC_SHIFT_FACTOR)) : Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            if (Att.Style == CrossStyle.WithInner) Flag.DrawRectangle(0, Pattern.AreaHeight / 2 - Att.InnerThicknessAbsolute / 2, Pattern.AreaWidth, Att.InnerThicknessAbsolute, Att.Color2);
        }
    }
}
