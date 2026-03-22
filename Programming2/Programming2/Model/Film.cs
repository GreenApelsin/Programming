using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Film
    {
        /// <summary>
        /// Название фильма(автосвойство)
        /// </summary>
        public string name { get; set; }

        private int _lasting;

        /// <summary>
        /// Продолжительность(положительная) ч/з открытые свойства
        /// </summary>
        public int Lasting 
        {
            get { return _lasting; }
            set
            { 
                if (value <=0)
                    throw new ArgumentException("Введите положительное значение");
                _lasting = value;
            }
        
        }

        private int _year;

        /// <summary>
        /// Год выпуска(от 1900 до текущего года) ч/з открытые свойства
        /// </summary>
        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1900 || value > currentYear)
                    throw new ArgumentException($"Год выпуска должен быть в диапазоне от 1900 до {currentYear}");
                _year = value;
            }

        }

        /// <summary>
        /// Жанр(автосвойство)
        /// </summary>
        public string genre { get; set; }

        private float _rating;

        /// <summary>
        /// Рейтинг(от 0 до 10) ч/з открытые свойства
        /// </summary>
        public float Rating
        {
            get { return _rating; }
            set
            {
                if (value <0 || value > 10)
                    throw new ArgumentException("Рейтинг в диапазоне от 0 до 10");
                _rating = value;
            }

        }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей.
        /// </summary>
        public Film()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="name">Название фильма</param>
        /// <param name="lasting">Продолжительность</param>
        /// <param name="year">Год выпуска</param>
        /// <param name="genre">Жанр</param>
        /// <param name="rating">Рейтинг</param>
        public Film(string name, int lasting, int year, string genre, float rating)
        {
            this.name = name;
            Lasting = lasting;
            Year = year;
            this.genre = genre;
            Rating = rating;
        }
    }
}
