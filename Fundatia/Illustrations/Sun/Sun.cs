using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Sun
{
    internal class Sun
    {
        public Graphics graphics;
        public float cx; 
        public float cy;
        public float raza;
        public Sun(Graphics graphics, float cx, float cy, float raza) {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
            this.raza = raza;
        }

        public void Draw()
        {
            Poligon sun = new Poligon(40, cx, cy, raza, 0);
            sun.GeneratePoligonRegulat();
            sun.DrawPoligon(Pens.Black, Brushes.Gold, graphics);
            Poligon rays = new Poligon(6, cx, cy, raza*4, 0);
            rays.GeneratePoligonRegulat();
            //rays.DrawPoligon(Pens.Black, Brushes.Yellow, graphics);
            DrawRays(rays, 10);
        }

        public void DrawRays(Poligon rays, int center)
        {
            foreach(PointF _p in rays.points)
            {
                if(center> 255) { center = 255; }
                {
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(center, Color.Gold)))
                    {
                        graphics.FillEllipse(brush, _p.X - 35, _p.Y - 35, 50, 50);
                    }
                }
            }
            if(rays.Area() > 500)
            {
                rays = rays.DerivatVarignon(1, 2);
                DrawRays(rays, center + 10);
            }
        }

    }
}
