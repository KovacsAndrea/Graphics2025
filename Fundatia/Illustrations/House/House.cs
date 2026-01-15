
using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fundatia.Illustrations.House
{
    internal class House
    {
        public Graphics graphics;
        public float height;
        public float width;
        public float cx;
        public float cy;
        public ListBox listbox;
        public House(Graphics graphics, float height, float width, float cx, float cy, ListBox listbox) {
            this.graphics = graphics;  
            this.height = height;
            this.width = width;
            this.cx = cx;
            this.cy = cy;
            this.listbox = listbox;
        }
        public void Draw()
        {
            Poligon frontWall = new Poligon(5, cx/2, cy, 200f, (float)-(Math.PI/10));
            frontWall.GeneratePoligonRegulat();
            frontWall.DrawPoligon(Pens.Black, Brushes.Beige, graphics);

            PointF p1 = new PointF(285, 50);
            PointF p2 = new PointF(510, 300);
            PointF p3 = new PointF(60, 300);
            PointF[] roofCoord = { p1, p2, p3 };

            RectangleF perimeter = new RectangleF(150, 300, 300, 200);
            // Schimbă Grafitti cu Graffiti (ff, nu tt)
            Graffiti graffiti = new Graffiti(graphics, 150);
            graffiti.Draw(perimeter);

            Roof roof = new Roof(graphics, 7);
            roof.Draw(p1, p2, p3);

            Poligon roofwindow = new Poligon(36, cx / 2, cy - 150, 40f, 0);
            roofwindow.GeneratePoligonRegulat();
            roofwindow.FillPoligon(new SolidBrush(ColorTranslator.FromHtml("#3B2A1A")), graphics);

            Poligon roofwindowglass = new Poligon(36, cx / 2, cy - 150, 30f, 0);
            roofwindowglass.GeneratePoligonRegulat();
            roofwindowglass.FillPoligon(new SolidBrush(ColorTranslator.FromHtml("#c8f8fa")), graphics);

            Window window = new Window(graphics);
            window.Draw(new PointF(185, 350), 60, 60);
            window.Draw(new PointF(385, 350), 60, 60);

            Door door = new Door(graphics);
            door.Draw(new PointF(285, 445), 70, 120);
        }
    }
}
