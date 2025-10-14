using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public class CenterElement
    {
        protected Pattern_Cross Pattern;
        protected Flag Flag => Pattern.Flag;
        protected Random R => Flag.R;

        public CenterElement(Pattern_Cross pattern)
        {
            Pattern = pattern;
        }

        public void DrawOuterLayer()
        {
            if (Pattern.HasCenterCircle)
            {
                Pattern.CenterCircleColor = Flag.GetRandomColor(Pattern.ActiveBackgroundColors);
                Flag.DrawCircle(Pattern.CrossCenter, Pattern.CenterCircleRadius, Pattern.CenterCircleColor);
                
            }
        }

        public void DrawInnerLayer()
        {
            if (Pattern.HasInnerCenterCircle)
            {
                Pattern.InnerCenterCircleColor = Flag.GetRandomColor(Pattern.CenterCircleColor);
                Flag.DrawCircle(Pattern.CrossCenter, Pattern.CenterCircleRadius - ((Pattern.GreaterCrossThickness - Pattern.GreaterCrossInnerThickness) * 0.5f), Pattern.InnerCenterCircleColor);
            }
        }
    }
}
