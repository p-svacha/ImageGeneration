using Svg;
using Svg.Pathing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using static FlagGeneration.Coa_GeneratedSymbol;

namespace FlagGeneration
{
    public class Coa_Shield : CoatOfArms
    {
        private SvgPath BaseShape;

        private float BaseShapeWidth;
        private float BaseShapeHeight;

        public override void OnDraw()
        {
            // Create a base shape
            BaseShape = GenerateBaseShape();

            // Paint it with the chosen primary color
            BaseShape.Fill = new SvgColourServer(PrimaryColor);

            // Draw shield
            Flag.DrawElement(BaseShape);

            // Content
            FillShieldWithContent();

            // Draw shield outline last
            SvgElement shieldStroke = BaseShape.DeepCopy();
            shieldStroke.Fill = SvgPaintServer.None;
            shieldStroke.Stroke = new SvgColourServer(Color.Black);
            shieldStroke.StrokeWidth = 2;
            Flag.DrawElement(shieldStroke);
        }

        #region Base Shape

        /// <summary>
        /// Returns a heater-style blazon: flat top corners, gently rounded sides, rounded bottom.
        /// The geometry is centered on Position, scaled by Size.
        /// </summary>
        private SvgPath GenerateBaseShape()
        {
            // Overall extents
            BaseShapeWidth = Size * 0.7f;    // visual width of the shield
            BaseShapeHeight = Size * 0.9f;   // a bit taller than wide for a classic look

            float minX = Position.X - BaseShapeWidth * 0.5f;
            float maxX = Position.X + BaseShapeWidth * 0.5f;
            float topY = Position.Y - BaseShapeHeight * 0.5f;
            float botY = Position.Y + BaseShapeHeight * 0.5f;

            // Control points for the rounded sides -> bottom
            // Push control points outward/downward to get a nice bulge.
            PointF cpRight = new PointF(Position.X + BaseShapeWidth * 0.55f, Position.Y + BaseShapeHeight * 0.55f);
            PointF cpLeft = new PointF(Position.X - BaseShapeWidth * 0.55f, Position.Y + BaseShapeHeight * 0.55f);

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

        #endregion

        #region Content

        /// <summary>
        /// Draws the content within the shield
        /// </summary>
        private void FillShieldWithContent()
        {
            // Open clipped group so everything drawn until PopTarget() stays within shield
            Flag.BeginClippedGroupWithinShape(BaseShape);

            // Partition shield to get random segments
            List<ShieldSegment> segments = PartitionShieldRandomly();
            
            // Fill each segment
            foreach(ShieldSegment segment in segments)
            {
                // Clip in segment
                Flag.BeginClippedGroupWithinShape(segment.ClipShape);

                // Draw
                Flag.DrawCircle(segment.Center, segment.BoundingBox.Height * 0.4f, Color.White);

                // End segment clip
                Flag.PopTarget();
            }

            // Close clipping scope
            Flag.PopTarget();
        }

        private List<ShieldSegment> PartitionShieldRandomly()
        {
            List<ShieldSegment> segments = new List<ShieldSegment>();
            ShieldSegment initialSegment = new ShieldSegment(this, ShieldSegment.GetNextId(), BaseShape, depth: 0, isLeaf: false);
            segments.Add(initialSegment);

            while (segments.Where(x => !x.IsLeaf).Count() > 0)
            {
                ShieldSegment segmentToPartition = segments.Where(x => !x.IsLeaf).First();
                // todo: partition randomly
                // make isLeafChance based on depth
            }

            return segments;
        }

        #region Content Paritioning

        public enum ShieldSegmentType
        {
            EmptyRoot,
            Empty,
            EmptyLeaf,
            Circle,
            Polygon,
            Moon
        }

        public class ShieldSegment
        {
            private static int IdKey = 0; // Global id counter
            public static int GetNextId() { return IdKey++; }

            public Coa_Shield Shield;
            public Flag Flag => Shield.Flag;
            public int Id;                   // Segments with the same id get applied the same rules
            public int Depth;                // How many partitions there have been to get this segment
            public bool IsLeaf;              // If true, this segment will not be partitioned further
            public SvgPath ClipShape;        // Content will be clipped in this shape
            public RectangleF BoundingBox => ClipShape.Bounds;
            public Vector2 Center => new Vector2(BoundingBox.X + BoundingBox.Width / 2, BoundingBox.Y + BoundingBox.Height / 2);

            public ShieldSegment(Coa_Shield shield, int id, SvgPath clipPath, int depth, bool isLeaf)
            {
                Shield = shield;
                Id = id;
                Depth = depth;
                IsLeaf = isLeaf;
                ClipShape = clipPath;
            }
        }

        #endregion

        #endregion
    }
}
