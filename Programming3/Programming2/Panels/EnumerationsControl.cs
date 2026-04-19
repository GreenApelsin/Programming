using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Programming2.Model.Enums;


namespace Programming2.Panels
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с перечислениями (вкладка Enums).
    /// </summary>
    public partial class EnumerationsControl : UserControl
    {

        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="EnumerationsControl"/>.
        /// </summary>
        public EnumerationsControl()
        {
            
            InitializeComponent();
            LoadEnums();
        }

        /// <summary>
        /// Словарь с характеристиками.
        /// </summary>
        private Dictionary<string, Type> enumTypes = new Dictionary<string, Type>()
        {
            {"Color", typeof(Model.Enums.Color) },
            {"EducationForm", typeof(Model.Enums.EducationForm) },
            {"Genre", typeof(Model.Enums.Genre) },
            {"Manufacturer", typeof(Model.Enums.SmartphoneManufacturer) },
            {"Season", typeof(Model.Enums.Season) },
            {"Weekday", typeof(Model.Enums.Weekday) }
        };

        /// <summary>
        /// Заполнение левого лист бокса.
        /// </summary>
        private void LoadEnums()
        {
            EnumsListBox.Items.Clear();
            foreach (string name in enumTypes.Keys)
            {
                EnumsListBox.Items.Add(name);
            }
            EnumsListBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Обработчик левого лист бокса(чтобы в правом выводились значения).
        /// </summary>
        private void EnumsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedName = Convert.ToString(EnumsListBox.SelectedItem);
            if (selectedName != null && enumTypes.ContainsKey(selectedName))
            {
                Type enumType = enumTypes[selectedName];
                Array values = Enum.GetValues(enumType);
                ValuesListBox.Items.Clear();
                foreach (var value in values)
                {
                    ValuesListBox.Items.Add(value);
                }
                if (ValuesListBox.Items.Count > 0)
                {
                    ValuesListBox.SelectedIndex = 0;
                }    
                    
            }
        }
        /// <summary>
        /// Обработчик правого лист бокса(чтобы в текст боксе выводилось соотв-ее числовое значение).
        /// </summary>
        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntValueTextBox.Text = intValue.ToString();
            }
        }
    }
}
