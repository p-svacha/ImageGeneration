using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    public static class Helper
    {
        public static float DegToRad(float angle)
        {
            return (float)((Math.PI / 180f) * angle);
        }
    }
}
