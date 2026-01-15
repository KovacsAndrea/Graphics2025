using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.House
{
    internal class Door
    {
        private Graphics graphics;

        public Door(Graphics graphics)
        {
            this.graphics = graphics;
        }

        public void Draw(PointF center, float width, float height)
        {
            // colț stânga-sus
            float x = center.X - width / 2;
            float y = center.Y - height / 2;

            // corpul ușii
            graphics.FillRectangle(new SolidBrush(ColorTranslator.FromHtml("#3B2A1A")), x, y, width, height);

            // optional: mâner
            float handleRadius = width * 0.08f;
            float handleX = x + width * 0.8f;
            float handleY = y + height / 2;

            graphics.FillEllipse(Brushes.Beige, handleX - handleRadius / 2, handleY - handleRadius / 2, handleRadius, handleRadius);
        }
    }
}
