using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model.Geometry
{
    public static class RectangleFactory
    {
        private static Random random = new Random();

        public static Rectangle Randomize(int canvasWidth, int canvasHeight)
        {
            int x = random.Next(20, canvasWidth - 100);
            int y = random.Next(20, canvasHeight - 100);
            int width = random.Next(30, 100);
            int length = random.Next(30, 100);

            return new Model.Rectangle(x, y, width, length, "Green");

        }




    }
}
