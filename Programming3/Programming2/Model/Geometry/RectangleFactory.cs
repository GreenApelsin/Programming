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

        /// <summary>
        /// Создаёт прямоугольник со случайными координатами и размерами.
        /// </summary>
        /// <param name="canvasWidth">Ширина области (канвы), в которой будет размещён прямоугольник.</param>
        /// <param name="canvasHeight">Высота области (канвы).</param>
        /// <returns>Новый экземпляр прямоугольника с зелёным цветом.</returns>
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
