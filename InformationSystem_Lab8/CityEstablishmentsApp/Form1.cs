using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using CityEstablishmentsApp.Model;
using CityEstablishmentsApp.Utils;

namespace CityEstablishmentsApp
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Список, в котором хранятся все объекты Establishment.
        /// </summary>
        private List<Establishment> _establishments = new List<Establishment>();

        /// <summary>
        /// Текущий объект заведения.
        /// </summary>
        private Establishment _currentEstablishment;

        /// <summary>
        /// Имя файла, куда будут сохраняться данные.
        /// </summary>
        private readonly string _dataFile = Path.Combine(Application.StartupPath, "establishments.json");

        /// <summary>
        /// Флаг, чтобы избежать рекурсии при обновлении списка.
        /// </summary>
        private bool _isUpdating;

        public Form1()
        {
            InitializeComponent();
            LoadCategories();
            LoadDataFromFile();
            RefreshListBox();
            ClearFields();
        }

        /// <summary>
        /// Загружает категории в ComboBox.
        /// </summary>
        private void LoadCategories()
        {
            categoryComboBox.DataSource = Enum.GetValues(typeof(EstablishmentCategory));
        }

        /// <summary>
        /// Загружает данные из JSON-файла.
        /// </summary>
        private void LoadDataFromFile()
        {
            try
            {
                if (!File.Exists(_dataFile))
                {
                    _establishments = new List<Establishment>();
                    return;
                }
                string json = File.ReadAllText(_dataFile);
                var options = new JsonSerializerOptions
                {
                    // Разрешает читать строковые значения перечислений ("Municipal", "Cafe" и т.д.)
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };
                var loaded = JsonSerializer.Deserialize<List<Establishment>>(json, options);
                _establishments = loaded ?? new List<Establishment>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить данные: {ex.Message}", "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _establishments = new List<Establishment>();
            }
        }

        /// <summary>
        /// Сохраняет данные в JSON-файл.
        /// </summary>
        private void SaveDataToFile()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    // Запрет экранировать не‑ASCII символы (русский текст)
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    // Категорию сохраняем строкой, а не числом
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };
                string json = JsonSerializer.Serialize(_establishments, options);
                File.WriteAllText(_dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить файл: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Полное обновление ListBox с сортировкой, без прыжков курсора.
        /// </summary>
        private void RefreshListBox()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            int previousIndex = establishmentsListBox.SelectedIndex;
            Establishment selectedItem = establishmentsListBox.SelectedItem as Establishment;

            _establishments.Sort();
            establishmentsListBox.DataSource = null;
            establishmentsListBox.DataSource = _establishments;

            // Восстановление выделения
            if (selectedItem != null)
            {
                int newIndex = _establishments.IndexOf(selectedItem);
                if (newIndex >= 0)
                {
                    establishmentsListBox.SelectedIndex = newIndex;
                }
                else if (previousIndex >= 0 && previousIndex < _establishments.Count)
                {
                    establishmentsListBox.SelectedIndex = previousIndex;
                }
                // иначе не назначаем – список мог стать пустым или индекс невалиден
            }
            else if (previousIndex >= 0 && previousIndex < _establishments.Count)
            {
                establishmentsListBox.SelectedIndex = previousIndex;
            }

            _isUpdating = false;
        }

        /// <summary>
        /// Очищает поля ввода и сброс цветов.
        /// </summary>
        private void ClearFields()
        {
            _currentEstablishment = null;
            nameTextBox.Text = "";
            addressTextBox.Text = "";
            categoryComboBox.SelectedIndex = 0;
            ratingTextBox.Text = "";
            ResetFieldColors();
        }


        /// <summary>
        /// Обновляет поля ввода данными выбранного заведения.
        /// </summary>
        /// <param name="est">Выбранное заведение.</param>
        private void ShowEstablishment(Establishment est)
        {
            if (est == null) return;
            _currentEstablishment = est;
            nameTextBox.Text = est.Name;
            addressTextBox.Text = est.Address;
            categoryComboBox.SelectedItem = est.Category;
            ratingTextBox.Text = est.Rating.ToString();
            ResetFieldColors();
        }

        /// <summary>
        /// Сброс всех полей на белый цвет.
        /// </summary>
        private void ResetFieldColors()
        {
            nameTextBox.BackColor = AppColors.ValidOk;
            addressTextBox.BackColor = AppColors.ValidOk;
            ratingTextBox.BackColor = AppColors.ValidOk;
        }

        /// <summary>
        /// Валидация ввода для кнопки "Добавить".
        /// </summary>
        /// <param name="est">Новое заведение.</param>
        /// <returns>Возвращает true, если создать заведение удалось. Иначе - false</returns>
        private bool TryGetEstablishmentFromFields(out Establishment est)
        {
            est = null;
            ResetFieldColors();

            string name = nameTextBox.Text.Trim();
            string address = addressTextBox.Text.Trim();

            if (!double.TryParse(ratingTextBox.Text, out double rating))
            {
                validationToolTip.Show("Введите число", ratingTextBox);
                ratingTextBox.BackColor = AppColors.ValidError;
                return false;
            }
            try
            {
                est = new Establishment(name, address, (EstablishmentCategory)categoryComboBox.SelectedItem, rating);
                return true;
            }
            catch (ArgumentException ex)
            {
                // Подсвечиваем проблемные поля по сообщению.
                if (ex.Message.Contains(nameof(Establishment.Name)))
                    nameTextBox.BackColor = AppColors.ValidError;
                if (ex.Message.Contains(nameof(Establishment.Address)))
                    addressTextBox.BackColor = AppColors.ValidError;
                if (ex.Message.Contains(nameof(Establishment.Rating)))
                    ratingTextBox.BackColor = AppColors.ValidError;

                validationToolTip.Show(ex.Message, nameTextBox);
                return false;
            }
        }

        /// <summary>
        /// Добавляет заведение.
        /// </summary>
        private void addButton_Click(object sender, EventArgs e)
        {
            if (TryGetEstablishmentFromFields(out Establishment newEst))
            {
                _establishments.Add(newEst);
                SaveDataToFile();
                RefreshListBox();
                // Выделение добавленного элемента
                int index = _establishments.IndexOf(newEst);
                if (index >= 0) establishmentsListBox.SelectedIndex = index;
                ClearFields();
            }
        }

        /// <summary>
        /// Удаляет заведение.
        /// </summary>
        private void removeButton_Click(object sender, EventArgs e)
        {
            if (establishmentsListBox.SelectedItem is Establishment selected)
            {
                _establishments.Remove(selected);
                SaveDataToFile();
                RefreshListBox();
                ClearFields();
            }
        }

        /// <summary>
        /// Если выбран какой-то объект - отображает его в полях, иначе очищает поля.
        /// </summary>
        private void establishmentsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return; // не реагирует на изменение при обновлении списка
            if (establishmentsListBox.SelectedItem is Establishment selected)
            {
                ShowEstablishment(selected);
            }
            else
            {
                ClearFields();
            }
        }

        /// <summary>
        /// Валидация при изменении названия (автосохранение изменений).
        /// </summary>
        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentEstablishment == null) return;

            int cursorPos = nameTextBox.SelectionStart;

            try
            {
                _currentEstablishment.Name = nameTextBox.Text.Trim();
                nameTextBox.BackColor = AppColors.ValidOk;
                SaveDataToFile();
                RefreshListBoxKeepSelection(); // пересортировка, т.к. название влияет на порядок
            }
            catch
            {
                nameTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Валидация при изменении адреса (автосохранение изменений).
        /// </summary>
        private void addressTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentEstablishment == null) return;
            try
            {
                _currentEstablishment.Address = addressTextBox.Text.Trim();
                addressTextBox.BackColor = AppColors.ValidOk;
                SaveDataToFile();
            }
            catch
            {
                addressTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Валидация при изменении рейтинга (автосохранение изменений).
        /// </summary>
        private void ratingTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentEstablishment == null) return;
            if (double.TryParse(ratingTextBox.Text, out double rating))
            {
                try
                {
                    _currentEstablishment.Rating = rating;
                    ratingTextBox.BackColor = AppColors.ValidOk;
                    SaveDataToFile();
                }
                catch
                {
                    ratingTextBox.BackColor = AppColors.ValidError;
                }
            }
            else
            {
                ratingTextBox.BackColor = AppColors.ValidError;
            }
        }
        
        /// <summary>
        /// Сохраняет новую категорию у текущего объекта.
        /// </summary>
        private void categoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentEstablishment == null || _isUpdating) return;
            {
                _currentEstablishment.Category = (EstablishmentCategory)categoryComboBox.SelectedItem;
                SaveDataToFile();
                RefreshListBoxKeepSelection(); // пересортировка, т.к. категория влияет на порядок
            }
        }

        /// <summary>
        /// Обновление списка с сохранением текущего редактирования (курсор не сбивается).
        /// </summary>
        private void RefreshListBoxKeepSelection()
        {
            if (_isUpdating) return;
            int selIndex = establishmentsListBox.SelectedIndex;
            _establishments.Sort();

            // Быстрое обновление без вызова SelectedIndexChanged
            _isUpdating = true;
            establishmentsListBox.DataSource = null;
            establishmentsListBox.DataSource = _establishments;
            establishmentsListBox.SelectedIndex = selIndex >= 0 && selIndex < _establishments.Count ? selIndex : -1;
            _isUpdating = false;
        }
    }
}
