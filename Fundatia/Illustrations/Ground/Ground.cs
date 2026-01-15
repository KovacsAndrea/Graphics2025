using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Ground
{
    internal class Ground
    {
        Graphics graphics;
        float groundHeight;
        float groundWidth;
        float groundStart;

        public Ground(Graphics graphics, float groundStart, float groundHeight, float groundWidth)
        {
            this.graphics = graphics;
            this.groundStart = groundStart;
            this.groundHeight = groundHeight;  
            this.groundWidth = groundWidth;

        }

        public void Draw()
        {
            PointF p1 = new PointF(0, groundStart);
            PointF p2 = new PointF(groundWidth, groundStart);
            PointF p3 = new PointF(groundWidth, groundHeight);
            PointF p4 = new PointF(0, groundHeight);
            PointF[] ground = { p1, p2, p3, p4 };
            Poligon poli = new Poligon(ground);

            LinearGradientBrush groundGradient = new LinearGradientBrush(
                new PointF(0, groundStart), 
                new PointF(0, groundHeight),   
                Color.YellowGreen,             
                Color.ForestGreen              
            );

            poli.FillPoligon(groundGradient, graphics);
        }

      
    }
}
