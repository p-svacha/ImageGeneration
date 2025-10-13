using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class Pattern_CoaOnly : FlagMainPattern
    {
        public enum Style
        {
            Plain,      // Just a coat of arms on a plain background
            Frame,      // Rectangular outside frame (Montenegro)
            Diamond,    // Diamond frame (Brazil)
            TopLeftRect // Mini-Flag on top left with coat of arms on the right (Fiji)
        }

        private Dictionary<Style, int> StyleProbabilities = new Dictionary<Style, int>()
        {
            {Style.Plain, 100 },
            {Style.Frame, 80 },
            {Style.Diamond, 60 },
            {Style.TopLeftRect, 40 },
        };

        private const float PLAIN_COA_TOP_LEFT_CORNER_CHANCE = 0.2f; // chance that coa is draw in top left corner in plain style

        private const float MIN_FRAME_SIZE = 0.05f; // relative to flag height
        private const float MAX_FRAME_SIZE = 0.3f; // relative to flag height
        private const float MAX_DIAMOND_FRAME_SIZE = 0.3f; // relative to flag height

        public Pattern_CoaOnly(Flag flag) : base(flag) { }

        protected override void DoApply()
        {
            Style style = StyleProbabilities.GetWeightedRandomElement(R);

            Flag.CoatOfArmsPosition = AreaCenter;

            Color bgColor, secColor;
            bgColor = Flag.GetRandomColor();
            List<Color> coaCandidateColors = new List<Color>();
            float minCoaSizeRel = 0, maxCoaSizeRel = 0; // relative to area height
            switch(style)
            {
                case Style.Plain:
                    Flag.CoatOfArmsForbiddenColors = new List<Color>() { bgColor };
                    minCoaSizeRel = 0.6f;
                    maxCoaSizeRel = 0.95f;
                    Flag.DrawRectangle(AreaX, AreaY, AreaWidth, AreaHeight, bgColor);
                    break;

                case Style.Frame:
                    secColor = Flag.GetRandomColor(bgColor);

                    float frameHeightRel = R.Range(MIN_FRAME_SIZE, MAX_FRAME_SIZE);
                    float frameSize = frameHeightRel * AreaHeight;
                    Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight, bgColor);
                    // Frame
                    Flag.DrawRectangle(frameSize, frameSize, AreaWidth - 2*frameSize, AreaHeight - 2*frameSize, secColor);

                    Flag.CoatOfArmsForbiddenColors = new List<Color>() { secColor };

                    minCoaSizeRel = 0.3f;
                    maxCoaSizeRel = 1f - (2f * frameHeightRel);
                    break;

                case Style.Diamond:
                    secColor = Flag.GetRandomColor(bgColor);

                    float frameSizeXRel = R.Range(0f, MAX_DIAMOND_FRAME_SIZE);
                    float frameSizeYRel = R.Range(0f, MAX_DIAMOND_FRAME_SIZE);
                    float frameSizeX = frameSizeXRel * AreaWidth;
                    float frameSizeY = frameSizeYRel * AreaHeight;
                    Flag.DrawRectangle(0, 0, AreaWidth, AreaHeight, bgColor);
                    // Frame
                    Vector2[] vertices = new Vector2[]
                    {
                        new Vector2(AreaWidth/2, frameSizeY),
                        new Vector2(AreaWidth - frameSizeX, AreaHeight / 2),
                        new Vector2(AreaWidth/2, AreaHeight - frameSizeY),
                        new Vector2(frameSizeX, AreaHeight/2)
                    };
                    Flag.DrawPolygon(vertices, secColor);

                    Flag.CoatOfArmsForbiddenColors = new List<Color>() { secColor };

                    minCoaSizeRel = 0.3f;
                    maxCoaSizeRel = 1f - (3 * Math.Max(frameSizeXRel, frameSizeYRel));
                    break;

                case Style.TopLeftRect:
                    // Background
                    Flag.DrawRectangle(AreaX, AreaY, AreaWidth, AreaHeight, bgColor);

                    // Rect
                    float minSizeRatio = 0.4f;
                    float maxSizeRatio = 0.6f;
                    float widthRatio = R.Range(minSizeRatio, maxSizeRatio);
                    float heightRatio = R.Range(minSizeRatio, maxSizeRatio);
                    float width = AreaWidth * widthRatio;
                    float height = AreaHeight * heightRatio;
                    Color rectColor = Flag.GetRandomColor(bgColor);
                    Rectangle rect = Flag.DrawRectangle(AreaX, AreaY, width, height, rectColor);

                    rect.FillWithCross();

                    // Coa properties
                    maxCoaSizeRel = (1f - widthRatio) * AreaAspectRatio * 0.85f;
                    minCoaSizeRel = maxCoaSizeRel * 0.4f;
                    Flag.CoatOfArmsForbiddenColors = new List<Color>() { bgColor };

                    float coaPosXRel = widthRatio + (1f - widthRatio) / 2;
                    float coaPosYRel = 0.5f;
                    Flag.CoatOfArmsPosition = new Vector2(AreaX + coaPosXRel * AreaWidth, AreaY + coaPosYRel * AreaHeight);
                    break;
            }

            

            float minCoaSize = AreaHeight * minCoaSizeRel;
            float maxCoaSize = AreaHeight * maxCoaSizeRel;
            Flag.CoatOfArmsSize = R.Range(minCoaSize, maxCoaSize);

            if (style == Style.Plain && R.Check(PLAIN_COA_TOP_LEFT_CORNER_CHANCE)) // Change position to top left corner
            {
                // Scale down a little
                Flag.CoatOfArmsSize *= R.Range(0.5f, 0.7f);

                float minMargin = AreaHeight * 0.01f;
                float maxMargin = AreaHeight * 0.12f;
                float maxMarginByCoaSize = AreaHeight - 2 * minMargin - Flag.CoatOfArmsSize;
                maxMargin = Math.Min(maxMargin, maxMarginByCoaSize);
                float margin = R.Range(minMargin, maxMargin);

                Flag.CoatOfArmsPosition = new Vector2(margin + Flag.CoatOfArmsSize / 2, margin + Flag.CoatOfArmsSize / 2);
            }

            Flag.ApplyCoatOfArms();
        }
    }
}
