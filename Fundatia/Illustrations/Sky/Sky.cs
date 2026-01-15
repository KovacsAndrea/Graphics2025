using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Sky
{
    internal class Sky
    {
        Graphics graphics;
        float skyHeight;
        float skyWidth;

        public Sky(Graphics graphics, float skyHeight, float skyWidth)
        {
            this.graphics = graphics;
            this.skyHeight = skyHeight;
            this.skyWidth = skyWidth;

        }

        public void Draw()
        {
            PointF p1 = new PointF(0, 0);
            PointF p2 = new PointF(skyWidth, 0);
            PointF p3 = new PointF(skyWidth, skyHeight);
            PointF p4 = new PointF(0, skyHeight);
            PointF[] ground = { p1, p2, p3, p4 };
            Poligon poli = new Poligon(ground);
            LinearGradientBrush skyGradient = new LinearGradientBrush(
                new PointF(0, 0),   
                new PointF(0, skyHeight),      
                Color.DeepSkyBlue,         
                Color.LightSkyBlue            
            );

            poli.FillPoligon(skyGradient, graphics);


              
        }
    }
}
