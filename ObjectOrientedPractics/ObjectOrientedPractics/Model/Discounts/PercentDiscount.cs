using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Хранит информацию о процентной скидке на конкретную категорию товаров.
    /// </summary>
    public class PercentDiscount: IDiscount, IComparable<PercentDiscount>
    {
        /// <summary>
        /// Текущий процент скидки (от 1 до 10).
        /// </summary>
        private int _discountPercent;

        /// <summary>
        /// Категория товаров, на которую предоставляется скидка.
        /// </summary>
        private Category _category;

        /// <summary>
        /// Сумма, на которую покупатель уже сделал покупки данной категории.
        /// </summary>
        private double _totalSpent;

        /// <summary>
        /// Возвращает категорию товаров, на которую действует скидка.
        /// </summary>
        public Category Category
        {
            get { return _category; }
        }

        /// <summary>
        /// Возвращает текущий процент скидки.
        /// </summary>
        public int DiscountPercent
        {
            get { return _discountPercent; }
        }

        /// <summary>
        /// Возвращает название скидки с категорией и текущим процентом.
        /// </summary>
        public string Info
        {
            get { return $"Процентная «{Category}» - {DiscountPercent}%"; }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PercentDiscount"/>.
        /// </summary>
        /// <param name="category">Категория товаров для скидки.</param>
        public PercentDiscount(Category category)
        {
            _category = category;
            _discountPercent = 1;
            _totalSpent = 0;
        }

        /// <summary>
        /// Рассчитывает размер скидки для списка товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки в рублях.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0) return 0;

            double categorySum = 0;

            foreach (var item in items)
            {
                if (item.Category == _category)
                {
                    categorySum += item.Cost;
                }
            }

            if (categorySum == 0) return 0;

            // Считаем процент от суммы
            return categorySum * (_discountPercent / 100.0);
        }

        /// <summary>
        /// Применяет скидку. Возвращает размер скидки.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки в рублях.</returns>
        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        /// <summary>
        /// Обновляет скидку на основе новых покупок (каждые 1000 руб. = +1%).
        /// </summary>
        /// <param name="items">Список товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double categorySum = 0;

            foreach (var item in items)
            {
                if (item.Category == _category)
                {
                    categorySum += item.Cost;
                }
            }

            // Добавляем к общей сумме покупок этой категории
            _totalSpent += categorySum;

            // Считаем, сколько процентов должно быть (1% за каждые 1000 руб.)
            int newPercent = (int)(_totalSpent / 1000) + 1;

            // Скидка не может быть больше 10%
            if (newPercent > 10)
            {
                _discountPercent = 10;
            }
            else
            {
                _discountPercent = newPercent;
            }
        }

        /// <summary>
        /// Сравнивает процентные скидки по текущему проценту.
        /// </summary>
        /// <param name="other">Скидка для сравнения.</param>
        /// <returns>
        /// 1 - если процент больше, -1 - если меньше, 0 - если равны.
        /// </returns>
        public int CompareTo(PercentDiscount other)
        {
            if (other is null) return 1;
            return DiscountPercent.CompareTo(other.DiscountPercent);
        }
    }
}

