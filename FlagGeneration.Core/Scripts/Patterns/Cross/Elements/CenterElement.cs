using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class CenterElement : CrossElement
    {
        public CenterElement(Pattern_Cross pattern) : base(pattern) { }

        public override void DrawOuterLayer()
        {
            if (Pattern.HasCenterCircle)
            {
                Pattern.CenterCircleColor = Flag.GetRandomColor(Pattern.ActiveBackgroundColors);
                Flag.DrawCircle(Pattern.CrossCenter, Pattern.CenterCircleRadius, Pattern.CenterCircleColor);
                
            }
        }

        public override void DrawInnerLayer()
        {
            if (Pattern.HasInnerCenterCircle)
            {
                Pattern.InnerCenterCircleColor = Flag.GetRandomColor(Pattern.CenterCircleColor);
                Flag.DrawCircle(Pattern.CrossCenter, Pattern.CenterCircleRadius - ((Pattern.GreaterCrossThickness - Pattern.GreaterCrossInnerThickness) * 0.5f), Pattern.InnerCenterCircleColor);
            }
        }
    }
}
