using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Models.Matrix
{
    public class Matrice
    {
        public float[,] values;
        public int n
        {
            get
            {
                return values.GetLength(0);
            }
            set
            {
                n = value;
            }
        }
        public int m
        {
            get
            {
                return values.GetLength(1);
            }
            set
            {
                m = value;
            }
        }

        public Matrice(int n, int m)
        {
            //this.n = n;
            //this.m = m;
            values = new float[n, m];
        }

        public Matrice(PointF[] points)
        {
            values = new float[2, points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                values[0, i] = points[i].X;
                values[1, i] = points[i].Y;
            }
        }

        public Matrice(float[,] values) { this.values = values; }

        public static Matrice MatriceRotatie(float angle)
        {
            Matrice m = new Matrice(2, 2);
            m.values[0, 0] = (float)Math.Cos(angle);
            m.values[0, 1] = -(float)Math.Sin(angle);
            m.values[1, 0] = (float)Math.Sin(angle);
            m.values[1, 1] = (float)Math.Cos(angle);
            return m;
        }

        public PointF[] Transform()
        {
            if (this.n != 2) return null;
            PointF[] res = new PointF[this.m];
            for (int i = 0; i < this.m; i++)
            {
                res[i].X = this.values[0, i];
                res[i].Y = this.values[1, i];
            }
            return res;
        }

        public static Matrice Empty;

        public static Matrice operator +(Matrice a, Matrice b)
        {
            if (a.m != b.m || a.n != b.n) return Empty;
            Matrice res = new Matrice(a.n, a.m);
            for (int i = 0; i < a.n; i++)
            {
                for (int j = 0; j < b.m; j++)
                {
                    res.values[i, j] = a.values[i, j] + b.values[i, j];
                }
            }
            return res;
        }

        //public static Matrice operator -(Matrice a, Matrice b)
        //{
        //    if (a.m != b.m || a.n != b.n) return Empty;
        //    Matrice res = new Matrice(a.n, a.m);
        //    for (int i = 0; i < a.n; i++)
        //    {
        //        for (int j = 0; j < b.n; j++)
        //        {
        //            res.values[i, j] = a.values[i, j] - b.values[i, j];
        //        }
        //    }
        //    return res;
        //}

        public static Matrice operator -(Matrice a, Matrice b)
        {
            return a + (-1 * b);
        }


        //public static Matrice operator*(Matrice a, Matrice b)
        //{
        //    if (a.m != b.n) return Empty;
        //    Matrice res = new Matrice(a.n, b.m);
        //    for (int i = 0; i < a.m; i++)
        //    {
        //        for (int j = 0; j < b.n; j++)
        //        {
        //            res.values[i, j] = 0;

        //            for (int k = 0; k < b.m; k++) {
        //                res.values[i, j] += a.values[i, k] * b.values[k, j];
        //            }
        //        }
        //    }
        //    return res;
        //}

        public static Matrice operator *(Matrice a, Matrice b)
        {
            // Check for compatibility: columns of A must equal rows of B
            if (a.m != b.n)
            {
                return Empty; // Or throw an exception
            }

            // Result matrix has rows of A and columns of B
            Matrice res = new Matrice(a.n, b.m);

            // Loop through each row of the result (and A)
            for (int i = 0; i < a.n; i++)
            {
                // Loop through each column of the result (and B)
                for (int j = 0; j < b.m; j++)
                {
                    res.values[i, j] = 0;

                    // Loop through the common dimension (columns of A / rows of B)
                    for (int k = 0; k < a.m; k++) // a.m or b.n, since they are equal
                    {
                        // Correct calculation
                        res.values[i, j] += a.values[i, k] * b.values[k, j];
                    }
                }
            }
            return res;
        }

        public static Matrice operator *(float a, Matrice b)
        {
            Matrice res = new Matrice(b.n, b.m);
            for (int i = 0; i < b.n; i++)
            {
                for (int j = 0; j < b.m; j++)
                {
                    res.values[i, j] = a * b.values[i, j];
                }
            }
            return res;
        }

    }
}
