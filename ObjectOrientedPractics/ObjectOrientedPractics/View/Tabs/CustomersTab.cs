using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Controls;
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
            addressControl.Address = new Address(); // Сбрасываем адрес на пустой
            ResetFieldColors();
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

            addressControl.Address = customer.Address;

            ResetFieldColors();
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

            // Берем адрес: если внутри AddressControl есть ошибки, вернёт null.
            Address address = addressControl.Address;
            if (address == null)
            {
                // AddressControl уже покрасил поля в красный, просто выходим.
                return false;
            }

            try
            {
                customer = new Customer(fullname, address);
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

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        /// <summary>
        /// Возвращает и задаёт список покупателей, отображаемый на вкладке.
        /// </summary>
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
    }
}