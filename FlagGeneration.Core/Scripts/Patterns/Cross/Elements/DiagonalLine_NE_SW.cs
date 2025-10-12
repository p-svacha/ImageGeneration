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

        public DiagonalLine_NE_SW(Pattern_Cross pattern) : base(pattern) { }

        public override void DrawOuterLayer()
        {
            Vector2 swCorner = new Vector2(Pattern.AreaX, Pattern.AreaHeight);
            Vector2 neCorner = new Vector2(Pattern.AreaWidth, Pattern.AreaY);

            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                    Vector2[] cross2Vertices = new Vector2[] { new Vector2(0, Pattern.AreaHeight), new Vector2(0, Pattern.AreaHeight - Att.Thickness), new Vector2(Pattern.AreaWidth - Att.Thickness, 0), new Vector2(Pattern.AreaWidth, 0), new Vector2(Pattern.AreaWidth, Att.Thickness), new Vector2(Att.Thickness, Pattern.AreaHeight) };
                    Flag.DrawPolygon(cross2Vertices, Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(swCorner, neCorner, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(swCorner, neCorner, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(swCorner, neCorner, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(swCorner, neCorner, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(swCorner, neCorner, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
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
            if (Att.Style == CrossStyle.WithInner)
            {
                Vector2[] innerCross2Vertices = new Vector2[] { new Vector2(0, Pattern.AreaHeight), new Vector2(0, Pattern.AreaHeight - Att.InnerThicknessAbsolute), new Vector2(Pattern.AreaWidth - Att.InnerThicknessAbsolute, 0), new Vector2(Pattern.AreaWidth, 0), new Vector2(Pattern.AreaWidth, Att.InnerThicknessAbsolute), new Vector2(Att.InnerThicknessAbsolute, Pattern.AreaHeight) };
                Flag.DrawPolygon(innerCross2Vertices, Att.Color2);
            }
        }
    }
}
