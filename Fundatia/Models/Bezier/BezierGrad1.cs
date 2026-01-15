using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Models.Bezier
{
    public class BezierGrad1
    {
        PointF p1; PointF p2; PointF p3;
        Segment s1, s2;

        public BezierGrad1(PointF p1, PointF p2, PointF p3, int k)
        {
            Segment.k = k;
            s1 = new Segment(p1, p2);
            s2 = new Segment(p2, p3);
            this.p1 = p1;
            this.p2 = p2;
            this.p3 = p3;
        }

        public void DrawAll(Graphics handler)
        {
            s1.Draw(handler);
            s2.Draw(handler);
            PointF[] p1 = s1.intermediatePoints;
            PointF[] p2 = s2.intermediatePoints;
            for (int i = 0; i < p1.Length; i++)
            {
                Segment tmp = new Segment(p1[i], p2[i]);
                tmp.Draw(handler);
            }
        }

        public void Draw(Graphics handler)
        {
            int steps = 100;
            PointF prev = p1;

            using (Pen pen = new Pen(Color.Black, 3)) 
            {
                for (int i = 1; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    float x = (1 - t) * (1 - t) * p1.X + 2 * (1 - t) * t * p2.X + t * t * p3.X;
                    float y = (1 - t) * (1 - t) * p1.Y + 2 * (1 - t) * t * p2.Y + t * t * p3.Y;

                    PointF current = new PointF(x, y);
                    handler.DrawLine(pen, prev, current); 
                    prev = current;
                }
            }
        }
    }
}
