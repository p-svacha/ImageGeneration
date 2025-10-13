using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class DiagonalLine_NW_SE : CrossElement
    {
        public CrossLineAttributes Att;

        private Vector2 CornerSE;
        private Vector2 CornerNW;

        public DiagonalLine_NW_SE(Pattern_Cross pattern) : base(pattern)
        {
            CornerSE = new Vector2(Pattern.AreaWidth, Pattern.AreaHeight);
            CornerNW = new Vector2(Pattern.AreaX, Pattern.AreaY);
        }

        public override void DrawOuterLayer()
        {
            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness, 0f), Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
                    break;
            }

            // Line modification
            if (Att.Style == CrossStyle.Basic || Att.Style == CrossStyle.WithInner)
            {
                Flag.EnhanceLine(Pattern.AreaStartPoint, Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
                Flag.EnhanceLine(Pattern.AreaEndPoint, Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            if (Att.Style == CrossStyle.WithInner) Flag.DrawPolygon(Geometry.GetLineVertices(CornerSE, CornerNW, Att.InnerThicknessAbsolute, 0f), Att.Color2);
        }
    }
}
