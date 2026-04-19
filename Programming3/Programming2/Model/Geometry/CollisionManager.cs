using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class CollisionManager
    {
        /// <summary>
        /// Метод проверяет, пересекаются ли два прямоугольника.
        /// </summary>
        /// <param name="rectangle1">первый прямоуг-к</param>
        /// <param name="rectangle2">второй прямоуг-к</param>
        /// <returns>Возвращает true, если прямоугольники пересекаются, и false, если не пересекаются.</returns>
        public static bool IsCollision(Model.Rectangle rectangle1, Model.Rectangle rectangle2)
        {
            float dx = Math.Abs(rectangle1.Center.X - rectangle2.Center.X);
            float dy = Math.Abs(rectangle1.Center.Y - rectangle2.Center.Y);
            float sumHalfWidth = rectangle1.Width / 2 + rectangle2.Width / 2;
            float sumHalfHeight = rectangle1.Length / 2 + rectangle2.Length / 2;
            return dx < sumHalfWidth && dy < sumHalfHeight;
        }

        /// <summary>
        /// Метод проверяет, пересекаются ли два кольца.
        /// </summary>
        /// <param name="ring1">первое кольцо</param>
        /// <param name="ring2">второе кольцо</param>
        /// <returns>Возвращает true, если кольца пересекаются, и false, если не пересекаются</returns>
        public static bool IsCollision(Ring ring1, Ring ring2)
        {
            double dx = Math.Abs(ring1.Center.X - ring2.Center.X);
            double dy = Math.Abs(ring1.Center.Y - ring2.Center.Y);
            double distance = Math.Sqrt(dx * dx + dy * dy); //гипотенуза треугольника с катетами dx и dy
            return distance < ring1.OuterRadius + ring2.OuterRadius;
        }
    }
}
