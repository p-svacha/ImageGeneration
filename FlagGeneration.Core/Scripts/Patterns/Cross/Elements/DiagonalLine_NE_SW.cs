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
    public class DiagonalLine_NE_SW : CrossElement
    {
        public CrossLineAttributes Att;

        private Vector2 CornerSW;
        private Vector2 CornerNE;

        public DiagonalLine_NE_SW(Pattern_Cross pattern) : base(pattern)
        {
            CornerSW = new Vector2(Pattern.AreaX, Pattern.AreaHeight);
            CornerNE = new Vector2(Pattern.AreaWidth, Pattern.AreaY);
        }

        public override void DrawOuterLayer()
        {
            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                case CrossStyle.WithInnerHalf:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness, 0f), Att.Color1);
                    break;

                case CrossStyle.BasicHalf:
                    float halfThickness = Att.Thickness / 2;
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerNE, Pattern.AreaCenter, halfThickness, Att.Variant ? halfThickness / 2 : -halfThickness / 2, extendBy: halfThickness / 2), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, halfThickness, Att.Variant ? halfThickness / 2 : -halfThickness / 2, extendBy: halfThickness / 2), Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossStyle.Parallel2Swap:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);

                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, CornerNE, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, CornerNE, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color1);
                    break;

                case CrossStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
                    break;

                case CrossStyle.Parallel3Swap:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);

                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, CornerNE, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color3);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, CornerNE, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(Pattern.AreaCenter, CornerNE, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color1);
                    break;


                default:
                    throw new Exception("CrossStyle " + Att.Style.ToString() + " not handled.");
            }

            // Line modification
            if (Att.Style == CrossStyle.Basic || Att.Style == CrossStyle.WithInner || Att.Style == CrossStyle.WithInnerHalf)
            {
                Flag.EnhanceLine(new Vector2(0, Pattern.AreaHeight), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.AreaWidth, 0), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            switch (Att.Style)
            {
                case CrossStyle.WithInner:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.InnerThickness, 0f), Att.Color2);
                    break;

                case CrossStyle.WithInnerHalf:
                    float halfInnerThickness = Att.InnerThickness / 2;
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerNE, Pattern.AreaCenter, halfInnerThickness, Att.Variant ? halfInnerThickness / 2 : -halfInnerThickness / 2, extendBy: halfInnerThickness / 2), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, Pattern.AreaCenter, halfInnerThickness, Att.Variant ? halfInnerThickness / 2 : -halfInnerThickness / 2, extendBy: halfInnerThickness / 2), Att.Color2);
                    break;
            }
        }
    }
}
