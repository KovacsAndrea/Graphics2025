using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Bushes
    {
        public Graphics graphics;
        public float cx;
        public float cy;

        public Bushes (Graphics graphics, float cx, float cy)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
        }

        public void Draw()
        {
            Random rnd = new Random();
            int numberOfFerns = 15; // câte ferigi mici într-un bush

            for (int i = 0; i < numberOfFerns; i++)
            {
                int offset = 80;
                // offset aleator mic pentru fiecare ferigă
                float offsetX = rnd.Next(-offset, offset); 
                float offsetY = rnd.Next(-offset, offset);   

                // înălțime aleator mică între 60-100px pentru variație
                float height = 30 + rnd.Next(141); // 60..100

                Feriga f = new Feriga(graphics, cx + offsetX, cy + offsetY, height);
                f.Draw(); // desenăm feriga
            }
        }

    }
}
