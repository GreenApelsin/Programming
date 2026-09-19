using CityEstablishmentsApp.Utils;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityEstablishmentsApp.Model
{
    /// <summary>
    /// Хранит данные о городском заведении.
    /// </summary>
    public class Establishment : IComparable<Establishment>
    {
        /// <summary>
        /// Название заведения.
        /// </summary>
        private string _name;

        /// <summary>
        /// Возвращает и задаёт название заведения. Не более 200 символов.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                Validator.AssertStringLength(value, 200, nameof(Name));
                _name = value;
            }
        }

        /// <summary>
        /// Адрес.
        /// </summary>
        private string _address;

        /// <summary>
        /// Возвращает и задаёт адрес заведения. Не более 100 символов.
        /// </summary>
        public string Address
        {
            get { return _address; }
            set
            {
                Validator.AssertStringLength(value, 100, nameof(Address));
                _address = value;
            }
        }

        /// <summary>
        /// Возвращает и задаёт категорию заведения.
        /// </summary>
        public EstablishmentCategory Category { get; set; }


        /// <summary>
        /// Рейтинг.
        /// </summary>
        private double _rating;

        /// <summary>
        /// Возвращает и задаёт рейтинг. От 0 до 5.
        /// </summary>
        public double Rating
        {
            get { return _rating; }
            set
            {
                Validator.AssertValueInRange(value, 0, 5, nameof(Rating));
                _rating = value;
            }

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Establishment"/>.
        /// </summary>
        /// <param name="name">Название заведения.</param>
        /// <param name="address">Адрес.</param>
        /// <param name="category">Категория.</param>
        /// <param name="rating">Рейтинг.</param>
        public Establishment(string name, string address, EstablishmentCategory category, double rating)
        {
            Name = name;
            Address = address;
            Category = category;
            Rating = rating;
        }

        /// <summary>
        /// Конструктор без параметров для сериализации.
        /// </summary>
        public Establishment() { }

        /// <summary>
        /// Сравнивает текущее заведение с другим по названию.
        /// </summary>
        /// <param name="other">Другой объект типа Establishment.</param>
        /// <returns>Целое число, означающее результат сравнения.</returns>
        public int CompareTo(Establishment other)
        {
            if (other == null) return 1;
            int catComp = Category.CompareTo(other.Category);
            if (catComp != 0) return catComp;
            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Возвращает строку для отображения в списке.
        /// </summary>
        public override string ToString()
        {
            return $"{Category} - {Name}";
        }
    }

}
 