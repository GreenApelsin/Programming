using Programming2.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming2.Panels
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для парсинга дня недели из текста.
    /// </summary>
    public partial class WeekdayParsingControl : UserControl
    {
        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="WeekdayParsingControl"/>
        /// </summary>
        public WeekdayParsingControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик кнопки Parse.
        /// </summary>
        private void btnParse_Click(object sender, EventArgs e)
        {
            string input = tbParseInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                tbParseResult.Text = "Введите название дня недели";
                return;
            }
            if (Enum.TryParse(input, true, out Weekday result)) //true игнорирует регистр
            {
                int numericValue = (int)result + 1;
                tbParseResult.Text = $"Это день недели ({result} = {numericValue})";
            }
            else
            {
                tbParseResult.Text = "Нет такого дня недели";
            }
        }


    }
}
