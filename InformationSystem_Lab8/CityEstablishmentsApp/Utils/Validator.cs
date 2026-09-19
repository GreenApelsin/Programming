using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CityEstablishmentsApp.Utils
{
    /// <summary>
    /// Статистический класс для валидации данных
    /// </summary>
    public static class Validator
    {
        /// <summary>
        /// Проверяет, что строка не пуста и не превышает заданную длину.
        /// </summary>
        /// <param name="value">Проверяеммая строка</param>
        /// <param name="maxLength">Максимально допустимая длина</param>
        /// <param name="propertyName">Имя свойства, которое проверяется</param>
        /// <exception cref="ArgumentException">Выбрасывается, если строка пустая или превышает максимально допустимую длину.</exception>
        public static void AssertStringLength(string value, int maxLength, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{propertyName} не может быть пустым.");
            if (value.Length > maxLength)
                throw new ArgumentException($"{propertyName} не должен превышать {maxLength} символов");
        }

        /// <summary>
        /// Проверяет, что значение находится в диапазоне [min, max].
        /// </summary>
        /// <param name="value">Проверяемый рейтинг</param>
        /// <param name="min">Минимальное значение</param>
        /// <param name="max">Максимальное значение</param>
        /// <param name="propertyName">Имя свойства, которое проверяется</param>
        /// <exception cref="ArgumentException">Выбрасывается, если значение не входит в указанный диапазон.</exception>
        public static void AssertValueInRange(double value, double min, double max, string propertyName)
        {
            if (value < min || value > max)
                throw new ArgumentException($"{propertyName} должен быть между {min} и {max}");
        }
    }
}
