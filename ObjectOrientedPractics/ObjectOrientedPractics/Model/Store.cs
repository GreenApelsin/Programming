using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные магазина: товары и покупателей.
    /// </summary>
    public class Store
    {
        /// <summary>
        /// Товары.
        /// </summary>
        private readonly List<Item> _items;

        /// <summary>
        /// Покупатели.
        /// </summary>
        private readonly List<Customer> _customers;

        /// <summary>
        /// Возвращает список товаров, никогда не равен null.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
        }

        /// <summary>
        /// Возвращает список покупателей, никогда не равен null.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Store"/> с пустыми списками.
        /// </summary>
        public Store()
        {
            _items = new List<Item>();
            _customers = new List<Customer>();
        }
    }
}
