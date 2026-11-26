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
        public override void OnDraw()
        {
            SvgDocument prefab = GetRandomPrefabCoa(R);
            prefab.Width = Size;
            prefab.Height = Size;
            prefab.X = Position.X - Size / 2;
            prefab.Y = Position.Y - Size / 2;
            SvgColourServer colServ = new SvgColourServer(PrimaryColor);
            prefab.Fill = colServ;
            prefab.Stroke = colServ;
            foreach (SvgElement elem in prefab.Children) FillElement(elem, colServ);
            

            Flag.DrawSvgPrefab(prefab);
        }

        public static void FillElement(SvgElement elem, SvgColourServer c)
        {
            if(!elem.Fill.Equals(new SvgColourServer(Color.Transparent))) elem.Fill = c;
            elem.Stroke = c;
            foreach (SvgElement elem2 in elem.Children) FillElement(elem2, c);
        }

        public static SvgDocument GetRandomPrefabCoa(Random R)
        {
            // Load the SVG from file
            return SvgDocument.Open(GetRandomPrefabCoaPath(R));
        }

        public static string GetRandomPrefabCoaPath(Random R)
        {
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
            FlagGenerator.DebugMessage("Chose prefab svg: " + chosenPath);

            return chosenPath;
        }
    }
}
