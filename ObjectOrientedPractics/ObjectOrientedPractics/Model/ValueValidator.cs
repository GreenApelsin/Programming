using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Проверяет значения на допустимые.
    /// </summary>
    public static class ValueValidator
    {
        /// <summary>
        /// Проверяет, что строковое значение не превышает допустимой длины и не является пустым.
        /// </summary>
        /// <param name="value">принимаемое значение</param>
        /// <param name="maxLength">максимально допустимое значение</param>
        /// <param name="propertyName">имя свойства, для которого выполняется проверка</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если значение отсутствует</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если значение превышает максимальное</exception>
        public static void AssertStringOnLength(string value, int maxLength, string propertyName)
        {
            if (string.IsNullOrEmpty(value)) { throw new ArgumentNullException($"{propertyName} не может быть пустой"); }

            if (value.Length > maxLength)
            {
                throw new ArgumentOutOfRangeException($"{propertyName} должен быть меньше {maxLength}");
            }

        }
    }
}
