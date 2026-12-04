using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Model.Enums;


namespace ObjectOrientedPractics.View.Tabs
{
    public partial class PriorityOrdersTab : UserControl
    {
        /// <summary>
        /// Список всех товаров (передается из MainForm).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items { get; set; }

        /// <summary>
        /// Текущий приоритетный заказ.
        /// </summary>
        private PriorityOrder _currentPriorityOrder;

        public PriorityOrdersTab()
        {
            InitializeComponent();
            Items = new List<Item>();

            // Инициализация ComboBox статусами
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));

            // Инициализация ComboBox временем доставки
            DeliveryTimeComboBox.Items.AddRange(new object[] {
                "9:00 – 11:00",
                "11:00 – 13:00",
                "13:00 – 15:00",
                "15:00 – 17:00",
                "17:00 – 19:00",
                "19:00 – 21:00"
            });

            // Создание первого пустого заказ при запуске
            CreateNewOrder();
        }

        /// <summary>
        /// Создает новый пустой приоритетный заказ.
        /// </summary>
        private void CreateNewOrder()
        {
            Address defaultAddress = new Address(100000, "Не указана", "Не указан", "Не указана", "0", "0");
            _currentPriorityOrder = new PriorityOrder(
                new List<Item>(),
                defaultAddress,
                DateTime.Today.AddDays(1),
                "9:00 – 11:00" // Время по умолчанию
            );
            UpdateOrderInfo();
        }

        /// <summary>
        /// Обновляет интерфейс по текущему заказу.
        /// </summary>
        private void UpdateOrderInfo()
        {
            IdTextBox.Text = _currentPriorityOrder.Id.ToString();
            CreatedTextBox.Text = _currentPriorityOrder.DateCreated.ToString("g");
            StatusComboBox.SelectedItem = _currentPriorityOrder.Status;
            DeliveryTimeComboBox.SelectedItem = _currentPriorityOrder.DeliveryTime;
            AddressControl.Address = _currentPriorityOrder.Address;
            OrderItemsListBox.Items.Clear();
            OrderItemsListBox.Items.AddRange(_currentPriorityOrder.Items.ToArray());
            AmountValueLabel.Text = _currentPriorityOrder.Amount.ToString("C2");
        }

        /// <summary>
        /// Сохраняет изменение статуса
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentPriorityOrder == null) return;
            if (StatusComboBox.SelectedItem is OrderStatus status)
            {
                _currentPriorityOrder.Status = status;
            }
        }

        /// <summary>
        /// Сохраняет изменение времени
        /// </summary>
        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentPriorityOrder == null) return;
            if (DeliveryTimeComboBox.SelectedItem is string time)
            {
                _currentPriorityOrder.DeliveryTime = time;
            }
        }

        /// <summary>
        /// Случайно добавляет товар.
        /// </summary>
        private void AddItemButton_Click(object sender, EventArgs e)
        {
            if (Items != null && Items.Count > 0)
            {
                // Берем случайный товар из общего списка
                Random rnd = new Random();
                Item randomItem = Items[rnd.Next(Items.Count)];

                _currentPriorityOrder.Items.Add(randomItem);
                UpdateOrderInfo();
            }
        }

        /// <summary>
        /// Удаляет товар.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            int index = OrderItemsListBox.SelectedIndex;

            if (index >= 0)
            {
                _currentPriorityOrder.Items.RemoveAt(index);
                UpdateOrderInfo();

                if (OrderItemsListBox.Items.Count > 0)
                {
                    if (index < OrderItemsListBox.Items.Count)
                    {
                        OrderItemsListBox.SelectedIndex = index; // Выделяем следующий
                    }
                    else
                    {
                        OrderItemsListBox.SelectedIndex = OrderItemsListBox.Items.Count - 1; // Выделяем последний
                    }
                }
            }
        }

        /// <summary>
        /// Удаляет заказ и создаёт новый.
        /// </summary>
        private void ClearOrderButton_Click(object sender, EventArgs e)
        {
            CreateNewOrder();
        }
    }
}
