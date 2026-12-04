using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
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
        /// Адрес доставки для покупателя.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Корзина товаров покупателя.
        /// </summary>
        private Cart _cart;

        /// <summary>
        /// Список заказов покупателя.
        /// </summary>
        private List<Order> _orders;

        /// <summary>
        /// Список скидок покупателя.
        /// </summary>
        private List<IDiscount> _discounts;

        /// <summary>
        /// Возвращает и задаёт значение, является ли покупатель приоритетным.
        /// </summary>
        public bool IsPriority { get; set; }

        /// <summary>
        /// Возвращает и задаёт корзину покупателя.
        /// </summary>
        public Cart Cart 
        {
            get { return _cart; }
        }

        /// <summary>
        /// Возвращает и задаёт список заказов покупателя.
        /// </summary>
        public List<Order> Orders
        {
            get { return _orders; }
        }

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
        /// Возвращает и задаёт адрес доставки.
        /// </summary>
        public Address Address
        {
            get { return _address; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(Address));

                _address = new Address(
                    value.Index, value.Country, value.City,
                    value.Street, value.Building, value.Apartment);
            }
        }

        /// <summary>
        /// Возвращает и задаёт список скидок покупателя.
        /// </summary>
        public List<IDiscount> Discounts
        {
            get { return _discounts; }
            set { _discounts = value; }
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
            _cart = new Cart();
            _orders = new List<Order>();
            _discounts = new List<IDiscount>();
            _discounts.Add(new PointsDiscount());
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
