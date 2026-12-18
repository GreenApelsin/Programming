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
    public partial class OrdersTab : UserControl
    {
        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers { get; set; }

        /// <summary>
        /// Список всех заказов, собранных из всех покупателей.
        /// </summary>
        private List<Order> _orders;

        /// <summary>
        /// Текущий выбранный заказ.
        /// </summary>
        private Order _currentOrder;

        /// <summary>
        /// Текущий выбранный приоритетный заказ.
        /// </summary>
        private PriorityOrder _selectedPriorityOrder;

        /// <summary>
        /// Создает экземпляр класса <see cref="OrdersTab"/>.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();
            _orders = new List<Order>();
            Customers = new List<Customer>();
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
            AddressControl.ReadOnly = true;
            DeliveryTimeComboBox.Items.AddRange(new object[] {
                "9:00 – 11:00",
                "11:00 – 13:00",
                "13:00 – 15:00",
                "15:00 – 17:00",
                "17:00 – 19:00",
                "19:00 – 21:00"
            });
        }

        /// <summary>
        /// Обновляет данные на вкладке.
        /// </summary>
        public void RefreshData()
        {
            UpdateOrders();
        }

        /// <summary>
        /// Собирает заказы всех покупателей и обновляет таблицу.
        /// </summary>
        private void UpdateOrders()
        {
            _orders.Clear();
            if (Customers != null)
            {
                foreach (var customer in Customers)
                {
                    _orders.AddRange(customer.Orders);
                }
            }

            OrdersDataGridView.Rows.Clear();
            foreach (var order in _orders)
            {
                string address = order.Address.ToString();

                OrdersDataGridView.Rows.Add(
                    order.Id,
                    order.DateCreated.ToString("g"),
                    order.Status,
                    GetCustomerName(order),
                    address,
                    order.Amount.ToString("C2"),
                    order.Total.ToString("C2")
                );
            }

            OrdersDataGridView.ClearSelection();
            OrdersDataGridView.CurrentCell = null;
            ClearOrderInfo();
        }

        /// <summary>
        /// Ищет имя покупателя по заказу.
        /// </summary>
        /// <param name="order">Текущий заказ.</param>
        /// <returns>Имя покупателя.</returns>
        private string GetCustomerName(Order order)
        {
            foreach (var customer in Customers)
            {
                if (customer.Orders.Contains(order))
                {
                    return customer.Fullname;
                }
            }
            return "Неизвестно";
        }

        /// <summary>
        /// Выбор заказа в таблице.
        /// </summary>
        private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (OrdersDataGridView.SelectedRows.Count > 0)
            {
                int index = OrdersDataGridView.SelectedRows[0].Index;
                if (index >= 0 && index < _orders.Count)
                {
                    _currentOrder = _orders[index];
                    ShowOrderInfo(_currentOrder);
                }
            }
        }

        /// <summary>
        /// Заполняет правую панель данными заказа.
        /// </summary>
        private void ShowOrderInfo(Order order)
        {
            IdTextBox.Text = order.Id.ToString();
            CreatedTextBox.Text = order.DateCreated.ToString();
            StatusComboBox.SelectedItem = order.Status;
            AddressControl.Address = order.Address;
            OrderItemsListBox.Items.Clear();
            OrderItemsListBox.Items.AddRange(order.Items.ToArray());
            AmountValueLabel.Text = order.Amount.ToString("C2");

            if (order is PriorityOrder priorityOrder)
            {
                _selectedPriorityOrder = priorityOrder;
                PriorityOptionsTableLayoutPanel.Visible = true; // Показывает панель с ComboBox
                DeliveryTimeComboBox.SelectedItem = priorityOrder.DeliveryTime;
            }
            else
            {
                _selectedPriorityOrder = null;
                PriorityOptionsTableLayoutPanel.Visible = false;
            }
        }

        /// <summary>
        /// Очищает панель заказа.
        /// </summary>
        private void ClearOrderInfo()
        {
            _currentOrder = null;
            IdTextBox.Text = "";
            CreatedTextBox.Text = "";
            StatusComboBox.SelectedIndex = -1;
            OrderItemsListBox.Items.Clear();
            AmountValueLabel.Text = "0,00";
            AddressControl.Address = new Address();
        }

        /// <summary>
        /// Изменяет статус заказа через ComboBox.
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentOrder == null) return;
            if (StatusComboBox.SelectedItem is OrderStatus status)
            {
                _currentOrder.Status = status;
                if (OrdersDataGridView.SelectedRows.Count > 0)
                {
                    OrdersDataGridView.SelectedRows[0].Cells[2].Value = status;
                }
            }
        }

        /// <summary>
        /// Устанавливает время доставки для текущго приоритетного заказа.
        /// </summary>
        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_selectedPriorityOrder != null && DeliveryTimeComboBox.SelectedItem is string time)
            {
                _selectedPriorityOrder.DeliveryTime = time;
            }
        }
    }
}
