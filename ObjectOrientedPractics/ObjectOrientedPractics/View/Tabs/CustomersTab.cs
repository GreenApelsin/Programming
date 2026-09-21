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
        List<Customer> _customers = new List<Customer>();


        /// <summary>
        /// Текущий покупатель.
        /// </summary>
        private Customer _currentCustomer;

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
            AddressTextBox.Text = "";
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
            AddressTextBox.Text = customer.Address;
            ResetFieldColors();
        }

        /// <summary>
        /// Сброс всех полей на белый цвет.
        /// </summary>
        private void ResetFieldColors()
        {
            FullNameTextBox.BackColor = AppColors.ValidOk;
            IdTextBox.BackColor = AppColors.ValidOk;
            AddressTextBox.BackColor = AppColors.ValidOk;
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
            string address = AddressTextBox.Text.Trim();

            try
            {
                customer = new Customer(fullname, address);
                return true;
            }
            catch (ArgumentException ex)
            {
                // Подсвечиваем проблемные поля по сообщению.
                if (ex.Message.Contains(nameof(Customer.Fullname)))
                    FullNameTextBox.BackColor = AppColors.ValidError;
                if (ex.Message.Contains(nameof(Customer.Address)))
                    AddressTextBox.BackColor = AppColors.ValidError;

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

    }
}
