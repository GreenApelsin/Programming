using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Хранит информацию о скидке накопительных баллов.
    /// </summary>
    public class PointsDiscount: IDiscount
    {
        /// <summary>
        /// Количество накопленных баллов.
        /// </summary>
        private int _points;

        /// <summary>
        /// Возвращает количество накопленных баллов.
        /// </summary>
        public int Points
        {
            get { return _points; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество баллов не может быть отрицательным.");
                }
                _points = value;
            }
        }

        /// <summary>
        /// Возвращает название скидки с текущим количеством баллов.
        /// </summary>
        public string Info
        {
            get { return $"Накопительная – {Points} баллов"; }
        }

        /// <summary>
        /// Рассчитывает возможный размер скидки для списка товаров.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер скидки в рублях.</returns>
        public double Calculate(List<Item> items)
        {
            if (items == null || items.Count == 0) return 0;

            double totalCost = 0;
            foreach (var item in items)
            {
                totalCost += item.Cost;
            }

            // Скидка не может быть больше 30% от стоимости
            double maxDiscount = totalCost * 0.3;

            // Если баллов больше, чем 30% - скидка 30%. Иначе - все баллы.
            if (_points > maxDiscount)
            {
                return maxDiscount;
            }

            return _points;
        }

        /// <summary>
        /// Применяет скидку и списывает баллы.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер примененной скидки.</returns>
        public double Apply(List<Item> items)
        {
            double discount = Calculate(items);

            // Списываем баллы. Так как баллы целые, округляем скидку вниз.
            _points -= (int)discount;

            return discount;
        }

        /// <summary>
        /// Начисляет новые баллы за покупку (10% от стоимости).
        /// </summary>
        /// <param name="items">Список товаров.</param>
        public void Update(List<Item> items)
        {
            if (items == null || items.Count == 0) return;

            double totalCost = 0;
            foreach (var item in items)
            {
                totalCost += item.Cost;
            }

            // 10% от стоимости, округленные в большую сторону
            int newPoints = (int)Math.Ceiling(totalCost * 0.1);
            _points += newPoints;
        }
    }
}

