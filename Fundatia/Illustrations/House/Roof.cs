using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.House
{
    internal class Roof
    {
        private Graphics graphics;
        private int level; // nivel de recursie

        public Roof(Graphics graphics, int level)
        {
            this.graphics = graphics;
            this.level = level;
        }

        public void Draw(PointF p1, PointF p2, PointF p3)
        {
            DrawSierpinski(p1, p2, p3, level);
        }

        private void DrawSierpinski(PointF a, PointF b, PointF c, int level)
        {
            if (level == 0)
            {
                PointF[] triangle = { a, b, c };
                graphics.FillPolygon(Brushes.Maroon, triangle);
                return;
            }

            // mijloacele laturilor
            PointF ab = MidPoint(a, b);
            PointF bc = MidPoint(b, c);
            PointF ca = MidPoint(c, a);

            PointF[] cutTriangle = { ab, bc, ca };
            graphics.FillPolygon(Brushes.IndianRed, cutTriangle);


            // desenăm cele 3 triunghiuri exterioare
            DrawSierpinski(a, ab, ca, level - 1);
            DrawSierpinski(ab, b, bc, level - 1);
            DrawSierpinski(ca, bc, c, level - 1);
        }

        private PointF MidPoint(PointF p1, PointF p2)
        {
            return new PointF(
                (p1.X + p2.X) / 2,
                (p1.Y + p2.Y) / 2
            );
        }
    }
}
