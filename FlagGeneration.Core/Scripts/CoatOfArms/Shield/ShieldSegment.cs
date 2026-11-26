using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;

namespace FlagGeneration
{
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

        public ShieldSegment(Coa_Shield shield, int id, SvgPath clipShape, int depth, bool isLeaf)
        {
            Shield = shield;
            Id = id;
            Depth = depth;
            IsLeaf = isLeaf;
            ClipShape = clipShape;
        }

        public void DrawBackground(Color c)
        {
            Flag.DrawRectangle(BoundingBox.X, BoundingBox.Y, BoundingBox.Width, BoundingBox.Height, c);
        }
    }

    public enum ShieldSegmentType
    {
        EmptyRoot,
        Empty,
        EmptyLeaf,
        Circle,
        Polygon,
        Moon
    }
}
