using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class HorizontalLine : CrossLine
    {
        public HorizontalLine(Pattern_Cross pattern, CrossLineAttributes att, Vector2 startPoint, Vector2 endPoint) : base(pattern, att, startPoint, endPoint) { }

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
                case CrossLineStyle.Basic:
                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    break;

                case CrossLineStyle.BasicHalf:
                    if (Att.Variant)
                    {
                        Flag.DrawRectangle(x, y + h / 2, Pattern.CrossCenter.X, h / 2, Att.Color1);
                        Flag.DrawRectangle(x + Pattern.CrossCenter.X, y, w - Pattern.CrossCenter.X, h / 2, Att.Color1);
                    }
                    else
                    {
                        Flag.DrawRectangle(x, y, Pattern.CrossCenter.X, h / 2, Att.Color1);
                        Flag.DrawRectangle(x + Pattern.CrossCenter.X, y + h / 2, w - Pattern.CrossCenter.X, h / 2, Att.Color1);
                    }
                    break;

                case CrossLineStyle.Parallel2:
                    h /= 2;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, w, h, Att.Color2);
                    break;

                case CrossLineStyle.Parallel2Swap:
                    h /= 2;

                    Flag.DrawRectangle(x, y, Pattern.CrossCenter.X, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, Pattern.CrossCenter.X, h, Att.Color2);

                    Flag.DrawRectangle(x + Pattern.CrossCenter.X, y, w - Pattern.CrossCenter.X, h, Att.Color2);
                    Flag.DrawRectangle(x + Pattern.CrossCenter.X, y + h, w - Pattern.CrossCenter.X, h, Att.Color1);
                    break;

                case CrossLineStyle.Parallel3:
                    h /= 3;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, w, h, Att.Color2);
                    Flag.DrawRectangle(x, y + 2 * h, w, h, Att.Color3);
                    break;

                case CrossLineStyle.Parallel3Swap:
                    h /= 3;
                    Flag.DrawRectangle(x, y, Pattern.CrossCenter.X, h, Att.Color1);
                    Flag.DrawRectangle(x, y + h, Pattern.CrossCenter.X, h, Att.Color2);
                    Flag.DrawRectangle(x, y + 2 * h, Pattern.CrossCenter.X, h, Att.Color3);

                    Flag.DrawRectangle(x + Pattern.CrossCenter.X, y, w - Pattern.CrossCenter.X, h, Att.Color3);
                    Flag.DrawRectangle(x + Pattern.CrossCenter.X, y + h, w - Pattern.CrossCenter.X, h, Att.Color2);
                    Flag.DrawRectangle(x + Pattern.CrossCenter.X, y + 2 * h, w - Pattern.CrossCenter.X, h, Att.Color1);
                    break;

                default:
                    throw new Exception("CrossStyle " + Att.Style.ToString() + " not handled.");
            }

            // Line modification
            if (Att.Style == CrossLineStyle.Basic || Att.Style == CrossLineStyle.WithInner || Att.Style == CrossLineStyle.WithInnerHalf)
            {
                Flag.EnhanceLine(new Vector2(Pattern.AreaX, Pattern.AreaCenter.Y), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, Pattern.ChosenCrossLayout == CrossLayout.Nordic ? (int)(Att.LineModifierRepeats * Pattern_Cross.NORDIC_SHIFT_FACTOR) : Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.AreaWidth, Pattern.AreaCenter.Y), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, Pattern.ChosenCrossLayout == CrossLayout.Nordic ? (int)(Att.LineModifierRepeats * (1 - Pattern_Cross.NORDIC_SHIFT_FACTOR)) : Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            // Define rectangle covered by inner line
            float x = Pattern.AreaX;
            float y = Pattern.CrossCenter.Y - Att.InnerThickness / 2;
            float w = Pattern.AreaWidth;
            float h = Att.InnerThickness;

            switch (Att.Style)
            {
                case CrossLineStyle.WithInner:
                    Flag.DrawRectangle(x, y, w, h, Att.Color2);
                    break;

                case CrossLineStyle.WithInnerHalf:
                    if (Att.Variant)
                    {
                        Flag.DrawRectangle(x, y + h / 2, Pattern.CrossCenter.X, h / 2, Att.Color2);
                        Flag.DrawRectangle(x + Pattern.CrossCenter.X, y, w - Pattern.CrossCenter.X, h / 2, Att.Color2);
                    }
                    else
                    {
                        Flag.DrawRectangle(x, y, Pattern.CrossCenter.X, h / 2, Att.Color2);
                        Flag.DrawRectangle(x + Pattern.CrossCenter.X, y + h / 2, w - Pattern.CrossCenter.X, h / 2, Att.Color2);
                    }
                    break;
            }
        }
    }
}
