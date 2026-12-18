using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPractics.Model.Enums;


namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Хранит данные о заказе.
    /// </summary>
    public class Order : IEquatable<Order>
    {
        /// <summary>
        /// Счётчик уникальных номеров (id) заказов.
        /// </summary>
        private static int _idCounter = 0;

        /// <summary>
        /// Уникальный номер (id) заказа.
        /// </summary>
        private readonly int _id;

        /// <summary>
        /// Дата создания заказа.
        /// </summary>
        private readonly DateTime _dateCreated;

        /// <summary>
        /// Список товаров в заказе.
        /// </summary>
        private List<Item> _items;

        /// <summary>
        /// Адрес доставки заказа.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Возвращает и задаёт размер примененной скидки.
        /// </summary>
        public double DiscountAmount { get; set; }

        /// <summary>
        /// Возвращает уникальный номер (id) заказа.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает дату создания заказа.
        /// </summary>
        public DateTime DateCreated
        {
            get { return _dateCreated; }
        }

        /// <summary>
        /// Возвращает и задаёт адрес доставки. Заказ хранит собственную копию адреса.
        /// </summary>
        public Address Address
        {
            get { return _address; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Address));
                }

                _address = new Address(
                    value.Index,
                    value.Country,
                    value.City,
                    value.Street,
                    value.Building,
                    value.Apartment);
            }
        }

        /// <summary>
        /// Возвращает и задаёт статус заказа.
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// Возвращает и задаёт список товаров в заказе.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        /// <summary>
        /// Возвращает общую стоимость всех товаров в заказе.
        /// </summary>
        public double Amount
        {
            get
            {
                if (_items == null || _items.Count == 0)
                {
                    return 0.0;
                }

                double total = 0.0;
                foreach (Item item in _items)
                {
                    total += item.Cost;
                }
                return total;
            }
        }

        /// <summary>
        /// Возвращает конечную стоимость заказа с учетом скидки.
        /// </summary>
        public double Total
        {
            get
            {
                double total = Amount - DiscountAmount;
                if (total < 0) return 0;
                return total;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Order"/>.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <param name="address">Адрес доставки.</param>
        public Order(List<Item> items, Address address)
        {
            Items = items;
            Address = address;
            Status = OrderStatus.New;
            _id = ++_idCounter;
            _dateCreated = DateTime.Now;
        }

        /// <summary>
        /// Сравнивает два заказа по Id.
        /// </summary>
        /// <param name="other">Заказ для сравнения.</param>
        /// <returns>
        /// true - если Id совпадают, иначе false.
        /// </returns>
        public bool Equals(Order other)
        {
            if (other is null) return false;
            return Id == other.Id;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return Equals(obj as Order);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}

