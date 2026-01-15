using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Birds
{
    internal class FlockOfBirds
    {
        public Graphics graphics;
        float cx;
        float cy;

        public FlockOfBirds(Graphics graphics, float cx, float cy)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
        }

        public void Draw()
        {
            int numberOfBirds = 15;
            Random rnd = new Random();

            for (int i = 0; i < numberOfBirds; i++)
            {
                
                float offsetX = i * (10 + rnd.Next(20)); 
                float offsetY = i * (10 + rnd.Next(20));

                Bird bird = new Bird(graphics, cx + offsetX, cy - offsetY);
                bird.Draw();
            }
        }
    }
}
