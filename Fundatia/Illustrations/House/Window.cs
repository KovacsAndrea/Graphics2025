using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.House
{
    internal class Window
    {
        private Graphics graphics;
        private float margin = 7;

        public Window(Graphics graphics)
        {
            this.graphics = graphics;
        }

        public void Draw(PointF center, float width, float height)
        {
            float x = center.X - width / 2;
            float y = center.Y - height / 2;

            // Rama maro exterioară
            graphics.FillRectangle(new SolidBrush(ColorTranslator.FromHtml("#3B2A1A")), x, y, width, height);

            float halfW = width / 2;
            float halfH = height / 2;
            float m = margin / 2; // margin aplicat doar între geamuri

            // 4 geamuri albastre, margin doar între ele

            // stânga-sus
            // stânga-sus
            DrawPane(x, y, halfW, halfH, margin, margin, m, m);

            // dreapta-sus
            DrawPane(x + halfW, y, halfW, halfH, m, margin, margin, m);

            // stânga-jos
            DrawPane(x, y + halfH, halfW, halfH, margin, m, m, margin);

            // dreapta-jos
            DrawPane(x + halfW, y + halfH, halfW, halfH, m, m, margin, margin);
        }

        private void DrawPane(
            float baseX, float baseY,
            float width, float height,
            float marginLeft, float marginTop,
            float marginRight, float marginBottom)
        {
            graphics.FillRectangle(
                new SolidBrush(ColorTranslator.FromHtml("#c8f8fa")),
                baseX + marginLeft,
                baseY + marginTop,
                width - marginLeft - marginRight,
                height - marginTop - marginBottom
            );
        }
    }
}
