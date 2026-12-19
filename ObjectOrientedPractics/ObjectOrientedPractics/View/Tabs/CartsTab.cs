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

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class CartsTab : UserControl
    {
        /// <summary>
        /// Возвращает и задаёт список товаров.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Item> Items { get; set; }

        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers { get; set; }

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer _currentCustomer;

        /// <summary>
        /// Событие создания нового заказа.
        /// </summary>
        public event EventHandler<EventArgs> OrderCreated;

        /// <summary>
        /// Создает экземпляр класса <see cref="CartsTab"/>.
        /// </summary>
        public CartsTab()
        {
            InitializeComponent();
            Items = new List<Item>();
            Customers = new List<Customer>();
        }

        /// <summary>
        /// Обновляет данные на вкладке.
        /// </summary>
        public void RefreshData()
        {
            ItemsListBox.Items.Clear();
            if (Items != null)
            {
                ItemsListBox.Items.AddRange(Items.ToArray());
            }
            CustomerComboBox.Items.Clear();
            if (Customers != null)
            {
                CustomerComboBox.Items.AddRange(Customers.ToArray());
            }

            _currentCustomer = null;
            CustomerComboBox.SelectedIndex = -1;
            CartListBox.Items.Clear();
            AmountValueLabel.Text = "0,00";

            DiscountsCheckedListBox.Items.Clear();
            DiscountAmountLabel.Text = "0,00";
            TotalLabel.Text = "0,00";
        }

        /// <summary>
        /// Обновляет отображение корзины и суммы.
        /// </summary>
        private void UpdateCartDisplay()
        {
            CartListBox.Items.Clear();
            if (_currentCustomer != null && _currentCustomer.Cart != null)
            {
                CartListBox.Items.AddRange(_currentCustomer.Cart.Items.ToArray());
                AmountValueLabel.Text = _currentCustomer.Cart.Amount.ToString("C2"); // Формат валюты
            }
            else
            {
                AmountValueLabel.Text = "0,00";
            }
        }

        /// <summary>
        /// Показывает товары из корзины выбранного покупателя.
        /// </summary>
        private void CustomerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerComboBox.SelectedItem is Customer customer)
            {
                _currentCustomer = customer;
                UpdateCartDisplay();
                UpdateDiscounts();
            }
            else
            {
                _currentCustomer = null;
                UpdateCartDisplay();
                UpdateDiscounts();
            }
        }

        /// <summary>
        /// Добавляет товар в корзину.
        /// </summary>
        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Сначала выберите покупателя!", "Ошибка");
                return;
            }

            if (ItemsListBox.SelectedItem is Item selectedItem)
            {
                _currentCustomer.Cart.Items.Add(selectedItem);
                UpdateCartDisplay();
                UpdateTotals();
            }
        }

        /// <summary>
        /// Удаляет товар из корзины.
        /// </summary>
        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            if (CartListBox.SelectedItem is Item selectedItem)
            {
                _currentCustomer.Cart.Items.Remove(selectedItem);
                UpdateCartDisplay();
                UpdateTotals();
            }
        }

        /// <summary>
        /// Удаляет все товары из корзины.
        /// </summary>
        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            _currentCustomer.Cart.Items.Clear();
            UpdateCartDisplay();
        }

        /// <summary>
        /// Создаёт заказ.
        /// </summary>
        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || _currentCustomer.Cart.Items.Count == 0) return;

            List<Item> orderItems = new List<Item>(_currentCustomer.Cart.Items);
            double totalDiscount = 0;

            for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    IDiscount discount = _currentCustomer.Discounts[i];
                    totalDiscount += discount.Apply(orderItems);
                }
            }

            Order newOrder;
            if (_currentCustomer.IsPriority)
            {
                // Кладём тип PriorityOrder в Order
                newOrder = new PriorityOrder(orderItems, _currentCustomer.Address, DateTime.Today.AddDays(1), "9:00 – 11:00");
            }
            else
            {
                newOrder = new Order(orderItems, _currentCustomer.Address);
            }

            newOrder.DiscountAmount = totalDiscount;
            _currentCustomer.Orders.Add(newOrder);

            foreach (var discount in _currentCustomer.Discounts)
            {
                discount.Update(orderItems);
            }

            _currentCustomer.Cart.Items.Clear();
            UpdateCartDisplay();
            UpdateDiscounts();
            OnOrderCreated();
        }

        /// <summary>
        /// Обновляет список скидок в CheckedListBox.
        /// </summary>
        private void UpdateDiscounts()
        {
            DiscountsCheckedListBox.Items.Clear();
            if (_currentCustomer != null)
            {
                foreach (var discount in _currentCustomer.Discounts)
                {
                    DiscountsCheckedListBox.Items.Add(discount.Info);
                }
                for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
                {
                    DiscountsCheckedListBox.SetItemChecked(i, true);
                }
            }
            UpdateTotals();
        }

        /// <summary>
        /// Пересчитывает скидку и итоговую сумму.
        /// </summary>
        private void UpdateTotals()
        {
            if (_currentCustomer == null) return;

            double cartAmount = _currentCustomer.Cart.Amount;
            double totalDiscount = 0;

            // Проходим по всем скидкам. Если галочка стоит - рассчитываем скидку.
            for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    IDiscount discount = _currentCustomer.Discounts[i];
                    totalDiscount += discount.Calculate(_currentCustomer.Cart.Items);
                }
            }
            if (totalDiscount > cartAmount)
            {
                totalDiscount = cartAmount;
            }

            double total = cartAmount - totalDiscount;

            DiscountAmountLabel.Text = totalDiscount.ToString("C2");
            TotalLabel.Text = total.ToString("C2");
        }

        private void DiscountsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Откладываем пересчет, так как галочка меняет состояние после события
            this.BeginInvoke((MethodInvoker)delegate { UpdateTotals(); });
        }

        /// <summary>
        /// Зажигает событие создания нового заказа.
        /// </summary>
        private void OnOrderCreated()
        {
            OrderCreated?.Invoke(this, EventArgs.Empty);
        }
    }
}
