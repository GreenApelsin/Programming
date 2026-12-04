using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Описывает общий интерфейс для всех видов скидок.
    /// </summary>
    public interface IDiscount
    {
        /// <summary>
        /// Возвращает название скидки.
        /// </summary>
        string Info { get; }

        /// <summary>
        /// Рассчитывает возможный размер скидки для списка товаров.
        /// </summary>
        double Calculate(List<Item> items);

        /// <summary>
        /// Применяет скидку к списку товаров.
        /// </summary>
        double Apply(List<Item> items);

        /// <summary>
        /// Обновляет скидку после совершения покупки.
        /// </summary>
        void Update(List<Item> items);
    }
}
