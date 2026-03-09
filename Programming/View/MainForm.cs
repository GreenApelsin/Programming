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

        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntValueTextBox.Text = intValue.ToString();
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
