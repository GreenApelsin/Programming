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
        private float _lenght;
        private float _width;

        private float _x;

        /// <summary>
        /// координата X(неотрицательная, только для чтения)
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
        /// координата Y(неотрицательная, только для чтения)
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
        /// Длина прямоугольника(положительная) ч/з открытые свойства и созданный метод
        /// </summary>
        public float Length
        { 
            get { return _lenght; } 
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Length));
                _lenght = value;
            }
        }

        /// <summary>
        /// Ширина прямоугольника(положительная) ч/з открытые свойства и созданный метод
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
        /// Цвет прямоугольника(автосвойство)
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей.
        /// </summary>
        public Rectangle()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="lenght">Длина(которая высота)</param>
        /// <param name="width">Ширина</param>
        /// <param name="color">Цвет</param>
        public Rectangle(float lenght, float width, string color)
        {
            Length = lenght;
            Width = width;
            this.color = color;


            _allRectanglesCount++; //увеличение счётчика при каждом вызове
            _id = _allRectanglesCount; // уникальный номер
        }

        /// <summary>
        /// конструктор, инициализирующий прямоугольник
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
        /// Центр прямоугольника
        /// </summary>
        public Point2D Center
        {
            get { return new Point2D(X + Width/ 2, Y + Length / 2); }
        }




        /// <summary>
        /// закрытое статическое поле для подсчета всех существующих прямоугольников
        /// </summary>
        private static int _allRectanglesCount;

        /// <summary>
        /// открытое статическое свойство
        /// </summary>
        public static int AllRectanglesCount
        {
            get { return _allRectanglesCount; }
        }


        private int _id;

        /// <summary>
        /// айди прямоугольника ч/з открытые свойства
        /// </summary>
        public int Id
        {
            get { return _id; }
        }



    }
}
