using Fizzler;
using Svg;
using Svg.Pathing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;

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
            BaseShape.Fill = SvgPaintServer.None;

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

            // Validate
            if (segments.Any(s => !s.IsLeaf)) throw new Exception("All segments must be leaves");

            // Create 1 ShieldSegmentFiller per segment id
            Dictionary<int, ShieldSegmentFiller> fillersById = new Dictionary<int, ShieldSegmentFiller>();

            foreach (ShieldSegment segment in segments.Where(s => s.IsLeaf))
            {
                if (fillersById.ContainsKey(segment.Id)) continue;
                fillersById.Add(segment.Id, GetRandomFiller(segment));
            }

            // Fill each segment with its segment filler
            foreach (ShieldSegment segment in segments.Where(s => s.IsLeaf))
            {
                ShieldSegmentFiller filler = fillersById[segment.Id];
                FlagGenerator.DebugMessage("Drawing segment: " + segment.Id + " with filler " + filler.GetType() + ". Bounding box: " + segment.BoundingBox.ToString());

                // Add segment to document invisibly (so we can use it as a clip group)
                segment.ClipShape.Fill = SvgPaintServer.None;

                // Draw shield
                Flag.DrawElement(segment.ClipShape);

                // Clip in segment
                Flag.BeginClippedGroupWithinShape(segment.ClipShape);

                // Draw
                filler.Fill(segment);
                //Flag.DrawCircle(segment.Center, segment.BoundingBox.Height * 0.4f, Color.White);

                // End segment clip
                Flag.PopTarget();
            }

            // Close clipping scope
            Flag.PopTarget();

            // Draw all segment outlines
            foreach (ShieldSegment segment in segments.Where(s => s.IsLeaf))
            {
                SvgElement segmentStroke = segment.ClipShape.DeepCopy();
                segmentStroke.Fill = SvgPaintServer.None;
                segmentStroke.Stroke = new SvgColourServer(Color.Black);
                segmentStroke.StrokeWidth = 2;
                Flag.DrawElement(segmentStroke);
            }
        }

        private ShieldSegmentFiller GetRandomFiller(ShieldSegment refSegment)
        {
            List<ShieldSegmentFiller> fillers = new List<ShieldSegmentFiller>()
            {
                new ShieldSegmentFiller_PrefabCoa(Flag),
            };

            Dictionary<ShieldSegmentFiller, int> fillerChances = fillers.ToDictionary(x => x, x => x.GetProbability(refSegment));
            return fillerChances.GetWeightedRandomElement(R);
        }

        private List<ShieldSegment> PartitionShieldRandomly()
        {
            List<ShieldSegment> segments = new List<ShieldSegment>();
            int depth = 0;
            ShieldSegment initialSegment = new ShieldSegment(this, ShieldSegment.GetNextId(), BaseShape, depth, R.Check(GetLeafChance(depth)));
            segments.Add(initialSegment);

            while (segments.Where(x => !x.IsLeaf).Count() > 0)
            {
                ShieldSegment segmentToSplit = segments.Where(x => !x.IsLeaf).First();
                List<ShieldSegment> segmentsToSplit = segments.Where(s => !s.IsLeaf && s.Id == segmentToSplit.Id).ToList();
                List<ShieldSegment> newSegments = SplitSegment(segmentsToSplit);

                Console.WriteLine("Added " + newSegments.Count + " new segments.");
                segments.AddRange(newSegments);

                // Remove split segments
                foreach (ShieldSegment s in segmentsToSplit) segments.Remove(s);
            }

            return segments;
        }

        /// <summary>
        /// Splits all given segments with the exact same rule. Segments are expected to have the same ID and be identical.
        /// </summary>
        private List<ShieldSegment> SplitSegment(List<ShieldSegment> segmentsToSplit)
        {
            if (segmentsToSplit.Any(s => s.Id != segmentsToSplit[0].Id)) throw new Exception("All segments to split must have same id");

            for (int i = 0; i < 15; i++) ShieldSegment.GetNextId(); // Increment some id's to avoid duplicates

            List<ShieldSegmentSplitRule> splitRules = new List<ShieldSegmentSplitRule>()
            {
                new ShieldSegmentSplitRule_HorizontalSplit(this, segmentsToSplit[0].Depth),
                new ShieldSegmentSplitRule_VerticalSplit(this, segmentsToSplit[0].Depth),
            };

            Dictionary<ShieldSegmentSplitRule, int> ruleChances = splitRules.ToDictionary(x => x, x => x.GetProbability(segmentsToSplit[0]));
            ShieldSegmentSplitRule ruleToApply = ruleChances.GetWeightedRandomElement(R);

            FlagGenerator.DebugMessage("Splitting segments with id " + segmentsToSplit[0].Id + " with rule " + ruleToApply.GetType());

            List<ShieldSegment> newSegments = new List<ShieldSegment>();
            foreach (ShieldSegment s in segmentsToSplit)
            {
                newSegments.AddRange(ruleToApply.SplitSegment(s));
            }

            return newSegments;
        }


        public static SvgPath MakeSvgLinePath(PointF a, PointF b)
        {
            var segs = new SvgPathSegmentList();
            segs.Add(new SvgMoveToSegment(a));
            segs.Add(new SvgLineSegment(a, b));
            return new SvgPath { PathData = segs };
        }

        /// <summary>
        /// Returns the chance that a shield segment is assigned to being a leaf.
        /// <br/>Leaf means that the segment gets filled with content as is and will not be partitioned further.
        /// </summary>
        public static float GetLeafChance(int depth)
        {
            if (depth == 0) return 0.2f;
            if (depth == 1) return 0.5f;
            if (depth == 2) return 0.8f;
            if (depth == 3) return 0.95f;
            return 1f;
        }

        #endregion
    }
}
