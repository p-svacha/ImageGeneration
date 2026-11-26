using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static FlagGeneration.Coa_Shield;

namespace FlagGeneration
{
    /// <summary>
    /// A shield segment cut rules that will split a shield segment into multiple segments.
    /// </summary>
    public abstract class ShieldSegmentSplitRule
    {
        protected Coa_Shield Shield;
        protected Random R => Shield.R;

        public ShieldSegmentSplitRule(Coa_Shield shield)
        {
            Shield = shield;
        }

        public abstract int GetProbability(ShieldSegment segment);
        public abstract List<ShieldSegment> SplitSegment(ShieldSegment segment);
    }

    /// <summary>
    /// Splits a segment into 2 segments by cutting horizontally through the y center of the bounding box.
    /// </summary>
    public class ShieldSegmentSplitRule_HorizontalSplit : ShieldSegmentSplitRule
    {
        private const float SAME_ID_CHANCE = 0.5f;

        private bool SyncChildren;
        private int ChildDepth;
        private int[] ChildId;
        private bool[] ChildIsLeaf;

        public ShieldSegmentSplitRule_HorizontalSplit(Coa_Shield shield, int depth) : base(shield)
        {
            SyncChildren = R.Check(SAME_ID_CHANCE);

            ChildDepth = depth + 1;
            ChildId = new int[2];
            ChildIsLeaf = new bool[2];
            if (SyncChildren)
            {
                int id = ShieldSegment.GetNextId();
                ChildId[0] = id;
                ChildId[1] = id;

                bool isLeaf = R.Check(GetLeafChance(ChildDepth));
                ChildIsLeaf[0] = isLeaf;
                ChildIsLeaf[1] = isLeaf;
            }
            else
            {
                ChildId[0] = ShieldSegment.GetNextId();
                ChildId[1] = ShieldSegment.GetNextId();
                ChildIsLeaf[0] = R.Check(GetLeafChance(ChildDepth));
                ChildIsLeaf[1] = R.Check(GetLeafChance(ChildDepth));
            }
        }

        public override int GetProbability(ShieldSegment segment)
        {
            if (segment.BoundingBox.Height > segment.BoundingBox.Width) return 100;
            else return 40;
        }
        public override List<ShieldSegment> SplitSegment(ShieldSegment segment)
        {
            List<ShieldSegment> result = new List<ShieldSegment>();

            float y = segment.BoundingBox.Y + segment.BoundingBox.Height * 0.5f;
            var a = new PointF(segment.BoundingBox.Left - 1f, y);
            var b = new PointF(segment.BoundingBox.Right + 1f, y);
            SvgPath cutLine = Coa_Shield.MakeSvgLinePath(a, b);

            List<SvgPath> pieces = SvgCutUtils.CutShapeWithLine(segment.ClipShape, cutLine, 1f);

            // We expect exactly 2 pieces. If not, pick the two largest by area as a pragmatic fallback.
            if (pieces == null || pieces.Count == 0) throw new Exception("No pieces found after CutShapeWithLine");
            if (pieces.Count != 2) throw new Exception("Cut resulted in " + pieces.Count + " pieces instead of 2.");

            for (int i = 0; i < pieces.Count; i++)
            {
                ShieldSegment child = new ShieldSegment(Shield, ChildId[i], pieces[i], ChildDepth, ChildIsLeaf[i]);
                result.Add(child);
            }

            return result;
        }
    }

    /// <summary>
    /// Splits a segment into 2 segments by cutting vertically through the x center of the bounding box.
    /// </summary>
    public class ShieldSegmentSplitRule_VerticalSplit : ShieldSegmentSplitRule
    {
        private const float SAME_ID_CHANCE = 0.5f;

        private bool SyncChildren;
        private int ChildDepth;
        private int[] ChildId;
        private bool[] ChildIsLeaf;

        public ShieldSegmentSplitRule_VerticalSplit(Coa_Shield shield, int depth) : base(shield)
        {
            SyncChildren = R.Check(SAME_ID_CHANCE);

            ChildDepth = depth + 1;
            ChildId = new int[2];
            ChildIsLeaf = new bool[2];
            if (SyncChildren)
            {
                int id = ShieldSegment.GetNextId();
                ChildId[0] = id;
                ChildId[1] = id;

                bool isLeaf = R.Check(GetLeafChance(ChildDepth));
                ChildIsLeaf[0] = isLeaf;
                ChildIsLeaf[1] = isLeaf;
            }
            else
            {
                ChildId[0] = ShieldSegment.GetNextId();
                ChildId[1] = ShieldSegment.GetNextId();
                ChildIsLeaf[0] = R.Check(GetLeafChance(ChildDepth));
                ChildIsLeaf[1] = R.Check(GetLeafChance(ChildDepth));
            }
        }

        public override int GetProbability(ShieldSegment segment)
        {
            if (segment.BoundingBox.Width > segment.BoundingBox.Height) return 100;
            else return 40;
        }
        public override List<ShieldSegment> SplitSegment(ShieldSegment segment)
        {
            List<ShieldSegment> result = new List<ShieldSegment>();

            float x = segment.BoundingBox.X + segment.BoundingBox.Width * 0.5f;
            var a = new PointF(x, segment.BoundingBox.Top - 1f);
            var b = new PointF(x, segment.BoundingBox.Bottom + 1f);
            SvgPath cutLine = Coa_Shield.MakeSvgLinePath(a, b);

            List<SvgPath> pieces = SvgCutUtils.CutShapeWithLine(segment.ClipShape, cutLine, 1f);

            // We expect exactly 2 pieces. If not, pick the two largest by area as a pragmatic fallback.
            if (pieces == null || pieces.Count == 0) throw new Exception("No pieces found after CutShapeWithLine");
            if (pieces.Count != 2) throw new Exception("Cut resulted in " + pieces.Count + " pieces instead of 2.");

            for (int i = 0; i < pieces.Count; i++)
            {
                ShieldSegment child = new ShieldSegment(Shield, ChildId[i], pieces[i], ChildDepth, ChildIsLeaf[i]);
                result.Add(child);
            }

            return result;
        }
    }
}
