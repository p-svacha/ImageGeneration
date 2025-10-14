using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class VerticalLine : CrossLine
    {
        public VerticalLine(Pattern_Cross pattern, CrossLineAttributes att, Vector2 startPoint, Vector2 endPoint) : base(pattern, att, startPoint, endPoint) { }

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
                case CrossLineStyle.Basic:
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    break;

                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    break;

                case CrossLineStyle.BasicHalf:
                    if (Att.Variant)
                    {
                        Flag.DrawRectangle(x, y, w / 2, h / 2, Att.Color1);
                        Flag.DrawRectangle(x + w / 2, y + h / 2, w / 2, h / 2, Att.Color1);
                    }
                    else
                    {
                        Flag.DrawRectangle(x + w / 2, y, w / 2, h / 2, Att.Color1);
                        Flag.DrawRectangle(x, y + h / 2, w / 2, h / 2, Att.Color1);
                    }
                    break;

                case CrossLineStyle.Parallel2:
                    w /= 2;
                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x + w, y, w, h, Att.Color2);
                    break;

                case CrossLineStyle.Parallel2Swap:
                    w /= 2;

                    Flag.DrawRectangle(x, y, w, h / 2, Att.Color2);
                    Flag.DrawRectangle(x + w, y, w, h / 2, Att.Color1);

                    Flag.DrawRectangle(x, y + h / 2, w, h / 2, Att.Color1);
                    Flag.DrawRectangle(x + w, y + h / 2, w, h / 2, Att.Color2);
                    break;

                case CrossLineStyle.Parallel3:
                    w /= 3;

                    Flag.DrawRectangle(x, y, w, h, Att.Color1);
                    Flag.DrawRectangle(x + w, y, w, h, Att.Color2);
                    Flag.DrawRectangle(x + 2 * w, y, w, h, Att.Color3);
                    break;

                case CrossLineStyle.Parallel3Swap:
                    w /= 3;

                    Flag.DrawRectangle(x, y, w, h / 2, Att.Color3);
                    Flag.DrawRectangle(x + w, y, w, h / 2, Att.Color2);
                    Flag.DrawRectangle(x + 2 * w, y, w, h / 2, Att.Color1);

                    Flag.DrawRectangle(x, y + h / 2, w, h / 2, Att.Color1);
                    Flag.DrawRectangle(x + w, y + h / 2, w, h / 2, Att.Color2);
                    Flag.DrawRectangle(x + 2 * w, y + h / 2, w, h / 2, Att.Color3);
                    break;

                default:
                    throw new Exception("CrossStyle " + Att.Style.ToString() + " not handled.");
            }

            // Line modification
            if (Att.Style == CrossLineStyle.Basic || Att.Style == CrossLineStyle.WithInner || Att.Style == CrossLineStyle.WithInnerHalf)
            {
                Flag.EnhanceLine(new Vector2(Pattern.CrossCenter.X, Pattern.AreaY), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, (int)(Math.Round((Pattern.AreaHeight / Pattern.AreaWidth) * Att.LineModifierRepeats / 2)), Att.LineModifierSize, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.CrossCenter.X, Pattern.AreaHeight), Pattern.CrossCenter, Att.Thickness, Att.LineModifier, (int)(Math.Round((Pattern.AreaHeight / Pattern.AreaWidth) * Att.LineModifierRepeats / 2)), Att.LineModifierSize, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            // Define rectangle covered by line
            float x = Pattern.CrossCenter.X - Att.InnerThickness / 2;
            float y = Pattern.AreaY;
            float w = Att.InnerThickness;
            float h = Pattern.AreaHeight;

            switch (Att.Style)
            {
                case CrossLineStyle.WithInner:
                    Flag.DrawRectangle(x, y, w, h, Att.Color2);
                    break;

                case CrossLineStyle.WithInnerHalf:
                    if (Att.Variant)
                    {
                        Flag.DrawRectangle(x, y, w / 2, h / 2, Att.Color2);
                        Flag.DrawRectangle(x + w / 2, y + h / 2, w / 2, h / 2, Att.Color2);
                    }
                    else
                    {
                        Flag.DrawRectangle(x + w / 2, y, w / 2, h / 2, Att.Color2);
                        Flag.DrawRectangle(x, y + h / 2, w / 2, h / 2, Att.Color2);
                    }
                    break;
            }
        }
    }
}
