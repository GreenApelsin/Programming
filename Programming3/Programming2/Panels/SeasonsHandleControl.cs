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
    /// Предоставляет пользовательский интерфейс для выбора времени года и выполнения действия.
    /// </summary>
    public partial class SeasonsHandleControl : UserControl
    {
        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="SeasonsHandleControl"/>.
        /// </summary>
        public SeasonsHandleControl()
        {
            InitializeComponent();
            LoadSeasons();
        }


        /// <summary>
        /// Заполняет ComboBox временами года.
        /// </summary>
        private void LoadSeasons()
        {
            Array seasons = Enum.GetValues(typeof(Season));
            foreach (var season in seasons)
            {
                cbSeason.Items.Add(season);
            }
            cbSeason.SelectedIndex = 0;

        }

        /// <summary>
        /// Обработчик кнопки Go.
        /// </summary>
        private void btnGo_Click(object sender, EventArgs e)
        {
            if (cbSeason.SelectedItem == null) return;

            Season selectedSeason = (Season)cbSeason.SelectedItem;
            

            switch (selectedSeason)
            {
                case Season.Summer:
                    MessageBox.Show("Ура! Солнце!", "Сезон");
                    return; // цвет не меняем
                case Season.Autumn:
                    BackColor = ColorTranslator.FromHtml("#e29c45");
                    break;
                case Season.Winter:
                    MessageBox.Show("Бррр! Холодно!", "Сезон");
                    return;
                case Season.Spring:
                    BackColor = ColorTranslator.FromHtml("#559c45");
                    break;
                default:
                    return;
            }





        }
    }

    
}
