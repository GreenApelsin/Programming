using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Programming2.Model
{
    internal class AppColors
    {
        //Красный цвет при неправильно введённом значении.
        public static readonly Color ValidError = Color.LightPink;

        //Белый цвет при правильно введённом значении.
        public static readonly Color ValidOk = Color.White;

        //Салатовый цвет при отсутстви пересечения прямоугольников.
        public static readonly Color CollisionGreen = Color.FromArgb(127, 127, 255, 127);

        //Красный цвет при пересечении прямоугольников.
        public static readonly Color CollisionRed = Color.FromArgb(127, 255, 127, 127);
    }
}
