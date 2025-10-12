            using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static FlagGeneration.Geometry;

namespace FlagGeneration
{
    class Coa_Framed : CoatOfArms
    {
        private enum FrameType
        {
            Circle,
            Star
        }

        private readonly Dictionary<FrameType, int> FrameTypes = new Dictionary<FrameType, int>()
        {
            { FrameType.Circle, 100 },
            { FrameType.Star, 50 }
        };

        public override void OnDraw()
        {
            float coaSize = 0f;

            // Draw Frame
            FrameType chosenFrameType = FrameTypes.GetWeightedRandomElement(R);
            switch(chosenFrameType)
            {
                case FrameType.Circle:
                    Flag.DrawCircle(Position, Size/2, PrimaryColor);
                    coaSize = Size * 0.8f;
                    break;

                case FrameType.Star:
                    int numCorners = R.Next(17) + 8;
                    float startAngle = 180;
                    float outerRadius = Size * 0.5f;
                    float innerRadius = outerRadius * R.Range(0.6f, 0.95f);

                    int numVertices = numCorners * 2;
                    Vector2[] vertices = new Vector2[numVertices];

                    // Create vertices
                    float angleStep = 360f / numVertices;
                    for (int i = 0; i < numVertices; i++)
                    {
                        float curAngle = startAngle + (i * angleStep);
                        bool outerCorner = i % 2 == 0;
                        float radius = outerCorner ? outerRadius : innerRadius;
                        float x = Position.X + (float)(radius * Math.Sin(DegreeToRadian(curAngle)));
                        float y = Position.Y + (float)(radius * Math.Cos(DegreeToRadian(curAngle)));
                        vertices[i] = new Vector2(x, y);
                    }

                    Flag.DrawPolygon(vertices, PrimaryColor);

                    coaSize = innerRadius * 2 * 0.8f;
                    break;
            }

            // Draw COA inside frame (frame has PrimaryColor as color)
            List<Color> forbiddenCoaColors = new List<Color>() { PrimaryColor };
            CoatOfArms coa = Flag.GetRandomCoa();
            coa.Draw(Flag, Position, coaSize, forbiddenCoaColors);
        }
    }
}
