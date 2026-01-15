using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Illustrations.Fence
{
    internal class Fence
    {
        public Graphics graphics;
        public float fenceHeight;
        public float fenceWidth;
        public int plankNumber;
        public float cx;
        public float cy;
        public float spacing;
        Color[] pastelBrowns = new Color[]
       {
            ColorTranslator.FromHtml("#3B2A1A"), // rich dark brown (very dark base)                     :contentReference[oaicite:1]{index=1}
            ColorTranslator.FromHtml("#7B4B3A"), // chestnut brown                                               :contentReference[oaicite:2]{index=2}
            ColorTranslator.FromHtml("#836953"), // pastel brown medium                                          :contentReference[oaicite:3]{index=3}
            ColorTranslator.FromHtml("#8B6C5C"), // slightly warmer brown                                        :contentReference[oaicite:4]{index=4}
            ColorTranslator.FromHtml("#A88F7A"), // darker pastel brown                                            :contentReference[oaicite:5]{index=5}
            ColorTranslator.FromHtml("#C69C6D"), // caramel brown                                                    :contentReference[oaicite:6]{index=6}
            ColorTranslator.FromHtml("#BFA6A0"), // pastel cocoa light brown                                       :contentReference[oaicite:7]{index=7}
            ColorTranslator.FromHtml("#D2B48C"), // tan (lighter brown)                                            :contentReference[oaicite:8]{index=8}
            ColorTranslator.FromHtml("#D4B59C"), // soft beige (light pastel brown)                                :contentReference[oaicite:9]{index=9}
            ColorTranslator.FromHtml("#FAEBD7")  // very light tan (almost cream brown)                            :contentReference[oaicite:10]{index=10}
       };

        public Fence(Graphics graphics) 
        {
            this.graphics = graphics;
        }

        public Fence(Graphics graphics, float fenceHeight, float fenceWidth, int plankNumber, float cx, float cy) : this(graphics)
        {
            this.fenceHeight = fenceHeight;
            this.fenceWidth = fenceWidth;
            this.plankNumber = plankNumber;
            this.cx = cx;
            this.cy = cy;
            this.spacing = this.fenceWidth/2;
        }

        public void Draw()
        {
            Random rnd = new Random();


            for (int i = 0; i < plankNumber; i++)
            {

                Poligon p = new Poligon(10, cx, cy, (int)fenceHeight, (int)fenceWidth);
                p.GeneratePoligonNeregulat();

                Color col = pastelBrowns[rnd.Next(pastelBrowns.Length)];
                Brush brush = new SolidBrush(col);

                p.FillPoligon(brush, graphics);
                p.OutlinePoligon(Pens.Black, graphics);
                cx = spacing * (i + 1);
            }
        }
    }
}
