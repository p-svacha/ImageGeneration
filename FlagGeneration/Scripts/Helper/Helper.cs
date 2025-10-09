using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public static class Helper
    {
        public static float RandomRange(Random R, float min, float max)
        {
            return (float)R.NextDouble() * (max - min) + min;
        }

        public static int RandomRange(Random R, int min, int max)
        {
            return R.Next(max - min + 1) + min;
        }
    }
}
