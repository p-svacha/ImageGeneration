using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FlagGeneration
{
    /// <summary>
    /// All SVG Prefabs are from https://svgsilh.com/
    /// <br/>SVG's should be have an aspect ratio close to 1:1.
    /// </summary>
    class Coa_Prefab : CoatOfArms
    {
        public override void Draw(SvgDocument Svg, FlagMainPattern flag, Random R, Vector2 pos, float size, Color primaryColor, List<Color> flagColors)
        {
            // Resolve: <exe dir>\Resources\CoatOfArms
            string prefabDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "CoatOfArms");
            if (!Directory.Exists(prefabDir))
            {
                throw new DirectoryNotFoundException($"Prefab dir not found: {prefabDir}");
            }

            string[] files = Directory.GetFiles(prefabDir, "*.svg", SearchOption.AllDirectories);
            if (files.Length == 0)
            {
                throw new InvalidOperationException($"No .svg files found in {prefabDir}");
            }

            string chosenPath = files[R.Next(files.Length)];

            // Load the SVG from file
            SvgDocument prefab = SvgDocument.Open(chosenPath);
            prefab.Width = size;
            prefab.Height = size;
            prefab.X = pos.X - size / 2;
            prefab.Y = pos.Y - size / 2;
            SvgColourServer colServ = new SvgColourServer(primaryColor);
            prefab.Fill = colServ;
            prefab.Stroke = colServ;
            foreach (SvgElement elem in prefab.Children) FillElement(elem, colServ);

            Svg.Children.Add(prefab);
            
        }

        private void FillElement(SvgElement elem, SvgColourServer c)
        {
            if(!elem.Fill.Equals(new SvgColourServer(Color.Transparent))) elem.Fill = c;
            elem.Stroke = c;
            foreach (SvgElement elem2 in elem.Children) FillElement(elem2, c);
        }
    }
}
