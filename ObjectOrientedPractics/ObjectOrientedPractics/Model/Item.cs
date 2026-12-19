using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит данные о товарах.
    /// </summary>
    public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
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
        /// Название товара.
        /// </summary>
        private string _name;

        /// <summary>
        /// Описание товара.
        /// </summary>
        private string _info;

        /// <summary>
        /// Стоимость товара.
        /// </summary>
        private double _cost;

        /// <summary>
        /// Событие изменения названия товара.
        /// </summary>
        public event EventHandler<EventArgs> NameChanged;

        /// <summary>
        /// Событие изменения стоимости товара.
        /// </summary>
        public event EventHandler<EventArgs> CostChanged;

        /// <summary>
        /// Событие изменения описания товара.
        /// </summary>
        public event EventHandler<EventArgs> InfoChanged;

        /// <summary>
        /// Возвращает уникальный номер(id) товара.
        /// </summary>
        public int Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Возвращает и задаёт название товара.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
                if (_name == value) return;
                _name = value;
                NameChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Возвращает и задаёт описание товара.
        /// </summary>
        public string Info
        {
            get { return _info; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
                if (_info == value) return;
                _info = value;
                InfoChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Возвращает и задаёт стоимость товара.
        /// </summary>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0 || value > 100000)
                    throw new ArgumentException($"{nameof(Cost)} должен быть от 0 до 100 000.");
                if (_cost == value) return;
                _cost = value;
                CostChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Возвращает и задаёт категорию товара.
        /// </summary>
        public Category Category { get; set; }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Item"/>
        /// </summary>
        /// <param name="name">название товара</param>
        /// <param name="info">описание товара</param>
        /// <param name="cost">стоимость товара</param>
        /// <param name="category">категория товара</param>
        public Item(string name, string info, double cost, Category category)
        {
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
            _id = ++_idCounter;
        }

        /// <summary>
        /// Показывает, какую строку нужно вывести в лист боксе
        /// </summary>
        /// <returns>возвращает строку id-название</returns>
        public override string ToString()
        {
            return $"{Id} - {Name}";
        }

        /// <summary>
        /// Создаёт копию товара. Id у копии будет новый.
        /// </summary>
        /// <returns>Копия товара.</returns>
        public object Clone()
        {
            return new Item(Name, Info, Cost, Category);
        }

        /// <summary>
        /// Сравнивает два товара по Id.
        /// </summary>
        /// <param name="other">Товар для сравнения.</param>
        /// <returns>
        /// true - если Id совпадают, иначе false.
        /// </returns>
        public bool Equals(Item other)
        {
            if (other is null) return false;
            return Id == other.Id;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return Equals(obj as Item);
        }

        /// <summary>
        /// Сравнивает товары по стоимости.
        /// </summary>
        /// <param name="other">Товар для сравнения.</param>
        /// <returns>
        /// 1 — если текущий товар дороже, -1 - если дешевле, 0 - если равны.
        /// </returns>
        public int CompareTo(Item other)
        {
            if (other is null) return 1;
            return Cost.CompareTo(other.Cost);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
