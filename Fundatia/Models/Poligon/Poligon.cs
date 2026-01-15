using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fundatia.Models.Poligon
{
    public class Poligon
    {
        public PointF[] points;
        public string fileName;
        public int n;
        public float cx; //coordonata x a centrului
        public float cy; //coordonata y a centrului 
        public float raza; //raza cercului circumscris a poligonului 
        public float f = 0; //unghiul de rotire a poligonului 
        public int height;
        public int width;
        public ListBox listbox;

        public Poligon() { }

        public Poligon(int n) 
        { 
            this.n = n;
            this.points = new PointF[n];
        }

        public Poligon(int n, float cx, float cy, float raza, float f)
        {
            this.n = n;
            this.cx = cx;
            this.cy = cy;
            this.raza = raza;
            this.f = f;
        }

        public Poligon(int n, float cx, float cy, int height, int width)
        {
            this.n = n;
            this.cx = cx;
            this.cy = cy;
            this.height = height;
            this.width = width;
        }

        public Poligon(PointF[] points){
            this.points = points;
            this.n = points.Length;
        }

        public Poligon(string fileName){
            this.fileName = fileName;
        }

        public void GeneratePoligonRegulat()
        {
            if (this.raza != null)
            {
                PointF[] coordonatePoligon = new PointF[n];
                float alpha = (float)(Math.PI * 2) / n;
                //se calculeaza alfa, adica unghiul dintre segmentele egale ale poligonului regulat
                for (int i = 0; i < n; i++) //Mergem prin fiecare vârf al poligonului
                {
                    float x = cx + raza * (float)Math.Cos(alpha * i + f);
                    float y = cy + raza * (float)Math.Sin(alpha * i + f);
                    coordonatePoligon[i] = new PointF(x, y);
                    //cos controleaza pozitia pe axa x (dreapta stanga)
                    //sin controleaza pozitia pe axa y (sus jos)
                    //cx si cy reprezinta centrul cercului poligonului
                    //f este unghiul de rotatie
                    if (listbox != null)
                    {
                        listbox.Items.Add(x);
                        listbox.Items.Add(y);
                    }
                }
                this.points = coordonatePoligon;
            }
        }



        public void GeneratePoligonNeregulat()
        {
            if (n < 3)
                return;

            Random rnd = new Random(Guid.NewGuid().GetHashCode());

            PointF[] randomPoints = new PointF[n];

            float left = cx - width / 2f;
            float right = cx +  width / 2f;
            float top = cy -  height / 2f;
            float bottom = cy +  height / 2f;

            // generam puncte random in dreptunghiul definit de centru si dimensiuni
            for (int i = 0; i < n; i++)
            {
                float x = (float)(left + rnd.NextDouble() * (right - left));
                float y = (float)(top + rnd.NextDouble() * (bottom - top));
                randomPoints[i] = new PointF(x, y);
            }

            // sortam punctele circular fata de centru pentru a evita intersectii
            randomPoints = randomPoints
                .OrderBy(p => Math.Atan2(p.Y - cy, p.X - cx))
                .ToArray();

            this.points = randomPoints;

        }

        public void ReadPoligonFromFile()
        {
            List<string> data = new List<string>();
            TextReader load = new StreamReader(fileName);
            string buffer;
            while ((buffer = load.ReadLine()) != null)
            {
                data.Add(buffer);
            }
            load.Close();
            points = new PointF[data.Count];
            for (int i = 0; i < data.Count; i++)
            {
                string[] split = data[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                float x = float.Parse(split[0]);
                float y = float.Parse(split[1]);
                points[i] = new PointF(x, y);
            }
        }

        public float Area()
        {
            float area = 0;
            int n = points.Length;
            for (int i = 0; i < n; i++)
            {
                area += points[i % n].X * points[(i + 1) % n].Y - points[(i + 1) % n].X * points[i % n].Y;
            }
            return Math.Abs(area / 2);
        }


        public void DrawPoints(Pen p, Brush b, Graphics g)
        {
            foreach (PointF _p in points)
            {
                g.FillEllipse(b, _p.X - 5, _p.Y - 5, 11, 11);
                g.DrawEllipse(p, _p.X - 5, _p.Y - 5, 11, 11);
            }
        }
        public void OutlinePoints(Pen p, Graphics g)
        {
            foreach (PointF _p in points)
            {
                g.DrawEllipse(p, _p.X - 5, _p.Y - 5, 11, 11);
            }
        }

        public void FillPoints(Brush b, Graphics g)
        {
            foreach (PointF _p in points)
            {
                g.FillEllipse(b, _p.X - 5, _p.Y - 5, 11, 11);
            }
        }

        public void DrawPoligon(Pen p, Brush b, Graphics g)
        {
            OutlinePoligon(p, g);
            FillPoligon(b, g);
        }

        public void OutlinePoligon(Pen p, Graphics g)
        {
            g.DrawPolygon(p, points);
        }

        public void FillPoligon(Brush b, Graphics g)
        {
            g.FillPolygon(b, points);
        }

        /// returneaza poligonul format din punctele de pe laturile poligonului, aflat la k1/k1+k2 de un varf si k2/k1+k2 de alt varf
        public Poligon DerivatVarignon(float k1, float k2)
        {
            float x, y;
            Poligon p = new Poligon(this.points.Length);
            
            for (int i = 0; i < n; i++)
            {
                x = (k1 * this.points[i % n].X + k2 * this.points[(i + 1) % n].X) / (k1 + k2);
                y = (k1 * this.points[i % n].Y + k2 * this.points[(i + 1) % n].Y) / (k1 + k2);
                p.points[i] = new PointF(x, y);
            }
            return p;
        }

        public float[,] Transform()
        {
            float[,] res = new float[2, this.n];
            for (int i = 0; i < this.n; i++)
            {
                res[0, i] = points[i].X;
                res[1, i] = points[i].Y;
            }
            return res;
        }

        //poligoane aleatoare
        //poligoane recursive
        //poligon regulat
        //poligon neregulat
    }
}
