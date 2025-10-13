using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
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
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness, 0f), Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
                    break;
            }

            // Line modification
            if (Att.Style == CrossStyle.Basic || Att.Style == CrossStyle.WithInner)
            {
                Flag.EnhanceLine(new Vector2(0, Pattern.AreaHeight), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
                Flag.EnhanceLine(new Vector2(Pattern.AreaWidth, 0), Pattern.AreaCenter, Att.Thickness, Att.LineModifier, Att.LineModifierRepeats / 2, Att.LineModifierSize * 1.25f, Att.Color1);
            }
        }
        public override void DrawInnerLayer()
        {
            if (Att.Style == CrossStyle.WithInner) Flag.DrawPolygon(Geometry.GetLineVertices(CornerSW, CornerNE, Att.InnerThicknessAbsolute, 0f), Att.Color2);
        }
    }
}
