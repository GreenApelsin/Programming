using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Ring
    {
        private Point2D _center;

        /// <summary>
        /// Центр кооридинат.
        /// </summary>
        public Point2D Center 
        { 
            get { return _center; }
            private set { _center = value; }
        }

        private float _outerRadius;
        /// <summary>
        /// Внешний радиус с проверкой на положительное значение и сравнением с внутренним радиусом.
        /// </summary>
        public float OuterRadius
        {
            get { return _outerRadius; }
            private set 
            {
                Validator.AssertOnPositiveValue(value, nameof(OuterRadius));
                if (value < _innerRadius) { throw new ArgumentException("Внешний радиус не может быть меньше внутреннего"); }
                _outerRadius = value; 
            }
        }

        private float _innerRadius;
        /// <summary>
        /// Внутренний радиус с проверкой на положительное значение и сравнением с внешним радиусом.
        /// </summary>
        public float InnerRadius
        {
            get { return _innerRadius; }
            private set
            {
                Validator.AssertOnPositiveValue(value, nameof(InnerRadius));
                if (value > _outerRadius) { throw new ArgumentException("Внутренний радиус не может быть больше внешнего"); }
                _innerRadius = value;
            }
        }

        /// <summary>
        /// Площадь кольца (вычисляется как площадь круга внешнего радиуса минус площадь круга внутреннего, умножить на пи).
        /// </summary>
        public float Area 
        {
            //сеттер отсутствует, так что Area доступно только для чтения
            get { return (float)Math.PI * (OuterRadius*OuterRadius - InnerRadius*InnerRadius); }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Ring"/>
        /// </summary>
        public Ring(Point2D center, float outerRadius, float innerRadius)
        {
            // Присвание полей напрямую, чтобы не вызывать проверки до того, как оба радиуса будут заданы(так как эти поля взаимозависимые)
            _center = center;
            _outerRadius = outerRadius;
            _innerRadius = innerRadius;
            // Проверка взаимосвязи радиусов после присваивания(единоразово)
            if (_outerRadius <= 0)
                throw new ArgumentException("Внешний радиус должен быть положительным");
            if (_innerRadius <= 0)
                throw new ArgumentException("Внутренний радиус должен быть положительным");
            if (_innerRadius > _outerRadius)
                throw new ArgumentException("Внутренний радиус не может быть больше внешнего");
        }
    }
}
