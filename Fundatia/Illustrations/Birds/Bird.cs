using Fundatia.Models.Bezier;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Birds
{
    internal class Bird
    {
        Graphics graphics;
        public float cx;
        public float cy;

        public Bird(Graphics graphics, float cx, float cy)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
        }

        public void Draw()
        {
            PointF p1 = new PointF(cx, cy);
            PointF p2 = new PointF(cx + 10, cy - 10);
            PointF p3 = new PointF(cx + 20, cy);
            PointF p4 = new PointF(cx + 20, cy);
            PointF p5 = new PointF(cx + 30, cy - 10);
            PointF p6 = new PointF(cx + 40, cy);

            BezierGrad1 b = new BezierGrad1(p1, p2, p3, 20);
            b.Draw(graphics);

            BezierGrad1 b2 = new BezierGrad1(p4, p5, p6, 20);
            b2.Draw(graphics);
        }
    }
}
