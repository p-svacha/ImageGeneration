using Svg;
using Svg.Pathing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;

namespace FlagGeneration
{
    public static class SvgCutUtils
    {
        /// <summary>
        /// Cuts a closed parent shape with a single-segment cut line (line/curve/arc) and
        /// returns the resulting two shapes as SvgPaths that follow the parent's curved boundary.
        /// Assumptions:
        /// - parentShape is a simple, closed path.
        /// - cutLine has exactly one segment and crosses the parent boundary twice.
        /// - For robustness, both paths are flattened using the given tolerance.
        /// </summary>
        public static List<SvgPath> CutShapeWithLine(SvgPath parentShape, SvgPath cutLine, float flattenTolerance = 1.0f)
        {
            if (parentShape == null) throw new ArgumentNullException(nameof(parentShape));
            if (cutLine == null) throw new ArgumentNullException(nameof(cutLine));

            // 1) Flatten inputs
            List<PointF> parentPoly = FlattenClosedPath(parentShape, flattenTolerance);
            if (parentPoly.Count < 3) throw new InvalidOperationException("Parent shape does not produce a valid polygon after flattening.");

            List<PointF> cutPolyline = FlattenSingleSegmentOpenPath(cutLine, flattenTolerance);
            if (cutPolyline.Count < 2) throw new InvalidOperationException("Cut line must flatten to at least two points.");

            // 2) Find intersections between parent polygon edges and the cut polyline
            List<Intersection> intersections = FindIntersections(parentPoly, cutPolyline);

            // Expect exactly 2 intersections for a clean split
            if (intersections.Count < 2)
                throw new InvalidOperationException($"Expected at least 2 intersections, found {intersections.Count}.");
            if (intersections.Count % 2 != 0)
                intersections = intersections.Take(intersections.Count - 1).ToList();
                // throw new InvalidOperationException($"Odd number of intersections ({intersections.Count}). Handle multi-cut cases explicitly.");

            // For now, take the first two intersections ordered along the cut polyline parameter u (0..M-1 chain).
            intersections.Sort((a, b) => a.CutU.CompareTo(b.CutU));
            Intersection iA = intersections[0];
            Intersection iB = intersections[1];

            // 3) Insert intersection points into parent polygon (so we can index-cleanly)
            InsertIntersectionPoint(parentPoly, ref iA);
            AdjustIntersectionIndexAfterInsertion(ref iB, in iA);
            InsertIntersectionPoint(parentPoly, ref iB);

            // Normalize indices (wrap around)
            iA.EdgeStartIndex = ModIndex(iA.EdgeStartIndex, parentPoly.Count);
            iB.EdgeStartIndex = ModIndex(iB.EdgeStartIndex, parentPoly.Count);

            // 4) Build two polygons by walking parent boundary between the two intersection points,
            //    then closing each with the cut polyline (forward for one, reverse for the other).

            // Points on the parent boundary at the intersections
            PointF pA = Lerp(parentPoly[iA.EdgeStartIndex], parentPoly[NextIdx(parentPoly, iA.EdgeStartIndex)], iA.EdgeT);
            PointF pB = Lerp(parentPoly[iB.EdgeStartIndex], parentPoly[NextIdx(parentPoly, iB.EdgeStartIndex)], iB.EdgeT);

            // After insertion, pA and pB are actual vertices at positions:
            int idxA = iA.InsertedVertexIndex;
            int idxB = iB.InsertedVertexIndex;

            // Gather parent path chain from A->B (inclusive of A and B)
            List<PointF> chainAB = WalkInclusive(parentPoly, idxA, idxB);

            // Gather parent path chain from B->A (inclusive)
            List<PointF> chainBA = WalkInclusive(parentPoly, idxB, idxA);

            // Gather cut polyline between the same param interval: A(uA) -> B(uB)
            List<PointF> cutAB = ExtractCutSegment(cutPolyline, iA.CutSegmentIndex, iA.CutT, iB.CutSegmentIndex, iB.CutT);

            // And the reverse: B->A
            List<PointF> cutBA = new List<PointF>(cutAB);
            cutBA.Reverse();

            // Compose polygons:
            // Poly1 = chainAB + cutBA (close with reverse cut)
            List<PointF> poly1 = ConcatenateClosed(chainAB, cutBA);

            // Poly2 = chainBA + cutAB
            List<PointF> poly2 = ConcatenateClosed(chainBA, cutAB);

            // 5) Convert to SvgPath
            SvgPath path1 = BuildPathFromPolyline(poly1);
            SvgPath path2 = BuildPathFromPolyline(poly2);

            return new List<SvgPath> { path1, path2 };
        }

        // ---------- Core geometry helpers ----------

        private struct Intersection
        {
            public int EdgeStartIndex;      // index of parentPoly vertex where the edge starts
            public float EdgeT;             // 0..1 along that parent edge
            public int CutSegmentIndex;     // index into cut polyline segment list
            public float CutT;              // 0..1 along that cut segment
            public float CutU;              // monotonic param along full cut polyline (segmentIndex + t)
            public int InsertedVertexIndex; // where we placed the inserted vertex in parentPoly
        }

        private static List<Intersection> FindIntersections(List<PointF> parentPoly, List<PointF> cutPolyline)
        {
            List<Intersection> ints = new List<Intersection>();

            int n = parentPoly.Count;
            int m = cutPolyline.Count;

            for (int i = 0; i < n; i++)
            {
                int inext = (i + 1) % n;
                PointF a = parentPoly[i];
                PointF b = parentPoly[inext];

                for (int s = 0; s < m - 1; s++)
                {
                    PointF c = cutPolyline[s];
                    PointF d = cutPolyline[s + 1];

                    if (SegmentSegmentIntersection(a, b, c, d, out float tEdge, out float tCut, out PointF ip))
                    {
                        Intersection inter = new Intersection
                        {
                            EdgeStartIndex = i,
                            EdgeT = tEdge,
                            CutSegmentIndex = s,
                            CutT = tCut,
                            CutU = s + tCut,
                            InsertedVertexIndex = -1
                        };
                        ints.Add(inter);
                    }
                }
            }

            return ints;
        }

        private static bool SegmentSegmentIntersection(PointF a, PointF b, PointF c, PointF d,
                                                       out float tAB, out float tCD, out PointF p)
        {
            // Solve a + t*(b-a) = c + u*(d-c)
            float x1 = a.X, y1 = a.Y;
            float x2 = b.X, y2 = b.Y;
            float x3 = c.X, y3 = c.Y;
            float x4 = d.X, y4 = d.Y;

            float den = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
            if (Math.Abs(den) < 1e-6f)
            {
                tAB = tCD = 0f;
                p = default;
                return false; // parallel or collinear (not handled here)
            }

            float pre = (x1 * y2 - y1 * x2);
            float post = (x3 * y4 - y3 * x4);
            float x = (pre * (x3 - x4) - (x1 - x2) * post) / den;
            float y = (pre * (y3 - y4) - (y1 - y2) * post) / den;

            // Compute params
            float abLen2 = (b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y);
            float cdLen2 = (d.X - c.X) * (d.X - c.X) + (d.Y - c.Y) * (d.Y - c.Y);
            if (abLen2 < 1e-12f || cdLen2 < 1e-12f)
            {
                tAB = tCD = 0f;
                p = default;
                return false;
            }

            tAB = ProjectParam(a, b, new PointF(x, y));
            tCD = ProjectParam(c, d, new PointF(x, y));

            bool onAB = tAB >= -1e-5f && tAB <= 1 + 1e-5f;
            bool onCD = tCD >= -1e-5f && tCD <= 1 + 1e-5f;

            p = new PointF(x, y);
            return onAB && onCD;
        }

        private static float ProjectParam(PointF a, PointF b, PointF p)
        {
            float vx = b.X - a.X;
            float vy = b.Y - a.Y;
            float wx = p.X - a.X;
            float wy = p.Y - a.Y;
            float denom = vx * vx + vy * vy;
            if (denom <= 1e-12f) return 0f;
            return (vx * wx + vy * wy) / denom;
        }

        private static void InsertIntersectionPoint(List<PointF> poly, ref Intersection inter)
        {
            int i = inter.EdgeStartIndex;
            int inext = NextIdx(poly, i);

            // Exact insertion point
            PointF p = Lerp(poly[i], poly[inext], inter.EdgeT);

            // Snap to existing vertices if extremely close
            if (Distance2(p, poly[i]) < 1e-8f)
            {
                inter.InsertedVertexIndex = i;
                return;
            }
            if (Distance2(p, poly[inext]) < 1e-8f)
            {
                inter.InsertedVertexIndex = inext;
                return;
            }

            // Insert after i (at the old inext position)
            int insertAt = inext;
            poly.Insert(insertAt, p);
            inter.InsertedVertexIndex = insertAt;
        }

        private static void AdjustIntersectionIndexAfterInsertion(ref Intersection target, in Intersection inserted)
        {
            if (inserted.InsertedVertexIndex < 0) return;

            // If both were on the same original edge, and the target lies after the inserted one along that edge,
            // then after insertion the target's edgeStart moves forward by 1.
            if (target.EdgeStartIndex == inserted.EdgeStartIndex)
            {
                if (target.EdgeT > inserted.EdgeT + 1e-7f)
                {
                    target.EdgeStartIndex += 1;
                }
                // else: target lies before the inserted vertex on the same edge -> no shift
                return;
            }

            // Otherwise, if the target's edge start index is at/after the newly inserted vertex position in the list, shift it.
            if (target.EdgeStartIndex >= inserted.InsertedVertexIndex)
            {
                target.EdgeStartIndex += 1;
            }
        }

        private static List<PointF> WalkInclusive(List<PointF> poly, int startIdx, int endIdx)
        {
            if (poly == null || poly.Count == 0) throw new ArgumentException("poly empty");
            int n = poly.Count;

            // Normalize and validate
            startIdx = ModIndex(startIdx, n);
            endIdx = ModIndex(endIdx, n);

            var result = new List<PointF>();
            int idx = startIdx;
            while (true)
            {
                if (idx < 0 || idx >= n) throw new ArgumentOutOfRangeException(nameof(idx), $"idx={idx}, n={n}");
                result.Add(poly[idx]);
                if (idx == endIdx) break;
                idx = (idx + 1) % n;
            }
            return result;
        }

        private static List<PointF> ExtractCutSegment(List<PointF> cutPolyline, int segIdxA, float tA, int segIdxB, float tB)
        {
            // Build the exact points along the cut polyline from A to B (forward direction)
            List<PointF> result = new List<PointF>();

            PointF a0 = cutPolyline[segIdxA];
            PointF a1 = cutPolyline[segIdxA + 1];
            PointF pA = Lerp(a0, a1, tA);

            PointF b0 = cutPolyline[segIdxB];
            PointF b1 = cutPolyline[segIdxB + 1];
            PointF pB = Lerp(b0, b1, tB);

            result.Add(pA);

            if (segIdxA == segIdxB)
            {
                // Same segment
                if (tB > tA)
                {
                    result.Add(pB);
                }
                else
                {
                    // Degenerate (should not happen under our 2-intersection assumption)
                    result.Add(pB);
                }
                return result;
            }

            // Add remaining points from the end of segIdxA
            result.Add(a1);

            // Add intermediate vertices
            for (int i = segIdxA + 1; i < segIdxB; i++)
            {
                result.Add(cutPolyline[i + 1]);
            }

            // Replace the last point with pB (make sure end is exactly at intersection)
            result[result.Count - 1] = pB;

            return result;
        }

        private static List<PointF> ConcatenateClosed(List<PointF> a, List<PointF> b)
        {
            List<PointF> res = new List<PointF>(a.Count + b.Count);
            res.AddRange(a);
            // Avoid duplicating the joint vertex if equal
            if (res.Count == 0 || !ApproximatelyEqual(res[res.Count - 1], b[0])) res.Add(b[0]);
            for (int i = 1; i < b.Count; i++) res.Add(b[i]);

            // Ensure closure by duplicating the first point as last (SvgClosePath will close too, but this helps numeric cleanliness)
            if (!ApproximatelyEqual(res[0], res[res.Count - 1])) res.Add(res[0]);
            return res;
        }

        private static SvgPath BuildPathFromPolyline(List<PointF> pts)
        {
            SvgPathSegmentList segs = new SvgPathSegmentList();
            if (pts.Count == 0) return new SvgPath { PathData = segs };

            segs.Add(new SvgMoveToSegment(pts[0]));
            for (int i = 1; i < pts.Count; i++)
            {
                segs.Add(new SvgLineSegment(pts[i - 1], pts[i]));
            }
            segs.Add(new SvgClosePathSegment());

            SvgPath path = new SvgPath { PathData = segs };
            return path;
        }

        // ---------- Flattening ----------

        private static List<PointF> FlattenClosedPath(SvgPath path, float tol)
        {
            List<PointF> pts = new List<PointF>();

            PointF? current = null;
            foreach (SvgPathSegment seg in path.PathData)
            {
                if (seg is SvgMoveToSegment m)
                {
                    current = m.Start; // MoveTo in Svg.NET stores start == end == move target
                                       // Start new contour
                    if (pts.Count == 0 || !ApproximatelyEqual(pts.Last(), m.End))
                        pts.Add(m.End);
                }
                else if (seg is SvgLineSegment l)
                {
                    AppendLine(pts, l.Start, l.End);
                    current = l.End;
                }
                else if (seg is SvgQuadraticCurveSegment q)
                {
                    AppendQuadratic(pts, q.Start, q.ControlPoint, q.End, tol);
                    current = q.End;
                }
                else if (seg is SvgCubicCurveSegment c)
                {
                    AppendCubic(pts, c.Start, c.FirstControlPoint, c.SecondControlPoint, c.End, tol);
                    current = c.End;
                }
                else if (seg is SvgArcSegment a)
                {
                    AppendArc(pts, a.Start, a.End, a.RadiusX, a.RadiusY, a.Angle, a.Size, a.Sweep, tol);
                    current = a.End;
                }
                else if (seg is SvgClosePathSegment)
                {
                    // Ensure closure
                    if (!ApproximatelyEqual(pts[0], pts.Last()))
                        pts.Add(pts[0]);
                }
            }

            // Guarantee closure
            if (pts.Count > 2 && !ApproximatelyEqual(pts[0], pts.Last()))
                pts.Add(pts[0]);

            // Remove duplicate consecutive points
            DedupConsecutive(pts);
            return pts;
        }

        private static List<PointF> FlattenSingleSegmentOpenPath(SvgPath path, float tol)
        {
            // Assumes exactly one drawable segment between a MoveTo and Close/End.
            List<PointF> pts = new List<PointF>();

            SvgPathSegment drawable = path.PathData.FirstOrDefault(seg => seg is not SvgMoveToSegment && seg is not SvgClosePathSegment);
            if (drawable == null)
                throw new InvalidOperationException("Cut line must contain a single drawable segment.");

            if (drawable is SvgLineSegment l)
            {
                AppendLine(pts, l.Start, l.End);
            }
            else if (drawable is SvgQuadraticCurveSegment q)
            {
                AppendQuadratic(pts, q.Start, q.ControlPoint, q.End, tol);
            }
            else if (drawable is SvgCubicCurveSegment c)
            {
                AppendCubic(pts, c.Start, c.FirstControlPoint, c.SecondControlPoint, c.End, tol);
            }
            else if (drawable is SvgArcSegment a)
            {
                AppendArc(pts, a.Start, a.End, a.RadiusX, a.RadiusY, a.Angle, a.Size, a.Sweep, tol);
            }
            else
            {
                throw new NotSupportedException($"Unsupported cut segment type: {drawable.GetType().Name}");
            }

            DedupConsecutive(pts);
            return pts;
        }

        private static void AppendLine(List<PointF> dst, PointF a, PointF b)
        {
            if (dst.Count == 0)
            {
                dst.Add(a);
                dst.Add(b);
            }
            else
            {
                if (!ApproximatelyEqual(dst.Last(), a)) dst.Add(a);
                dst.Add(b);
            }
        }

        private static void AppendQuadratic(List<PointF> dst, PointF p0, PointF p1, PointF p2, float tol)
        {
            int steps = EstimateCurveSteps(p0, p1, p2, tol);
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                PointF p = QuadEval(p0, p1, p2, t);
                if (dst.Count == 0 || !ApproximatelyEqual(dst.Last(), p)) dst.Add(p);
            }
        }

        private static void AppendCubic(List<PointF> dst, PointF p0, PointF c1, PointF c2, PointF p3, float tol)
        {
            int steps = EstimateCurveSteps(p0, c1, c2, p3, tol);
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                PointF p = CubicEval(p0, c1, c2, p3, t);
                if (dst.Count == 0 || !ApproximatelyEqual(dst.Last(), p)) dst.Add(p);
            }
        }

        // Simple arc flatten (ellipse), using angle subdivision
        private static void AppendArc(List<PointF> dst, PointF start, PointF end,
                                      float rx, float ry, float xAxisRotation,
                                      SvgArcSize size, SvgArcSweep sweep, float tol)
        {
            // Convert arc to center parameterization then sample.
            // For brevity, use a basic approximation: split into N segments based on arc length proxy.
            // If you need perfect accuracy, replace with a full SVG arc to poly algorithm.
            int steps = 24; // conservative; increase if needed
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                PointF p = Lerp(start, end, t); // fallback linear; replace with proper arc if arcs are common
                if (dst.Count == 0 || !ApproximatelyEqual(dst.Last(), p)) dst.Add(p);
            }
        }

        // ---------- Small utilities ----------

        private static int EstimateCurveSteps(PointF a, PointF b, PointF c, float tol)
        {
            // heuristic based on control polygon
            float dx = a.X - 2 * b.X + c.X;
            float dy = a.Y - 2 * b.Y + c.Y;
            float k = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)Math.Ceiling(Math.Pow(k / Math.Max(tol, 1e-3f), 0.333f) * 4));
            return Math.Min(256, steps);
        }

        private static int EstimateCurveSteps(PointF a, PointF b, PointF c, PointF d, float tol)
        {
            // heuristic using control net
            float k1x = b.X - a.X, k1y = b.Y - a.Y;
            float k2x = c.X - b.X, k2y = c.Y - b.Y;
            float k3x = d.X - c.X, k3y = d.Y - c.Y;
            float k = Math.Max(Length(new PointF(k1x, k1y)), Math.Max(Length(new PointF(k2x, k2y)), Length(new PointF(k3x, k3y))));
            int steps = Math.Max(3, (int)Math.Ceiling(k / Math.Max(tol, 1e-3f)));
            return Math.Min(512, steps);
        }

        private static float Length(PointF v) => (float)Math.Sqrt(v.X * v.X + v.Y * v.Y);

        private static void DedupConsecutive(List<PointF> pts)
        {
            for (int i = pts.Count - 2; i >= 0; i--)
            {
                if (ApproximatelyEqual(pts[i], pts[i + 1])) pts.RemoveAt(i + 1);
            }
        }

        private static bool ApproximatelyEqual(PointF a, PointF b)
        {
            return Math.Abs(a.X - b.X) <= 1e-5f && Math.Abs(a.Y - b.Y) <= 1e-5f;
        }

        private static double Distance2(PointF a, PointF b)
        {
            double dx = a.X - b.X, dy = a.Y - b.Y;
            return dx * dx + dy * dy;
        }

        private static int NextIdx(List<PointF> list, int i) => (i + 1) % list.Count;

        private static int ModIndex(int i, int n)
        {
            int r = i % n;
            return r < 0 ? r + n : r;
        }

        private static PointF Lerp(PointF a, PointF b, float t)
        {
            return new PointF(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        }

        private static PointF QuadEval(PointF p0, PointF p1, PointF p2, float t)
        {
            float u = 1 - t;
            return new PointF(
                u * u * p0.X + 2 * u * t * p1.X + t * t * p2.X,
                u * u * p0.Y + 2 * u * t * p1.Y + t * t * p2.Y
            );
        }

        private static PointF CubicEval(PointF p0, PointF c1, PointF c2, PointF p3, float t)
        {
            float u = 1 - t;
            float uu = u * u;
            float tt = t * t;
            return new PointF(
                uu * u * p0.X + 3 * uu * t * c1.X + 3 * u * tt * c2.X + tt * t * p3.X,
                uu * u * p0.Y + 3 * uu * t * c1.Y + 3 * u * tt * c2.Y + tt * t * p3.Y
            );
        }
    }
}
