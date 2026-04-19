using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    public class Rectangle
    {

        /// <summary>
        /// Длина прямоугольника.
        /// </summary>
        private float _length;

        /// <summary>
        /// Ширина прямоугольника.
        /// </summary>
        private float _width;



        /// <summary>
        /// Координата x прямоугольника.
        /// </summary>
        private float _x;

        /// <summary>
        /// Возвращает и задаёт координату X(неотрицательная).
        /// </summary>
        public float X
        {
            get { return _x; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("X не может быть отрицательным");
                _x = value;
            }
        }

        private float _y;

        /// <summary>
        /// Возвращает и задаёт координату Y(неотрицательная).
        /// </summary>
        public float Y
        {
            get { return _y; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Y не может быть отрицательным");
                _y = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт длину прямоугольника ч/з открытые свойства и созданный метод.
        /// </summary>
        public float Length
        { 
            get { return _length; } 
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Length));
                _length = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт ширину прямоугольника ч/з открытые свойства и созданный метод.
        /// </summary>
        public float Width
        { 
            get { return _width; }
            set 
            {
                Validator.AssertOnPositiveValue(value, nameof(Width));
                _width = value;
            }
        
        }

        /// <summary>
        /// Возвращает и задаёт цвет прямоугольника(автосвойство).
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Rectangle"/> без инициализации полей.
        /// </summary>
        public Rectangle()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Rectangle"/>
        /// </summary>
        /// <param name="length">Длина</param>
        /// <param name="width">Ширина</param>
        /// <param name="color">Цвет</param>
        public Rectangle(float length, float width, string color)
        {
            Length = length;
            Width = width;
            this.color = color;


            _allRectanglesCount++; //увеличение счётчика при каждом вызове
            _id = _allRectanglesCount; // уникальный номер
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Rectangle"/>
        /// </summary>
        /// <param name="x">координата x</param>
        /// <param name="y">координата y</param>
        /// <param name="width">ширина</param>
        /// <param name="height">высота</param>
        /// <param name="color">цвет</param>
        public Rectangle(float x, float y, float width, float height, string color)
        {
            X = x;
            Y = y;
            Width = width;
            Length = height;
            this.color = color;


            _allRectanglesCount++; //увеличение счётчика при каждом вызове
            _id = _allRectanglesCount; // уникальный номер
        }

        /// <summary>
        /// Возвращает центр прямоугольника.
        /// </summary>
        public Point2D Center
        {
            get { return new Point2D(X + Width/ 2, Y + Length / 2); }
        }


        /// <summary>
        /// Закрытое статическое поле для подсчета всех существующих прямоугольников.
        /// </summary>
        private static int _allRectanglesCount;

        /// <summary>
        /// Возвращает количество созданных прямоугольников.
        /// </summary>
        public static int AllRectanglesCount
        {
            get { return _allRectanglesCount; }
        }


        private int _id;

        /// <summary>
        /// Возвращает уникальный идентификатор прямоугольника.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }



    }
}
