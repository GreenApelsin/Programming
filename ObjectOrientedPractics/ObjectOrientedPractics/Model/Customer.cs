using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о покупателях.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Счётчик уникальных номеров(id) покупателей.
        /// </summary>
        private static int _idCounter = 0;

        /// <summary>
        /// Уникальный номер(id) покупателя.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Полное имя покупателя.
        /// </summary>
        private string _fullname;

        /// <summary>
        /// Возвращает уникальный номер(id) покупателя.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает полное имя покупателя.
        /// </summary>
        public string Fullname
        {
            get { return _fullname; }
            private set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Fullname));
                _fullname = value;
            }
        }

        /// <summary>
        /// Адрес доставки для покупателя.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Возвращает и задаёт адрес доставки для покупателя.
        /// </summary>
        public Address Address
        {
            get { return _address; }
            set { _address = value ?? throw new ArgumentNullException(nameof(Address)); }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Customer"/>.
        /// </summary>
        /// <param name="fullname">Полное имя покупателя.</param>
        /// <param name="address">Адрес доставки.</param>
        public Customer(string fullname, Address address)
        {
            Fullname = fullname;
            Address = address;
            _id = ++_idCounter;
        }

        /// <summary>
        /// Показывает, какую строку нужно вывести в лист боксе.
        /// </summary>
        /// <returns>Возвращает строку id-имя покупателя.</returns>
        public override string ToString()
        {
            return $"{Id} - {Fullname}";
        }
    }
}
