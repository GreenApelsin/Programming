using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Point2D
    {
        private float _x;

        /// <summary>
        /// координата X(неотрицательная, только для чтения)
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

        private float _y;

        /// <summary>
        /// координата Y(неотрицательная, только для чтения)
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
        /// Конструктор, задающий координаты
        /// </summary>
        public Point2D(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
}
