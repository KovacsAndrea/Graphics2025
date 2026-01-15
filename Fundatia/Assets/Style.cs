using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundatia.Assets
{
    internal class Style
    {
        internal enum ColorStyle
        {
            InkBlack,
            PaperWhite,

            SoftGray,
            DarkSlate,

            OceanBlue,
            SkyBlue,

            ForestGreen,
            MintGreen,

            SunsetOrange,
            CoralRed,

            RoyalPurple,
            Lavender,

            GoldAccent
        }

        internal static Color GetColor(ColorStyle color)
        {
            switch (color)
            {
                case ColorStyle.InkBlack:
                    return Color.FromArgb(20, 20, 20);

                case ColorStyle.PaperWhite:
                    return Color.FromArgb(245, 245, 245);

                case ColorStyle.SoftGray:
                    return Color.FromArgb(200, 200, 200);

                case ColorStyle.DarkSlate:
                    return Color.FromArgb(45, 55, 65);

                case ColorStyle.OceanBlue:
                    return Color.FromArgb(30, 90, 160);

                case ColorStyle.SkyBlue:
                    return Color.FromArgb(135, 180, 230);

                case ColorStyle.ForestGreen:
                    return Color.FromArgb(40, 120, 75);

                case ColorStyle.MintGreen:
                    return Color.FromArgb(150, 220, 190);

                case ColorStyle.SunsetOrange:
                    return Color.FromArgb(255, 140, 60);

                case ColorStyle.CoralRed:
                    return Color.FromArgb(220, 80, 70);

                case ColorStyle.RoyalPurple:
                    return Color.FromArgb(90, 60, 140);

                case ColorStyle.Lavender:
                    return Color.FromArgb(190, 170, 230);

                case ColorStyle.GoldAccent:
                    return Color.FromArgb(215, 180, 90);

                default:
                    return Color.Black;
            }
        }
    }
}
