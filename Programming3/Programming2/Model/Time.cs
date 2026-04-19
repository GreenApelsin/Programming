using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Time
    {

        /// <summary>
        /// Часы.
        /// </summary>
        private int _hour;

        /// <summary>
        /// Возвращает и задаёт часы(от 0 до 23).
        /// </summary>
        public int Hour 
        {
            get { return _hour; }
            set 
            {
                Validator.AssertValueInRange(value, 0, 23, nameof(Hour));
                _hour = value;
            }
        }

        /// <summary>
        /// Минуты.
        /// </summary>
        private int _minute;

        /// <summary>
        /// Возвращает и задаёт минуты(от 0 до 59).
        /// </summary>
        public int Minute
        {
            get { return _minute; }
            set
            {
                Validator.AssertValueInRange(value, 0, 59, nameof(Minute));
                _minute = value;
            }
        }

        /// <summary>
        /// Секунды.
        /// </summary>
        private int _second;

        /// <summary>
        /// Возвращает и задаёт секунды (от 0 до 59).
        /// </summary>
        public int Second
        {
            get { return _second; }
            set
            {
                Validator.AssertValueInRange(value, 0, 59, nameof(Second));
                _second = value;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Time"/> без инициализации полей.
        /// </summary>
        public Time()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Time"/>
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
