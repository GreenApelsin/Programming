using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с товарами: добавление, удаление, редактирование.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Список, в котором хранятся все объекты Items.
        /// </summary>
        List<Item> _items = new List<Item>();

        /// <summary>
        /// Текущий товар.
        /// </summary>
        private Item _currentItem;

        /// <summary>
        /// Список товаров, отображаемых в ListBox с учётом фильтра.
        /// </summary>
        private List<Item> _displayedItems = new List<Item>();

        /// <summary>
        /// Событие изменения списка товаров: добавление, удаление или редактирование.
        /// </summary>
        public event EventHandler<EventArgs> ItemsChanged;

        public ItemsTab()
        {
            InitializeComponent();
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
            ClearFields();
            OrderByComboBox.Items.AddRange(new object[]
            {
                "Name",
                "Cost (Ascending)",
                "Cost (Descending)"
            });
            OrderByComboBox.SelectedIndex = 0;

        }

        /// <summary>
        /// Очищает поля ввода и сброс цветов.
        /// </summary>
        private void ClearFields()
        {
            _currentItem = null;
            IdTextBox.Text = "";
            CostTextBox.Text = "";
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CategoryComboBox.SelectedIndex = -1;
            ResetFieldColors();
        }

        /// <summary>
        /// Обновляет поля ввода данными выбранного товара.
        /// </summary>
        /// <param name="item">Выбранный товар.</param>
        private void ShowItem(Item item)
        {
            if (item == null) return;
            _currentItem = item;
            IdTextBox.Text = item.Id.ToString();
            CostTextBox.Text = item.Cost.ToString();
            NameTextBox.Text = item.Name;
            DescriptionTextBox.Text = item.Info;
            CategoryComboBox.SelectedItem = item.Category;
            ResetFieldColors();
        }

        /// <summary>
        /// Сброс всех полей на белый цвет.
        /// </summary>
        private void ResetFieldColors()
        {
            NameTextBox.BackColor = AppColors.ValidOk;
            IdTextBox.BackColor = AppColors.ValidOk;
            CostTextBox.BackColor = AppColors.ValidOk;
            DescriptionTextBox.BackColor = AppColors.ValidOk;
            CategoryComboBox.BackColor = AppColors.ValidOk;
        }

        /// <summary>
        /// Валидация ввода для кнопки "Добавить".
        /// </summary>
        /// <param name="item">Новый товар.</param>
        /// <returns>Возвращает true, если создать товар удалось. Иначе - false.</returns>
        private bool TryGetItemFromFields(out Item item)
        {
            item = null;
            ResetFieldColors();

            string name = NameTextBox.Text.Trim();
            string info = DescriptionTextBox.Text.Trim();

            if (!(CategoryComboBox.SelectedItem is Category category))
            {
                CategoryComboBox.BackColor = AppColors.ValidError;
                return false;
            }

            if (!double.TryParse(CostTextBox.Text, out double cost))
            {
                Console.WriteLine("Введите корректное число");
                CostTextBox.BackColor = AppColors.ValidError;
                return false;
            }
            try
            {
                item = new Item(name, info, cost, category);
                return true;
            }
            catch (ArgumentException ex)
            {
                // Подсвечиваем проблемные поля по сообщению.
                if (ex.Message.Contains(nameof(Item.Name)))
                    NameTextBox.BackColor = AppColors.ValidError;
                if (ex.Message.Contains(nameof(Item.Info)))
                    DescriptionTextBox.BackColor = AppColors.ValidError;
                if (ex.Message.Contains(nameof(Item.Cost)))
                    CostTextBox.BackColor = AppColors.ValidError;

                return false;
            }
        }

        /// <summary>
        /// Добавляет товар.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            if (TryGetItemFromFields(out Item newItem))
            {
                _items.Add(newItem);
                UpdateDisplayedItems();

                int index = _displayedItems.IndexOf(newItem);
                if (index >= 0)
                {
                    ItemsListBox.SelectedIndex = index;
                }
                ClearFields();
                OnItemsChanged();
            }
        }

        /// <summary>
        /// Удаляет товар.
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is Item selected)
            {
                _items.Remove(selected);
                UpdateDisplayedItems();
                OnItemsChanged();
            }
        }

        /// <summary>
        /// Если выбран какой-то объект - отображает его в полях, иначе очищает поля.
        /// </summary>
        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedItem is Item selected)
            {
                ShowItem(selected);
            }
            else
            {
                ClearFields();
            }
        }

        /// <summary>
        /// Меняет значение категории у выбранного товара.
        /// </summary>
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentItem == null) return;
            if (CategoryComboBox.SelectedItem is Category category)
            {
                if (_currentItem.Category == category) return;
                _currentItem.Category = category;
                OnItemsChanged();
            }
        }

        /// <summary>
        /// Возвращает и задаёт список товаров, отображаемый на вкладке.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value ?? new List<Item>();
                UpdateDisplayedItems();
            }
        }

        /// <summary>
        /// Обработчик поиска.
        /// </summary>
        private void FindTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }

        /// <summary>
        /// Обновляет список отображаемых товаров с учётом поиска и сортировки.
        /// </summary>
        private void UpdateDisplayedItems()
        {
            Item selectedItem = ItemsListBox.SelectedItem as Item;

            List<Item> filtered;
            if (string.IsNullOrWhiteSpace(FindTextBox.Text))
            {
                filtered = new List<Item>(_items);
            }
            else
            {
                filtered = DataTools.Filter(
                    _items, item => item.Name.Contains(FindTextBox.Text));
            }

            List<Item> sorted;
            switch (OrderByComboBox.SelectedIndex)
            {
                case 1:
                    sorted = DataTools.Sort(filtered, DataTools.SortByCostAscending);
                    break;
                case 2:
                    sorted = DataTools.Sort(filtered, DataTools.SortByCostDescending);
                    break;
                default:
                    sorted = DataTools.Sort(filtered, DataTools.SortByName);
                    break;
            }

            _displayedItems = sorted;

            ItemsListBox.Items.Clear();
            foreach (Item item in _displayedItems)
            {
                ItemsListBox.Items.Add(item);
            }

            if (selectedItem != null)
            {
                int index = _displayedItems.IndexOf(selectedItem);
                if (index >= 0)
                {
                    ItemsListBox.SelectedIndex = index;
                }
            }
        }

        /// <summary>
        /// Обрабатывает смену способа сортировки.
        /// </summary>
        private void OrderByComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }

        /// <summary>
        /// Зажигает событие изменения списка товаров.
        /// </summary>
        private void OnItemsChanged()
        {
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}