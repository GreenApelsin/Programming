using System;
using System.Collections.Generic;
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
        /// Длина прямоугольника(положительная) ч/з открытые свойства
        /// </summary>
        public float Length
        { 
            get { return _lenght; } 
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Введите положительное значение");
                _lenght = value;
            }
        }

        /// <summary>
        /// Ширина прямоугольника(положительная) ч/з открытые свойства
        /// </summary>
        public float Width
        { 
            get { return _width; }
            set 
            {
                if (value <= 0)
                    throw new ArgumentException("Введите положительное значение");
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
        }
    }
}
