using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Feriga
    {
        public Graphics graphics;
        public float cx;
        public float cy;
        public float height = 150;
        public int n = 10000;

        public Feriga(Graphics graphics, float cx, float cy, float height)
        {
            this.graphics = graphics;
            this.cx = cx;   
            this.cy = cy;
            this.height = height;
        }

        public void Draw()
        {
            double x = 0;
            double y = 0;
            Random rnd = new Random();

            double scaleY = height / 10.0;  
            double scaleX = scaleY;   

            Brush brush = new SolidBrush(ColorTranslator.FromHtml("#014d25")); 

            for (int i = 0; i < n; i++)
            {
                double nextX, nextY;
                double r = rnd.NextDouble();

                if (r < 0.01)
                {
                    nextX = 0;
                    nextY = 0.16 * y;
                }
                else if (r < 0.86)
                {
                    nextX = 0.85 * x + 0.04 * y;
                    nextY = -0.04 * x + 0.85 * y + 1.6;
                }
                else if (r < 0.93)
                {
                    nextX = 0.2 * x - 0.26 * y;
                    nextY = 0.23 * x + 0.22 * y + 1.6;
                }
                else
                {
                    nextX = -0.15 * x + 0.28 * y;
                    nextY = 0.26 * x + 0.24 * y + 0.44;
                }

                x = nextX;
                y = nextY;

                float px = cx + (float)(x * scaleX);
                float py = cy - (float)(y * scaleY); // invers pentru canvas

                graphics.FillRectangle(brush, px, py, 1, 1);
            }
        }
    }
}
