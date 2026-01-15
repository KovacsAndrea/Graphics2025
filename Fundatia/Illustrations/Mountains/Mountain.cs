using System;
using System.Collections.Generic;
using System.Drawing;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Mountain
    {
        public Graphics graphics;
        private Random rnd = new Random();

        private Dictionary<string, PointF> midpoints = new Dictionary<string, PointF>();
        private PointF top;
        private PointF left;
        private PointF right;
        private float displacement;

        public Mountain(Graphics graphics, PointF top, PointF left, PointF right, float displacement)
        {
            this.graphics = graphics;
            this.top = top;
            this.left = left;
            this.right = right;
            this.displacement = displacement;
        }

        public void Draw()
        {
            midpoints.Clear(); 
            DivideTriangle(top, left, right, displacement, 4); 
        }

        private void DivideTriangle(PointF a, PointF b, PointF c, float disp, int depth)
        {
            if (depth == 0)
            {
                PointF[] points = { a, b, c };
                float height = a.Y;
                Color terrainColor;

                if (height < 170) 
                {
                    terrainColor = Color.FromArgb(245, 250, 255);
                }
                else if (height < 300)
                {
                    int gray = Math.Max(0, Math.Min(255, (int)(height / 2)));
                    terrainColor = Color.FromArgb(gray, gray, gray);
                }
                else 
                {
                    int r = Math.Max(0, Math.Min(255, (int)(height / 3) + 40));
                    int g = Math.Max(0, Math.Min(255, (int)(height / 4) + 20));
                    int bb = Math.Max(0, Math.Min(255, (int)(height / 6)));
                    terrainColor = Color.FromArgb(r, g, bb);
                }

                using (Brush brush = new SolidBrush(terrainColor))
                {
                    graphics.FillPolygon(brush, points);
                }

               
                return;
            }

            
            PointF midAB = GetCachedMidpoint(a, b, disp);
            PointF midBC = GetCachedMidpoint(b, c, disp * 0.5f);
            PointF midCA = GetCachedMidpoint(c, a, disp);

            float newDisp = disp * 0.5f;


            DivideTriangle(a, midAB, midCA, newDisp, depth - 1);
            DivideTriangle(midAB, b, midBC, newDisp, depth - 1);
            DivideTriangle(midCA, midBC, c, newDisp, depth - 1);
            DivideTriangle(midAB, midBC, midCA, newDisp, depth - 1);
        }

        private PointF GetCachedMidpoint(PointF p1, PointF p2, float disp)
        {

            string key = GetKey(p1, p2);

            if (midpoints.ContainsKey(key))
            {
                return midpoints[key];
            }


            float mx = (p1.X + p2.X) / 2;
            float my = (p1.Y + p2.Y) / 2;

            my += (float)((rnd.NextDouble() * 2 - 1) * disp);
            mx += (float)((rnd.NextDouble() * 2 - 1) * disp * 0.3f);

            PointF mid = new PointF(mx, my);
            midpoints[key] = mid;
            return mid;
        }

        private string GetKey(PointF p1, PointF p2)
        {
            float minX = Math.Min(p1.X, p2.X);
            float minY = Math.Min(p1.Y, p2.Y);
            float maxX = Math.Max(p1.X, p2.X);
            float maxY = Math.Max(p1.Y, p2.Y);
            return $"{minX:F2}_{minY:F2}_{maxX:F2}_{maxY:F2}";
        }
    }
}