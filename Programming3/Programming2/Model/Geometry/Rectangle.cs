using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Rectangle
    {
        private float _lenght;
        private float _width;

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
        /// <param name="lenght">Длина</param>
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
        /// Центр прямоугольника
        /// </summary>
        public Point2D Center
        {
            get { return new Point2D( Length/ 2,  Width/ 2); }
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
        public int Id
        {
            get { return _id; }
        }



    }
}
