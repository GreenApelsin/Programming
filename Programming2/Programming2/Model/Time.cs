using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Time
    {
        private int _hour;

        /// <summary>
        /// Часы(от 0 до 23) ч/з открытые свойства
        /// </summary>
        public int Hour 
        {
            get { return _hour; }
            set 
            {
                if (value < 0 || value > 23)
                    throw new ArgumentException("Часы в диапазоне от 0 до 23");
                _hour = value;
            }
        }
        private int _minute;

        /// <summary>
        /// Минуты(от 0 до 59) ч/з открытые свойства
        /// </summary>
        public int Minute
        {
            get { return _minute; }
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentException("Минуты в диапазоне от 0 до 59");
                _minute = value;
            }
        }
        private int _second;

        /// <summary>
        /// Секунды (от 0 до 59) ч/з открытые свойства 
        /// </summary>
        public int Second
        {
            get { return _second; }
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentException("Секунды в диапазоне от 0 до 59");
                _second = value;
            }
        }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей.
        /// </summary>
        public Time()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="hour">Часы</param>
        /// <param name="minute">Минуты</param>
        /// <param name="second">Секунды</param>
        public Time(int hour, int minute, int second)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
        }

    }
}
