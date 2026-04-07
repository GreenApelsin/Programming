using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    public static class Validator
    {
        /// <summary>
        /// статический метод на проверку принимаемого целочисленного значения
        /// </summary>
        /// <param name="value">проверяемое значение типа int</param>
        /// <param name="propertyName">имя свойства, в которое пытались присвоить некорректное значение.</param>
        /// <exception cref="ArgumentOutOfRangeException">Если значение неположительное</exception>
        public static void AssertOnPositiveValue(int value, string propertyName) 
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException($"{propertyName} принимает только положительное значение");
            }
        }

        /// <summary>
        /// статический метод на проверку принимаемого вещественного значения
        /// </summary>
        /// <param name="value">проверяемое значение типа float</param>
        /// <param name="propertyName">имя свойства, в которое пытались присвоить некорректное значение</param>
        /// <exception cref="ArgumentOutOfRangeException">Если значение неположительное</exception>
        public static void AssertOnPositiveValue(float value, string propertyName)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException($"{propertyName} принимает только положительное значение");
            }
        }

        /// <summary>
        /// метод на проверку, чтобы принимаемое значение было в нужном диапазоне
        /// </summary>
        /// <param name="value">принимаемое значение</param>
        /// <param name="min">минимум в диапазоне</param>
        /// <param name="max">максимум в диапазоне</param>
        /// <param name="propertyName">имя свойства, для которого выполняется проверка</param>
        /// <exception cref="ArgumentException">Если значение не входит в указанный диапазон</exception>
        public static void AssertValueInRange(double value, double min, double max, string propertyName)
        {
            if (value < min || value > max)
                throw new ArgumentException($"{propertyName} должно быть между {min} и {max}");
        }
    }
}
