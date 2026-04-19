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
        /// Название фильма/
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Продолжительность фильма.
        /// </summary>
        private int _lasting;

        /// <summary>
        /// Возвращает и задаёт продолжительность фильма.
        /// </summary>
        public int Lasting 
        {
            get { return _lasting; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Lasting));
                _lasting = value;
            }
        
        }


        /// <summary>
        /// Год выпуска.
        /// </summary>
        private int _year;

        /// <summary>
        /// Возвращает и задаёт год выпуска(от 1900 до текущего года).
        /// </summary>
        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;
                Validator.AssertValueInRange(value, 1900, currentYear, nameof(Year));
                _year = value;
            }

        }

        /// <summary>
        /// Жанр.
        /// </summary>
        public string genre { get; set; }

        /// <summary>
        /// Рейтинг фильма.
        /// </summary>
        private float _rating;

        /// <summary>
        /// Возвращает и задаёт рейтинг(от 0 до 10).
        /// </summary>
        public float Rating
        {
            get { return _rating; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Rating));
                _rating = value;
            }

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Film"/> без инициализации полей.
        /// </summary>
        public Film()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Film"/>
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
