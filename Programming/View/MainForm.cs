using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Programming.Model;

namespace Programming
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadEnums();
            LoadSeasons();
        }

        private Dictionary<string, Type> enumTypes = new Dictionary<string, Type>()
        {
            {"Color", typeof(Model.Color) },
            {"EducationForm", typeof(EducationForm) },
            {"Genre", typeof(Genre) },
            {"Manufacturer", typeof(SmartphoneManufacturer) },
            {"Season", typeof(Season) },
            {"Weekday", typeof(Weekday) }
        };

        /// <summary>
        /// заполнение левого лист бокса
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
        /// обработчик левого лист бокса(чтобы в правом выводились значения)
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
                    ValuesListBox.SelectedIndex = 0;
            }
        }
        /// <summary>
        /// обработчик правого лист бокса(чтобы в текст боксе выводилось соотв-ее числовое значение)
        /// </summary>
        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntValueTextBox.Text = intValue.ToString();
            }
        }

        /// <summary>
        /// обработчик кнопки Parse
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

        /// <summary>
        /// заполнение ComboBox временами года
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
        /// обработчик кнопки Go!
        /// </summary>
        private void btnGo_Click(object sender, EventArgs e)
        {
            if (cbSeason.SelectedItem == null) return;

            Season selectedSeason = (Season)cbSeason.SelectedItem;

            switch (selectedSeason)
            {
                case Season.Summer:
                    MessageBox.Show("Ура! Солнце!", "Сезон");
                    break;
                case Season.Autumn:
                    BackColor = ColorTranslator.FromHtml("#e29c45");
                    break;
                case Season.Winter:
                    MessageBox.Show("Бррр! Холодно!", "Сезон");
                    break;
                case Season.Spring:
                    BackColor = ColorTranslator.FromHtml("#559c45");
                    break;
                default:
                    break;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
