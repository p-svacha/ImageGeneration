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

        public DiagonalLine_NW_SE(Pattern_Cross pattern) : base(pattern) { }


        public override void DrawOuterLayer()
        {
            Vector2 seCorner = new Vector2(Pattern.AreaWidth, Pattern.AreaHeight);
            Vector2 nwCorner = new Vector2(Pattern.AreaX, Pattern.AreaY);

            // Draw depending on style
            switch (Att.Style)
            {
                case CrossStyle.Basic:
                case CrossStyle.WithInner:
                    Vector2[] cross1Vertices = new Vector2[] { new Vector2(0, 0), new Vector2(Att.Thickness, 0), new Vector2(Pattern.AreaWidth, Pattern.AreaHeight - Att.Thickness), new Vector2(Pattern.AreaWidth, Pattern.AreaHeight), new Vector2(Pattern.AreaWidth - Att.Thickness, Pattern.AreaHeight), new Vector2(0, Att.Thickness) };
                    Flag.DrawPolygon(cross1Vertices, Att.Color1);
                    break;

                case CrossStyle.Parallel2:
                    Flag.DrawPolygon(Geometry.GetLineVertices(seCorner, nwCorner, Att.Thickness / 2f, Att.Thickness / 4f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(seCorner, nwCorner, Att.Thickness / 2f, -Att.Thickness / 4f), Att.Color2);
                    break;

                case CrossStyle.Parallel3:
                    Flag.DrawPolygon(Geometry.GetLineVertices(seCorner, nwCorner, Att.Thickness / 3f, Att.Thickness / 3f), Att.Color1);
                    Flag.DrawPolygon(Geometry.GetLineVertices(seCorner, nwCorner, Att.Thickness / 3f, 0f), Att.Color2);
                    Flag.DrawPolygon(Geometry.GetLineVertices(seCorner, nwCorner, Att.Thickness / 3f, -Att.Thickness / 3f), Att.Color3);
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
            if (Att.Style == CrossStyle.WithInner)
            {
                Vector2[] innerCross1Vertices = new Vector2[] { new Vector2(0, 0), new Vector2(Att.InnerThicknessAbsolute, 0), new Vector2(Pattern.AreaWidth, Pattern.AreaHeight - Att.InnerThicknessAbsolute), new Vector2(Pattern.AreaWidth, Pattern.AreaHeight), new Vector2(Pattern.AreaWidth - Att.InnerThicknessAbsolute, Pattern.AreaHeight), new Vector2(0, Att.InnerThicknessAbsolute) };
                Flag.DrawPolygon(innerCross1Vertices, Att.Color2);
            }
        }
    }
}
