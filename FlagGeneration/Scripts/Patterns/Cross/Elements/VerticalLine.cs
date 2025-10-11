using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class VerticalLine : CrossElement
    {
        public CrossLineAttributes Att;

        public VerticalLine(Pattern_Cross pattern) : base(pattern) { }

        public override void DrawOuterLayer()
        {
            // Define rectangle covered by line
            float x = Pattern.CrossCenter.X - Att.Thickness / 2;
            float y = Pattern.AreaY;
            float w = Att.Thickness;
            float h = Pattern.AreaHeight;

            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    w /= 2;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x + w, y, w, h, Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    w /= 3;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x + w, y, w, h, Att.Color2);
                    Flag.DrawRectangle(x + 2 * w, y, w, h, Att.Color3);
                    break;
            }

            // Line modification
            if (Att.Style == CrossStyle.Basic || Att.Style == CrossStyle.WithInner)
            {
                Flag.EnhanceLine(new Vector2(Pattern.CrossCenter.X, Pattern.AreaY), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, (int)(Math.Round((Pattern.AreaHeight / Pattern.AreaWidth) * Att.LineModifierRepeats / 2)), Att.LineModifierSize, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.CrossCenter.X, Pattern.AreaHeight), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, (int)(Math.Round((Pattern.AreaHeight / Pattern.AreaWidth) * Att.LineModifierRepeats / 2)), Att.LineModifierSize, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            if (Att.Style == CrossStyle.WithInner) Flag.DrawRectangle(Pattern.CrossCenter.X - Att.InnerThicknessAbsolute / 2, 0, Att.InnerThicknessAbsolute, Pattern.AreaHeight, Att.Color2);
        }
    }
}
