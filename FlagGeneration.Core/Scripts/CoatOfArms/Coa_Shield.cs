using Svg;
using Svg.Pathing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FlagGeneration
{
    public class Coa_Shield : CoatOfArms
    {
        public override void OnDraw()
        {
            // Create a base shape
            SvgPath shield = GenerateBaseShape();

            // Paint it with the chosen primary color
            shield.Fill = new SvgColourServer(PrimaryColor);

            // Draw shield
            Flag.DrawElement(shield);

            // Open clipped group so everything drawn until PopTarget() stays within shield
            Flag.BeginClippedGroupWithinShape(shield);

            // Content
            float testRadius = Size * 0.4f;
            Flag.DrawCircle(Position, testRadius, Color.White);

            // Close clipping scope
            Flag.PopTarget();

            // Draw shield outline last
            SvgElement shieldCopy = shield.DeepCopy();
            shieldCopy.Fill = SvgPaintServer.None;
            shieldCopy.Stroke = new SvgColourServer(Color.Black);
            shieldCopy.StrokeWidth = 2;
            Flag.DrawElement(shieldCopy);
        }

        /// <summary>
        /// Returns a heater-style blazon: flat top corners, gently rounded sides, rounded bottom.
        /// The geometry is centered on Position, scaled by Size.
        /// </summary>
        private SvgPath GenerateBaseShape()
        {
            // Overall extents
            float w = Size * 0.7f;           // visual width of the shield
            float h = Size * 0.9f;   // a bit taller than wide for a classic look

            float minX = Position.X - w * 0.5f;
            float maxX = Position.X + w * 0.5f;
            float topY = Position.Y - h * 0.5f;
            float botY = Position.Y + h * 0.5f;

            // Control points for the rounded sides -> bottom
            // Push control points outward/downward to get a nice bulge.
            PointF cpRight = new PointF(Position.X + w * 0.55f, Position.Y + h * 0.55f);
            PointF cpLeft = new PointF(Position.X - w * 0.55f, Position.Y + h * 0.55f);

            PointF pTopLeft = new PointF(minX, topY);
            PointF pTopRight = new PointF(maxX, topY);
            PointF pBottomMid = new PointF(Position.X, botY);

            SvgPath path = new SvgPath();
            SvgPathSegmentList segs = new SvgPathSegmentList();

            // Move to top-left, straight top edge to top-right
            segs.Add(new SvgMoveToSegment(pTopLeft));
            segs.Add(new SvgLineSegment(pTopLeft, pTopRight));

            // Right side down to bottom mid (quadratic)
            segs.Add(new SvgQuadraticCurveSegment(pTopRight, cpRight, pBottomMid));

            // Bottom mid back up to top-left (quadratic)
            segs.Add(new SvgQuadraticCurveSegment(pBottomMid, cpLeft, pTopLeft));

            segs.Add(new SvgClosePathSegment());
            path.PathData = segs;

            return path;
        }
    }
}
