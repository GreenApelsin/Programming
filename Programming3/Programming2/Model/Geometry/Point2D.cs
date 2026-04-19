using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    public class Point2D
    {
        /// <summary>
        /// Координата x.
        /// </summary>
        private float _x;

        /// <summary>
        /// Возвращает и задаёт координату X(неотрицательная).
        /// </summary>
        public float X
        {
            get { return _x; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("X не может быть отрицательным");
                _x = value;
            }
        }

        /// <summary>
        /// Координата y.
        /// </summary>
        private float _y;

        /// <summary>
        /// Возвращает и задаёт координату Y(неотрицательная).
        /// </summary>
        public float Y
        {
            get { return _y; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Y не может быть отрицательным");
                _y = value;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Point2D"/>
        /// </summary>
        public Point2D(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
}
