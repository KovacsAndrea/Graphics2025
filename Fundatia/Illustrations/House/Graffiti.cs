using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.House
{
    public class Graffiti
    {
        private Graphics graphics;
        private int maxIter;

        public Graffiti(Graphics graphics, int maxIter = 100)
        {
            this.graphics = graphics;
            this.maxIter = maxIter;
        }

        public void Draw(RectangleF rect)
        {
            int w = (int)rect.Width;
            int h = (int)rect.Height;

            Bitmap bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            double xMin = -2.5, xMax = 1;
            double yMin = -1, yMax = 1;

            for (int px = 0; px < w; px++)
            {
                for (int py = 0; py < h; py++)
                {
                    double a = xMin + (xMax - xMin) * px / w;
                    double b = yMin + (yMax - yMin) * py / h;

                    double ca = a;
                    double cb = b;

                    double zx = 0, zy = 0;
                    int iter = 0;

                    while (zx * zx + zy * zy <= 4 && iter < maxIter)
                    {
                        double temp = zx * zx - zy * zy + ca;
                        zy = 2 * zx * zy + cb;
                        zx = temp;
                        iter++;
                    }

                    if (iter == maxIter)
                    {
                        // INSIDE Mandelbrot → NEGRU
                        bmp.SetPixel(px, py, ColorTranslator.FromHtml("#ccb8a9"));
                    }
                    else
                    {
                        // OUTSIDE Mandelbrot → TRANSPARENT
                        bmp.SetPixel(px, py, Color.FromArgb(0, 0, 0, 0));
                    }
                }
            }

            graphics.DrawImage(bmp, rect.X, rect.Y);
        }
    }
}
