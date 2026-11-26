using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FlagGeneration
{
    /// <summary>
    /// A filler that will segments with some kind of content. The same filler instance will fill segments the same way.
    /// </summary>
    public abstract class ShieldSegmentFiller
    {
        protected Flag Flag;
        protected Random R => Flag.R;

        public ShieldSegmentFiller(Flag flag)
        {
            Flag = flag;
        }
        public abstract int GetProbability(ShieldSegment refSegment);
        public abstract void Fill(ShieldSegment segment);
    }

    public class ShieldSegmentFiller_PrefabCoa : ShieldSegmentFiller
    {
        private string PrefabCoaPath;
        private Color BackgroundColor;
        private Color CoaColor;

        public ShieldSegmentFiller_PrefabCoa(Flag flag) : base(flag)
        {
            PrefabCoaPath = Coa_Prefab.GetRandomPrefabCoaPath(R);
            BackgroundColor = flag.GetRandomColor();
            CoaColor = flag.GetRandomColor(BackgroundColor);
        }

        public override int GetProbability(ShieldSegment refSegment)
        {
            return 100;
        }

        public override void Fill(ShieldSegment segment)
        {
            // Background
            segment.DrawBackground(BackgroundColor);

            // Coa
            float size = Math.Min(segment.BoundingBox.Width, segment.BoundingBox.Height);
            size *= 0.7f;

            SvgDocument prefab = SvgDocument.Open(PrefabCoaPath);

            SvgColourServer colServ = new SvgColourServer(CoaColor);
            prefab.Fill = colServ;
            prefab.Stroke = colServ;
            foreach (SvgElement elem in prefab.Children) Coa_Prefab.FillElement(elem, colServ);
            prefab.Width = size;
            prefab.Height = size;
            prefab.X = segment.Center.X - size / 2;
            prefab.Y = segment.Center.Y - size / 2;
            Flag.DrawSvgPrefab(prefab);
        }
    }
}
