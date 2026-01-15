using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Clouds
{
    internal class Cloud
    {
        public Graphics graphics;
        public float cx;
        public float cy;
        float raza = 60;
        Brush b;
        int n = 36;
        private Random rnd = new Random();

        public Cloud(Graphics graphics, float cx, float cy, Brush b)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
            this.b = b;
        }

        public void Draw()
        {
            Poligon p = new Poligon(n, cx, cy, raza, 0f);
            p.GeneratePoligonRegulat();

            DrawCloud(p);
        }

        public void DrawCloud(Poligon p)
        {
            if (p.raza > 20)
            {
                p.FillPoligon(b, graphics);

                for (int i = 0; i < n; i++)
                {
                    if (rnd.Next(10) == 0)
                    {
                        Poligon pnext = new Poligon(n, p.points[i].X, p.points[i].Y, (float)(p.raza * 0.75), 0f);
                        pnext.GeneratePoligonRegulat();
                        DrawCloud(pnext);
                    }
                }
            }
        }
    }
}
