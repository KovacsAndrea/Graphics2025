using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Forrest
    {
        public Graphics graphics;
        public float cx;
        public float cy;

        public Forrest(Graphics graphics, float cx, float cy)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
        }

        public void Draw()
        {
            Color pink = ColorTranslator.FromHtml("#fcb1f2");
            Color purple = ColorTranslator.FromHtml("#fc9292");
            Color peach = ColorTranslator.FromHtml("#fcd590");
            

            Tree tree2 = new Tree(graphics, cx-550, cy-80, purple);
            tree2.Draw();

            Tree tree = new Tree(graphics, cx, cy, pink);
            tree.Draw();

            Tree tree3 = new Tree(graphics, cx-100, cy+150, peach);
            tree3.Draw();
        }

    }
}
