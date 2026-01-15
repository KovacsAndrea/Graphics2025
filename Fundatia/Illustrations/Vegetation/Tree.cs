using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Vegetation
{
    internal class Tree
    {
        public Graphics graphics;
        public float cx;
        public float cy;
        public Color color;
        public Random rnd = new Random();

        public Tree(Graphics graphics, float cx, float cy, Color color)
        {
            this.graphics = graphics;
            this.cx = cx;
            this.cy = cy;
            this.color = color;
        }

        public void Draw()
        {
            // Parametrii inițiali: 
            // Lungime: 100, Unghi: -90 grade (vertical sus), Adâncime: 6 niveluri
            DrawBranch(cx, cy, 100, -90, 7);
        }

        private void DrawBranch(float x, float y, float length, float angle, int depth)
        {
            if (depth == 0) return;

            // Calculăm punctul final al ramurii folosind coordonate polare
            float x2 = x + (float)(Math.Cos(angle * Math.PI / 180.0) * length);
            float y2 = y + (float)(Math.Sin(angle * Math.PI / 180.0) * length);

            // Setăm grosimea liniei în funcție de adâncime (trunchiul e mai gros)
            Pen pen = new Pen(ColorTranslator.FromHtml("#3B2A1A"), depth);
            graphics.DrawLine(pen, x, y, x2, y2);

            if (depth == 1 && rnd.Next(1, 11) == 1)
            {
                Flower flower = new Flower(graphics, x2, y2, color);
                flower.Draw();
            }

            // Factori de scalare și unghiuri pentru ramificație
            float newLength = length * 0.75f;

            // Creăm ramificații (L-System Rule: F -> F[+F][-F])
            // Ramura dreapta
            DrawBranch(x2, y2, newLength, angle + 25, depth - 1);
            // Ramura stânga
            DrawBranch(x2, y2, newLength, angle - 25, depth - 1);
            // O ramură centrală pentru a-l face mai "stufos"
            DrawBranch(x2, y2, newLength * 0.8f, angle + 5, depth - 1);
        }
    }
}
