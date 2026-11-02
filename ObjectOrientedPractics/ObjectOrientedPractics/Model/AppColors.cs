using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Статический класс для цветов.
    /// </summary>
    public static class AppColors
    {
        /// <summary>
        /// Белый цвет, если валидация успешна.
        /// </summary>
        public static readonly Color ValidOk = Color.White;

        /// <summary>
        /// Розовый цвет, если валидация не выполнена.
        /// </summary>
        public static readonly Color ValidError = Color.LightPink;
    }
}
