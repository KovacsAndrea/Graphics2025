using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Flower
    {
        public Graphics graphics;
        public float cx;
        public float cy;
        public Color color;

        public Flower(Graphics graphics, float cx, float cy, Color color)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
            this.color = color;
        }

        public void Draw()
        {
            int petalCount = 5; 
            float petalSize = 6; 
            float offset = 4;    
            using (Brush petalBrush = new SolidBrush(color))
            {
                for (int i = 0; i < petalCount; i++)
                {
                    double angle = (i * 2 * Math.PI) / petalCount;
                    float px = cx + (float)(Math.Cos(angle) * offset) - (petalSize / 2);
                    float py = cy + (float)(Math.Sin(angle) * offset) - (petalSize / 2);

                    graphics.FillEllipse(petalBrush, px, py, petalSize, petalSize);
                }
            }

            using (Brush centerBrush = new SolidBrush(Color.Yellow))
            {
                float centerSize = 5;
                graphics.FillEllipse(centerBrush, cx - (centerSize / 2), cy - (centerSize / 2), centerSize, centerSize);
            }
        }
    }
}
