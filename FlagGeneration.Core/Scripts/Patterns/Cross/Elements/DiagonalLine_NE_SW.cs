using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class DiagonalLine_NE_SW : CrossLine
    {
        public DiagonalLine_NE_SW(Pattern_Cross pattern, CrossLineAttributes att, Vector2 startPoint, Vector2 endPoint) : base(pattern, att, startPoint, endPoint) { }

        public override void DrawOuterLayer()
        {
            // Draw depending on style
            switch (Att.Style)
            {
                case CrossLineStyle.Basic:
                case CrossLineStyle.WithInner:
                case CrossLineStyle.WithInnerHalf:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness, 0f), Att.Color1);
                    break;

                case CrossLineStyle.BasicHalf:
                    float halfThickness = Att.Thickness / 2;
                    Flag.DrawPolygon(Geometry.GetLineVertices(EndPoint, Pattern.AreaCenter, halfThickness, Att.Variant ? halfThickness / 2 : -halfThickness / 2, extendBy: halfThickness / 2), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, halfThickness, Att.Variant ? halfThickness / 2 : -halfThickness / 2, extendBy: halfThickness / 2), Att.Color1);
                    break;

                case CrossLineStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossLineStyle.Parallel2Swap:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);

                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, EndPoint, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, EndPoint, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color1);
                    break;

                case CrossLineStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
                    break;

                case CrossLineStyle.Parallel3Swap:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);

                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, EndPoint, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color3);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, EndPoint, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, EndPoint, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color1);
                    break;


                default:
                    throw new Exception("CrossStyle " + Att.Style.ToString() + " not handled.");
            }

            // Line modification
            if (Att.Style == CrossLineStyle.Basic || Att.Style == CrossLineStyle.WithInner || Att.Style == CrossLineStyle.WithInnerHalf)
            {
                Flag.EnhanceLine(new Vector2(0, Pattern.AreaHeight), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.AreaWidth, 0), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            switch (Att.Style)
            {
                case CrossLineStyle.WithInner:
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, EndPoint, Att.InnerThickness, 0f), Att.Color2);
                    break;

                case CrossLineStyle.WithInnerHalf:
                    float halfInnerThickness = Att.InnerThickness / 2;
                    Flag.DrawPolygon(Geometry.GetLineVertices(EndPoint, Pattern.AreaCenter, halfInnerThickness, Att.Variant ? halfInnerThickness / 2 : -halfInnerThickness / 2, extendBy: halfInnerThickness / 2), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(StartPoint, Pattern.AreaCenter, halfInnerThickness, Att.Variant ? halfInnerThickness / 2 : -halfInnerThickness / 2, extendBy: halfInnerThickness / 2), Att.Color2);
                    break;
            }
        }
    }
}
