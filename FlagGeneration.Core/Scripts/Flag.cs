using Svg;
using Svg.Pathing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    /// <summary>
    /// Object representing the flag during the generation process.
    /// <br/>Keeps track of useful information such as used colors.
    /// <br/>Provides useful functions to draw various elements on the flag and getting new colors.
    /// </summary>
    public class Flag
    {
        // Main elements
        private int Seed;
        private SvgDocument Svg;
        public Random R { get; private set; }
        private ColorManager ColorManager;

        // Dimensions
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Vector2 Center { get; private set; }

        // Render stack
        private SvgDefinitionList Defs;
        private Stack<SvgElement> TargetStack;

        // Colors
        private List<Color> Colors = new List<Color>();

        // Content
        public FlagMainPattern MainPattern { get; private set; }

        // Coat of Arms
        public bool IsCoatOfArmsApplied { get; private set; }
        public List<Color> CoatOfArmsForbiddenColors;  // Colors that cannot be used as the primary (outermost) color of the coat of arms
        public Vector2  CoatOfArmsPosition;     // Absolute position
        public float    CoatOfArmsSize;         // Absolute size

        // Probability tables
        private Dictionary<MainPatternId, int> MainPatterns = new Dictionary<MainPatternId, int>() // New patterns also need to be handled in GetMainPatternFromId()
        {
            { MainPatternId.Stripes, 100 },
            { MainPatternId.CoaOnly, 56 },
            { MainPatternId.Diagonal, 12 },
            { MainPatternId.Cross, 70 },
            { MainPatternId.ScatteredStripesAndSymbols, 32 },
            { MainPatternId.Checkers, 45 },
            { MainPatternId.Rays, 32 }
        };

        protected Dictionary<CoatOfArms, int> CoatOfArms = new Dictionary<CoatOfArms, int>()
        {
            { new Coa_Prefab(), 90 },
            { new Coa_SingleSymbol(), 100 },
            { new Coa_Framed(), 50 },
            { new Coa_SymbolCircle(), 60 },
            { new Coa_GeneratedSymbol(), 50 },
            { new Coa_Shield(), 20000 },
        };
        protected Dictionary<SymbolId, int> Symbols = new Dictionary<SymbolId, int>() // New symbols also have to be handled in GetSymbolFromId()
        {
            { SymbolId.DefaultStar, 80 },
            { SymbolId.Circle, 30 },
            { SymbolId.SpecialStar, 60 },
            { SymbolId.Cross, 20 }
        };

        /// <summary>
        /// Creates a new flag with the given seed and draws it on the given SvgDocument.
        /// </summary>
        public Flag(int seed, int width, int height, SvgDocument svg)
        {
            Seed = seed;
            Svg = svg;
            R = new Random(Seed);
            ColorManager = new ColorManager(R);

            Width = width;
            Height = height;
            Center = new Vector2(Width / 2f, Height / 2f);

            TargetStack = new Stack<SvgElement>();
            TargetStack.Push(svg); // root

            Defs = new SvgDefinitionList();
            svg.Children.Add(Defs);

            Colors = new List<Color>();

            MainPatternId mainPatternId = MainPatterns.GetWeightedRandomElement(R);
            FlagGenerator.DebugMessage("Chosen Main Pattern: " + mainPatternId.ToString());
            MainPattern = GetMainPatternFromId(mainPatternId);
            MainPattern.ApplyToWholeFlag();
        }

        #region MainPattern Handling

        private FlagMainPattern GetMainPatternFromId(MainPatternId id)
        {
            switch (id)
            {
                case MainPatternId.Checkers:
                    return new Pattern_Checkers(this);
                case MainPatternId.CoaOnly:
                    return new Pattern_CoaOnly(this);
                case MainPatternId.Cross:
                    return new Pattern_Cross(this);
                case MainPatternId.Diagonal:
                    return new Pattern_Diagonal(this);
                case MainPatternId.Rays:
                    return new Pattern_Rays(this);
                case MainPatternId.ScatteredStripesAndSymbols:
                    return new Pattern_ScatteredStripesAndSymbols(this);
                case MainPatternId.Stripes:
                    return new Pattern_Stripes(this);
                default:
                    throw new Exception("Unknown MainPatternId: " + id.ToString());
            }
        }

        #endregion

        #region Draw

        public void PushTarget(SvgElement container) => TargetStack.Push(container);

        public SvgElement PopTarget()
        {
            if (TargetStack.Count > 1) TargetStack.Pop();
            return TargetStack.Peek();
        }

        /// <summary>
        /// Draws a rectangle on the flag and returns it as an object that provides some additional functionality.
        /// </summary>
        public Rectangle DrawRectangle(float startX, float startY, float width, float height, Color c)
        {
            AddFlagColor(c);
            SvgRectangle svgRectangle = new SvgRectangle()
            {
                X = startX,
                Y = startY,
                Width = width,
                Height = height,
                Fill = new SvgColourServer(c)
            };
            TargetStack.Peek().Children.Add(svgRectangle);
            return new Rectangle(this, svgRectangle, startX, startY, width, height, c);
        }

        public void DrawPolygon(Vector2[] vertices, Color c)
        {
            AddFlagColor(c);
            SvgPointCollection points = new SvgPointCollection();
            foreach (Vector2 p in vertices)
            {
                points.Add(new SvgUnit(p.X));
                points.Add(new SvgUnit(p.Y));
            }

            SvgPolygon SvgPolygon = new SvgPolygon()
            {
                Points = points,
                Fill = new SvgColourServer(c),
                StrokeWidth = 0
            };
            TargetStack.Peek().Children.Add(SvgPolygon);
        }

        public void DrawCircle(Vector2 center, float radius, Color c)
        {
            AddFlagColor(c);
            SvgCircle SvgCircle = new SvgCircle()
            {
                CenterX = center.X,
                CenterY = center.Y,
                Radius = radius,
                Fill = new SvgColourServer(c)
            };
            TargetStack.Peek().Children.Add(SvgCircle);
        }

        public void DrawMoon(Vector2 position, float outerRadius, float innerRadius, float innerOffset, float angle, Color c)
        {
            AddFlagColor(c);

            // Calculate all relevant points
            Vector2 outerCenter = position;
            Vector2 innerCenter = Geometry.GetPointOnCircle(outerCenter, innerOffset, angle);
            List<Vector2> moonEnds = Geometry.FindCircleCircleIntersections(outerCenter, outerRadius, innerCenter, innerRadius);
            if (moonEnds.Count != 2) throw new Exception("No moon end points found with values:\nPosition: " + position + "\nOuterRadius: " + outerRadius + "\nInnerOffset: " + innerOffset + "\nInnerCenter: " + innerCenter + "\nInnerRadius: " + innerRadius);

            // Draw shape
            SvgPath svgPath = new SvgPath()
            {
                Fill = new SvgColourServer(c),
                StrokeWidth = 0,
            };
            svgPath.PathData = new SvgPathSegmentList();

            PointF startPoint = new PointF(moonEnds[0].X, moonEnds[0].Y);
            PointF endPoint = new PointF(moonEnds[1].X, moonEnds[1].Y);
            SvgMoveToSegment svgStartMove = new SvgMoveToSegment(startPoint);
            svgPath.PathData.Add(svgStartMove);

            SvgArcSegment outerArc = new SvgArcSegment(startPoint, outerRadius, outerRadius, 0, (innerRadius > outerRadius) ? SvgArcSize.Small : SvgArcSize.Large, SvgArcSweep.Negative, endPoint);
            svgPath.PathData.Add(outerArc);

            SvgArcSegment innerArc = new SvgArcSegment(endPoint, innerRadius, innerRadius, 0, SvgArcSize.Small, SvgArcSweep.Positive, startPoint);
            svgPath.PathData.Add(innerArc);

            TargetStack.Peek().Children.Add(svgPath);
        }

        public void DrawStar(Vector2 position, int numCorners, float angle, float outerRadius, float innerRadius, Color c)
        {
            float startAngle = angle + 180;

            int numVertices = numCorners * 2;
            Vector2[] vertices = new Vector2[numVertices];

            // Create vertices
            float angleStep = 360f / numVertices;
            for (int i = 0; i < numVertices; i++)
            {
                float curAngle = startAngle + (i * angleStep);
                bool outerCorner = i % 2 == 0;
                float radius = outerCorner ? outerRadius : innerRadius;
                float x = position.X + (float)(radius * Math.Sin(Geometry.DegreeToRadian(curAngle)));
                float y = position.Y + (float)(radius * Math.Cos(Geometry.DegreeToRadian(curAngle)));
                vertices[i] = new Vector2(x, y);
            }

            DrawPolygon(vertices, c);
        }

        public void DrawDefaultStar(Vector2 position, float radius, float angle, Color c)
        {
            DrawStar(position, 5, angle, radius, radius * 0.4f, c);
        }

        public void DrawSvgPrefab(SvgDocument prefab)
        {
            TargetStack.Peek().Children.Add(prefab);
        }

        public void DrawElement(SvgElement elem)
        {
            if (elem == null) throw new ArgumentNullException(nameof(elem));
            TargetStack.Peek().Children.Add(elem);
        }

        public void DrawSymbolLine(Vector2 lineStart, Vector2 lineEnd, int numSymbols, Symbol symbol, float symbolSize, Color symbolColor1, Color symbolColor2)
        {
            // FlagGenerator.DebugMessage("=====Drawing Symbol line: lineStart " + lineStart + ", lineEnd: " + lineEnd + ", numSymbols: " + numSymbols + ", symbolSize: " + symbolSize + ", Col1: " + symbolColor1 + ", Col2: " + symbolColor2);

            Vector2 line = (lineEnd - lineStart);
            Vector2 lineNorm = Vector2.Normalize(line);
            float lineLength = line.Length();

            float marginSum = lineLength - numSymbols * symbolSize;
            float margin = marginSum / (numSymbols + 1);
            float step = margin + symbolSize;

            // FlagGenerator.DebugMessage("len: " + lineLength + ", marginSum: " + marginSum + ", margin: " + margin + ", step: " + step);

            for (int i = 0; i < numSymbols; i++)
            {
                float distanceFromStart = (margin + symbolSize / 2) + i * step;
                Vector2 pos = lineStart + lineNorm * distanceFromStart;
                symbol.Draw(pos, symbolSize, angle: 0f, symbolColor1, symbolColor2);
            }
        }

        #endregion

        #region Render Groups

        /// <summary>
        /// Call this to start drawing things that is clipped within the bounds of the given rectangle.
        /// <br/>When done drawing stuff in the rectangle, call Flag.PopTarget().
        /// </summary>
        /// <param name="anchorRect">
        /// The rectangle that defines both the clipping region and the insertion position in the parent. Must already be part of the document tree.
        /// </param>
        public SvgGroup BeginClippedGroupAbove(SvgRectangle anchorRect)
        {
            // Define <clipPath id="..."> in <defs>
            var clip = new SvgClipPath { ID = $"clip_{Guid.NewGuid():N}" };
            var clipRect = new SvgRectangle
            {
                X = anchorRect.X,
                Y = anchorRect.Y,
                Width = anchorRect.Width,
                Height = anchorRect.Height
            };
            clip.Children.Add(clipRect);
            Defs.Children.Add(clip);

            // Create a group that references the clip with url(#id)
            var g = new SvgGroup
            {
                ClipPath = new Uri($"url(#{clip.ID})", UriKind.Relative) // Svg.NET 3.1 expects Uri
            };

            // Insert the group after the anchor so it draws above it
            var parent = anchorRect.Parent as SvgElement;
            InsertAfter(parent, anchorRect, g);

            // Make the new group the active target
            PushTarget(g);
            return g;
        }

        /// <summary>
        /// Start drawing into a group that is clipped by the given shape. Call PopTarget() when done.
        /// </summary>
        /// <param name="anchorShape">
        /// The visual element that defines the clipping area. Must already be attached to the document tree.
        /// </param>
        public SvgGroup BeginClippedGroupWithinShape(SvgVisualElement anchorShape)
        {
            if (anchorShape == null) throw new ArgumentNullException(nameof(anchorShape));
            SvgElement parent = anchorShape.Parent as SvgElement ?? throw new InvalidOperationException("Anchor shape has no parent; cannot insert.");

            // Build <clipPath> in <defs>
            SvgClipPath clip = new SvgClipPath { ID = $"clip_{Guid.NewGuid():N}" };

            // Deep clone the anchor shape into the clip (clipping uses the geometry of children).
            SvgVisualElement clone = (SvgVisualElement)anchorShape.DeepCopy();
            clone.Fill = null;
            clone.Stroke = null;

            clip.Children.Add(clone);
            Defs.Children.Add(clip);

            // Create the actual drawing group that references the clipPath
            var g = new SvgGroup
            {
                ClipPath = new Uri($"url(#{clip.ID})", UriKind.Relative)
            };

            // Insert the group after the anchor so it draws above it
            InsertAfter(parent, anchorShape, g);

            // Make the new group the active target
            PushTarget(g);
            return g;
        }

        /// <summary>
        /// Inserts an SVG node immediately after another node within the same parent element.
        /// <br/>If the reference node is not found or is the last child, the new node is appended at the end instead.
        /// </summary>
        private void InsertAfter(SvgElement parent, SvgElement after, SvgElement node)
        {
            if (parent == null)
                throw new InvalidOperationException("Anchor element has no parent; cannot insert.");

            var children = parent.Children;

            // Try to find anchor index (reference equality)
            int idx = children.IndexOf(after);

            // If not found, or anchor is the last child, just Add at the end
            if (idx < 0 || idx + 1 >= children.Count)
            {
                children.Add(node);
                return;
            }

            // Otherwise, insert right after the anchor
            children.Insert(idx + 1, node);
        }

        #endregion

        #region Color

        /// <summary>
        /// Returns a new color to be used for a flag element.
        /// <br/>Will never return a color in the forbiddenColors list.
        /// <br/>Prefers returning a color that already exists in the flag, but has a chance of returning a completely new color.
        /// <br/>The chance of reusing an already used color increases with the number of colors already in the flag.
        /// <br/>It is possible to mock the already used colors by passing the usedColors param.
        /// </summary>
        public Color GetRandomColor(List<Color> forbiddenColors = null, List<Color> usedColors = null)
        {
            if (forbiddenColors == null) forbiddenColors = new List<Color>();
            else forbiddenColors = new List<Color>(forbiddenColors); // make a copy just to be safe
            if (usedColors == null) usedColors = new List<Color>(Colors);

            // Return any non-forbidden color if flag doesn't yet contain any color 
            if (usedColors.Count == 0)
            {
                return ColorManager.GetRandomColor(forbiddenColors);
            }

            // Return any non-forbidden color if all used flag colors are forbidden
            if (usedColors.All(c => forbiddenColors.Contains(c)))
            {
                return ColorManager.GetRandomColor(forbiddenColors);
            }

            // Calculate chance that a completely new color is chosen
            float newColorChance;
            if (usedColors.Count == 1) newColorChance = 1f;
            else if (usedColors.Count == 2) newColorChance = 0.6f;
            else if (usedColors.Count == 3) newColorChance = 0.35f;
            else if (usedColors.Count == 4) newColorChance = 0.2f;
            else if (usedColors.Count == 5) newColorChance = 0.1f;
            else if (usedColors.Count == 6) newColorChance = 0.02f;
            else newColorChance = 0f;
                
            bool returnNewColor = R.Check(newColorChance);

            // Return any non-forbidden, not yet used color
            if (returnNewColor)
            {
                List<Color> forbiddenWithFlagColors = new List<Color>(forbiddenColors);
                forbiddenWithFlagColors.AddRange(usedColors);
                return ColorManager.GetRandomColor(forbiddenWithFlagColors);
            }

            // Return a random existing, non-forbidden color
            else
            {
                List<Color> candidates = new List<Color>();
                foreach (Color c in usedColors.Where(c => !forbiddenColors.Contains(c))) candidates.Add(c);
                return candidates.RandomElement(R);
            }
        }

        /// <summary>
        /// Returns a new color to be used for a flag element.
        /// <br/>Will never return a color in the forbiddenColors list.
        /// <br/>Prefers returning a color that already exists in the flag, but has a chance of returning a completely new color.
        /// <br/>The chance of reusing an existing color increases with the number of colors already in the flag.
        /// </summary>
        public Color GetRandomColor(params Color[] forbiddenColors)
        {
            return GetRandomColor(forbiddenColors.ToList());
        }

        public Color GetRandomUsedColor()
        {
            return Colors[R.Next(0, Colors.Count)];
        }

        public Color GetRandomUnusedColor()
        {
            return GetRandomColor(Colors);
        }

        /// <summary>
        /// Returns a list of x unused colors without duplicates.
        /// </summary>
        public List<Color> GetRandomUnusedColors(int amount)
        {
            List<Color> colors = new List<Color>(Colors);
            for (int i = 0; i < amount; i++) colors.Add(ColorManager.GetRandomColor(colors));
            return colors;
        }

        /// <summary>
        /// Registers a color as being used in this flag.
        /// </summary>
        private void AddFlagColor(Color c)
        {
            if (!Colors.Contains(c)) Colors.Add(c);
        }

        public List<Color> GetAllUsedColors()
        {
            return new List<Color>(Colors);
        }

        #endregion

        #region Symbols

        public Symbol GetRandomSymbol()
        {
            SymbolId chosenSymbolId = Symbols.GetWeightedRandomElement(R);
            return GetSymbolFromId(chosenSymbolId);
        }
        private Symbol GetSymbolFromId(SymbolId id)
        {
            switch (id)
            {
                case SymbolId.DefaultStar:
                    return new Symbol_Default_Star(this);
                case SymbolId.Circle:
                    return new Symbol_Circle(this);
                case SymbolId.SpecialStar:
                    return new Symbol_Special_Star(this);
                case SymbolId.Cross:
                    return new Symbol_Cross(this);
                default:
                    throw new Exception("No symbol found for id " + id);
            }
        }

        #endregion

        #region Coat of Arms

        public CoatOfArms GetRandomCoa()
        {
            return CoatOfArms.GetWeightedRandomElement(R);
        }

        /// <summary>
        /// Draws a random coat of arms according to the values in CoatOfArmsPosition, CoatOfArmsSize and CoatOfArmsPrimaryColor.
        /// </summary>
        public void ApplyCoatOfArms()
        {
            if(IsCoatOfArmsApplied) FlagGenerator.DebugMessage("Coat of Arms already applied to this flag.");
            CoatOfArms coa = GetRandomCoa();
            coa.Draw(this, CoatOfArmsPosition, CoatOfArmsSize, CoatOfArmsForbiddenColors);
            IsCoatOfArmsApplied = true;
        }

        #endregion

        #region Lines

        /// <summary>
        /// Modifies a line from startPoint to endPoint with a given thickness with a certain pattern that extends the thickness of the line by modifierWidth
        /// </summary>
        public void EnhanceLine(Vector2 startPoint, Vector2 endPoint, float lineThickness, LineModifierType modifierType, int numRepeats, float modifierWidth, Color lineColor)
        {
            if (modifierType == LineModifierType.None) return;

            Vector2 line = (endPoint - startPoint);
            float lineLength = line.Length();
            float step = lineLength / (numRepeats * 2 + 1);
            for (int i = 0; i < numRepeats; i++)
            {
                // Points in the center of the line
                Vector2 patternStartMidPoint = startPoint + line / lineLength * ((2 * i + 1) * step);
                Vector2 patternEndMidPoint = startPoint + line / lineLength * ((2 * i + 2) * step);
                Vector2 patternMidPoint = (patternStartMidPoint + patternEndMidPoint) / 2;

                // Vertices going from the center to the outside (thickness) of the line with normalized length
                Vector2 rightOffsetVector = Vector2.Normalize(new Vector2(line.Y, -line.X));
                Vector2 leftOffsetVector = Vector2.Normalize(new Vector2(-line.Y, line.X));

                // Useful values
                float halfThickess = lineThickness / 2f;

                if (modifierType == LineModifierType.Rectangles)
                {
                    Vector2[] vertices =
                    {
                        patternStartMidPoint + rightOffsetVector * (halfThickess + modifierWidth),
                        patternEndMidPoint + rightOffsetVector * (halfThickess + modifierWidth),
                        patternEndMidPoint + leftOffsetVector * (halfThickess + modifierWidth),
                        patternStartMidPoint + leftOffsetVector * (halfThickess + modifierWidth),
                    };
                    DrawPolygon(vertices, lineColor);
                }
                else if (modifierType == LineModifierType.Spikes)
                {
                    Vector2[] vertices =
                    {
                        patternStartMidPoint + rightOffsetVector * halfThickess,
                        patternMidPoint + rightOffsetVector * (halfThickess + modifierWidth),
                        patternEndMidPoint + rightOffsetVector * halfThickess,
                        patternEndMidPoint + leftOffsetVector * halfThickess,
                        patternMidPoint + leftOffsetVector * (halfThickess + modifierWidth),
                        patternStartMidPoint + leftOffsetVector * halfThickess,
                    };
                    DrawPolygon(vertices, lineColor);
                }
                else if (modifierType == LineModifierType.Hook)
                {
                    float offset = 30;
                    Vector2 hookMidStart = patternStartMidPoint - Vector2.Normalize(line) * offset;
                    Vector2 hookMidEnd = patternEndMidPoint - Vector2.Normalize(line) * offset;
                    Vector2[] vertices =
                    {
                        patternStartMidPoint + rightOffsetVector * halfThickess,
                        hookMidStart + rightOffsetVector * (halfThickess + modifierWidth),
                        hookMidEnd + rightOffsetVector * (halfThickess + modifierWidth),
                        patternEndMidPoint + rightOffsetVector * (halfThickess),
                        patternEndMidPoint + leftOffsetVector * (halfThickess),
                        hookMidEnd + leftOffsetVector * (halfThickess + modifierWidth),
                        hookMidStart + leftOffsetVector * (halfThickess + modifierWidth),
                        patternStartMidPoint + leftOffsetVector * (halfThickess),
                    };
                    DrawPolygon(vertices, lineColor);
                }
            }
        }

        #endregion

        #region Helper Functions

        public float ClosestDistanceToFlagEdge(Vector2 p)
        {
            float min = p.X;
            if (Width - p.X < min) min = Width - p.X;
            if (p.Y < min) min = p.Y;
            if (Height - p.Y < min) min = Height - p.Y;
            return min;
        }

        #endregion
    }
}
