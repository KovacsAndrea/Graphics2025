using Fundatia.Models.Matrix;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fundatia.Models.Poligon
{
    public class Engine
    {
        public static Matrice TransformPoligon(Poligon p)
        {
            return new Matrice(p.Transform());
        }

        public static Poligon TransformPoligon(Matrice m)
        {
            return new Poligon(m.Transform());
        }

        public static Matrice PointToMatrice(PointF p, int n)
        {
            float[,] values = new float[2, n];
            for (int i = 0; i < n; i++)
            {
                values[0, i] = p.X;
                values[1, i] = p.Y;
            }
            return new Matrice(values);
        }

        public static Poligon transformareRotatie(Poligon poligon, PointF punct, float angle)
        {
            Matrice P = Engine.TransformPoligon(poligon);
            Matrice C = Engine.PointToMatrice(punct, poligon.n);
            Matrice R = Matrice.MatriceRotatie(angle);
            Matrice tt = P - C;
            Matrice Pprim = R * (P - C) + C;
            //afisaj.Items.Add();
            //for (int i = 0; i < P.n; i++)
            //{
            //    string buffer = "";
            //    for (int j = 0; j < P.m; j++)
            //    {
            //        buffer += P.values[i, j].ToString() + " ";
            //    }
            //    afisaj.Items.Add(buffer);
            //}
            //for (int i = 0; i < C.n; i++)
            //{
            //    string buffer = "";
            //    for (int j = 0; j < C.m; j++)
            //    {
            //        buffer += C.values[i, j].ToString() + " ";
            //    }
            //    afisaj.Items.Add(buffer);
            //}
            //for (int i = 0; i < R.n; i++)
            //{
            //    string buffer = "";
            //    for (int j = 0; j < R.m; j++)
            //    {
            //        buffer += R.values[i, j].ToString() + " ";
            //    }
            //    afisaj.Items.Add(buffer);
            //}
            //for (int i = 0; i < Pprim.n; i++)
            //{
            //    string buffer = "";
            //    for (int j = 0; j < Pprim.m; j++)
            //    {
            //        buffer += Pprim.values[i, j].ToString() + " ";
            //    }
            //    afisaj.Items.Add(buffer);
            //}
            for (int i = 0; i < tt.n; i++)
            {
                string buffer = "";
                for (int j = 0; j < tt.m; j++)
                {
                    buffer += tt.values[i, j].ToString() + " ";
                }
            }
            return Engine.TransformPoligon(Pprim);
        }
    }
}
