using Fundatia.Illustrations.Birds;
using Fundatia.Illustrations.Clouds;
using Fundatia.Illustrations.Fence;
using Fundatia.Illustrations.Ground;
using Fundatia.Illustrations.House;
using Fundatia.Illustrations.Sky;
using Fundatia.Illustrations.Sun;
using Fundatia.Illustrations.Vegetation;
using Fundatia.Models.Bezier;
using Fundatia.Models.Poligon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Fundatia
{
    
    public partial class Fundatia : Form
    {
        Graphics graphics;
        Bitmap bitmap;
        float height;
        float width;
        float centerX;
        float centerY;

        Ground ground;
        Fence fence;
        Sky sky;
        House house;
        Sun sun;
        Cloud cloud;
        Cloud cloud2;
        Cloud cloud3;
        Cloud cloud4;
        Cloud cloud5;
        Cloud cloud6;
        FlockOfBirds flock;
        FlockOfBirds flock2;
        Bushes bushes;
        Mountain mountain;

        public Fundatia()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(bitmap);
            height = pictureBox1.Height;
            width = pictureBox1.Width;
            centerX = width / 2;
            centerY = height / 2;
        }

        public void paint()
        {
            pictureBox1.Image = bitmap;
        }

        public void DrawLandscape()
        {

            

            sky = new Sky(graphics, centerY*4/3, width);
            sky.Draw();

            sun = new Sun(graphics, centerX+50, 150, 50);
            sun.Draw();

            cloud = new Cloud(graphics, width-100, 70, Brushes.LightGray);
            cloud.Draw();

            cloud2 = new Cloud(graphics, width - 100, 140, new SolidBrush(ColorTranslator.FromHtml("#e6e6e6")));
            cloud2.Draw();

            Cloud cloud2_2 = new Cloud(graphics, width - 100, 200, Brushes.White);
            cloud2_2.Draw();

            //Cloud cloud2_3 = new Cloud(graphics, width - 100, 200, Brushes.White);
            //cloud2_3.Draw();


            cloud3 = new Cloud(graphics, width - 200, 70, Brushes.LightGray);
            cloud3.Draw();

            cloud4 = new Cloud(graphics, 100, 70, Brushes.White);
            cloud4.Draw();

            cloud5 = new Cloud(graphics, 120, 140, Brushes.LightGray);
            cloud5.Draw();

            cloud6 = new Cloud(graphics, 200, 70, Brushes.White);
            cloud6.Draw();


            PointF varf = new PointF(width - 200, 50);
            PointF stanga = new PointF(width - 700, centerY + 170);
            PointF dreapta = new PointF(width - 50, centerY + 170);
            float neregularitate = 110;

            Mountain mtn = new Mountain(graphics, varf, stanga, dreapta, neregularitate);
            mtn.Draw();

            ground = new Ground(graphics, centerY*4/3, height, width);
            ground.Draw();

            

            house = new House(graphics, height, width, centerX, centerY, listBox1);
            house.Draw();

            fence = new Fence(graphics, 130, 20, 50, 0, height * 9 / 11);
            fence.Draw();

            flock = new FlockOfBirds(graphics, 20, 200);
            flock.Draw();

            flock2 = new FlockOfBirds(graphics, width-200, 200);
            flock2.Draw();

            Forrest forrest = new Forrest(graphics, width - 100, height - 100);
            forrest.Draw();

            bushes = new Bushes(graphics, centerX, height - 100);
            bushes.Draw();


            paint();
        }

        private void Fundatia_Load(object sender, EventArgs e)
        {

            DrawLandscape();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
