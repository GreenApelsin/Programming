using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о покупателях.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Счётчик уникальных номеров(id) товаров.
        /// </summary>
        private static int _idCounter = 0;

        /// <summary>
        /// Уникальный номер(id) товара.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Полное имя покупателя.
        /// </summary>
        private string _fullname;

        /// <summary>
        /// Адрес доставки для покупателя.
        /// </summary>
        private string _address;

        /// <summary>
        /// Возвращает уникальный номер(id) товара.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает и задаёт полное имя покупателя.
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
        /// Возвращает и задаёт адрес доставки для покупателя.
        /// </summary>
        public string Address
        {
            get { return _address; }
            private set
            {
                ValueValidator.AssertStringOnLength(value, 500, nameof(Address));
                _address = value;

            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Customer"/>
        /// </summary>
        /// <param name="fullname">полное имя покупателя</param>
        /// <param name="address">адрес доставки</param>
        public Customer(string fullname, string address)
        {
            Fullname = fullname;
            Address = address;    
            _id = ++_idCounter;
        }

        /// <summary>
        /// Показывает, какую строку нужно вывести в лист боксе
        /// </summary>
        /// <returns>возвращает строку id-имя покупателя</returns>
        public override string ToString()
        {
            return $"{Id} - {Fullname}";
        }
    }
}
