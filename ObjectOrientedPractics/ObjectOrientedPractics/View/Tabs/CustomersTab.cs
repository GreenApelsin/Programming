using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.View.Controls;
using ObjectOrientedPractics.View.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с покупателями: добавление, удаление, редактирование.
    /// </summary>
    public partial class CustomersTab : UserControl
    {
        /// <summary>
        /// Список, в котором хранятся все объекты Customers.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Текущий покупатель.
        /// </summary>
        private Customer _currentCustomer;

        /// <summary>
        /// Событие изменения списка покупателей: добавление, удаление или редактирование.
        /// </summary>
        public event EventHandler<EventArgs> CustomersChanged;

        /// <summary>
        /// Создает экземпляр класса <see cref="CustomersTab"/>.
        /// </summary>
        public CustomersTab()
        {
            InitializeComponent();
            ClearFields();
        }

        /// <summary>
        /// Очищает поля ввода и сброс цветов.
        /// </summary>
        private void ClearFields()
        {
            _currentCustomer = null;
            IdTextBox.Text = "";
            FullNameTextBox.Text = "";
            IsPriorityCheckBox.Checked = false;
            addressControl.Address = new Address(); // Сбрасываем адрес на пустой
            ResetFieldColors();
            DiscountsListBox.Items.Clear();
        }

        /// <summary>
        /// Обновляет поля ввода данными выбранного покупателя.
        /// </summary>
        /// <param name="customer">Выбранный покупатель.</param>
        private void ShowCustomer(Customer customer)
        {
            if (customer == null) return;
            _currentCustomer = customer;
            IdTextBox.Text = customer.Id.ToString();
            FullNameTextBox.Text = customer.Fullname;
            IsPriorityCheckBox.Checked = customer.IsPriority;
            addressControl.Address = customer.Address;

            ResetFieldColors();
            UpdateDiscountsList();
        }

        /// <summary>
        /// Сброс всех полей на белый цвет.
        /// </summary>
        private void ResetFieldColors()
        {
            FullNameTextBox.BackColor = AppColors.ValidOk;
            IdTextBox.BackColor = AppColors.ValidOk;
        }

        /// <summary>
        /// Валидация ввода для кнопки "Добавить".
        /// </summary>
        /// <param name="customer">Новый покупатель.</param>
        /// <returns>Возвращает true, если создать покупателя удалось. Иначе - false.</returns>
        private bool TryGetCustomerFromFields(out Customer customer)
        {
            customer = null;
            ResetFieldColors();

            string fullname = FullNameTextBox.Text.Trim();

            Address address = addressControl.Address;
            if (address == null)
            {
                // AddressControl уже покрасил поля в красный, просто выходим.
                return false;
            }

            try
            {
                customer = new Customer(fullname, address);
                customer.IsPriority = IsPriorityCheckBox.Checked;
                return true;
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains(nameof(Customer.Fullname)))
                    FullNameTextBox.BackColor = AppColors.ValidError;

                return false;
            }
        }

        /// <summary>
        /// Добавляет покупателя.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            if (TryGetCustomerFromFields(out Customer newCustomer))
            {
                _customers.Add(newCustomer);
                CustomersListBox.Items.Add(newCustomer);
                CustomersListBox.SelectedItem = newCustomer;
                ClearFields();
                CustomersListBox.SelectedIndex = -1;
                OnCustomersChanged();
            }
        }

        /// <summary>
        /// Удаляет покупателя.
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is Customer selected)
            {
                _customers.Remove(selected);
                CustomersListBox.Items.Remove(selected);
                ClearFields();
                OnCustomersChanged();
            }
        }

        /// <summary>
        /// Если выбран какой-то объект - отображает его в полях, иначе очищает поля.
        /// </summary>
        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedItem is Customer selected)
            {
                ShowCustomer(selected);
            }
            else
            {
                ClearFields();
            }
        }

        /// <summary>
        /// Возвращает и задаёт список покупателей, отображаемый на вкладке.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value ?? new List<Customer>();
                CustomersListBox.Items.Clear();
                CustomersListBox.Items.AddRange(_customers.ToArray());
                ClearFields();
            }
        }

        /// <summary>
        /// Записывает текущее состояние флажка.
        /// </summary>
        private void IsPriorityCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_currentCustomer != null)
            {
                _currentCustomer.IsPriority = IsPriorityCheckBox.Checked;
            }
        }

        /// <summary>
        /// Обновляет список скидок на экране.
        /// </summary>
        private void UpdateDiscountsList()
        {
            DiscountsListBox.Items.Clear();
            if (_currentCustomer != null && _currentCustomer.Discounts != null)
            {
                foreach (var discount in _currentCustomer.Discounts)
                {
                    // Добавляем строку Info скидки в список
                    DiscountsListBox.Items.Add(discount.Info);
                }
            }
        }

        /// <summary>
        /// Валидация кнопки "добавить".
        /// </summary>
        private void AddDiscountButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            using (AddDiscountForm form = new AddDiscountForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Создание новой процентной скидки на выбранную категорию
                    PercentDiscount newDiscount = new PercentDiscount(form.SelectedCategory);
                    _currentCustomer.Discounts.Add(newDiscount);

                    UpdateDiscountsList();
                }
            }
        }

        /// <summary>
        /// Валидация кнопки "удалить".
        /// </summary>
        private void RemoveDiscountButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            int index = DiscountsListBox.SelectedIndex;

            // Индекс 0 - это накопительная скидка. Её удалять нельзя.
            if (index > 0)
            {
                _currentCustomer.Discounts.RemoveAt(index);
                UpdateDiscountsList();
            }
            else if (index == 0)
            {
                MessageBox.Show("Накопительную скидку удалить нельзя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        /// <summary>
        /// Зажигает событие изменения списка покупателей.
        /// </summary>
        private void OnCustomersChanged()
        {
            CustomersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}