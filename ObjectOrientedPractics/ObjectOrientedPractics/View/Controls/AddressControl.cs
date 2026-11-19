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
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Controls
{
    /// <summary>
    /// Элемент управления для ввода и редактирования адреса доставки.
    /// </summary>
    public partial class AddressControl : UserControl
    {
        /// <summary>
        /// Адрес, отображаемый в элементе управления.
        /// </summary>
        private Address _address = new Address();

        /// <summary>
        /// Режим "только для чтения".
        /// </summary>
        private bool _readOnly;

        /// <summary>
        /// Возвращает и задаёт адрес.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Address Address
        {
            get
            {
                if (!ValidateAllFields())
                    return null;

                return new Address(
                    int.Parse(PostIndexTextBox.Text),
                    CountryTextBox.Text,
                    CityTextBox.Text,
                    StreetTextBox.Text,
                    BuildingTextBox.Text,
                    ApartmentTextBox.Text);
            }
        
            set
            {
                if (value == null)
                {
                    _address = new Address();
                }
                else
                {
                    _address = value;
                }

                PostIndexTextBox.Text = _address.Index == 0 ? "" : _address.Index.ToString();
                CountryTextBox.Text = _address.Country ?? "";
                CityTextBox.Text = _address.City ?? "";
                StreetTextBox.Text = _address.Street ?? "";
                BuildingTextBox.Text = _address.Building ?? "";
                ApartmentTextBox.Text = _address.Apartment ?? "";

                ClearError(PostIndexTextBox);
                ClearError(CountryTextBox);
                ClearError(CityTextBox);
                ClearError(StreetTextBox);
                ClearError(BuildingTextBox);
                ClearError(ApartmentTextBox);
            }
        }

        /// <summary>
        /// Возвращает и задаёт режим "только для чтения" для всех полей адреса.
        /// </summary>
        public bool ReadOnly
        {
            get { return _readOnly; }
            set
            {
                _readOnly = value;
                PostIndexTextBox.ReadOnly = value;
                CountryTextBox.ReadOnly = value;
                CityTextBox.ReadOnly = value;
                StreetTextBox.ReadOnly = value;
                BuildingTextBox.ReadOnly = value;
                ApartmentTextBox.ReadOnly = value;
            }
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="AddressControl"/>.
        /// </summary>
        public AddressControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Проверяет все поля на корректность.
        /// </summary>
        /// <returns>True, если все данные введены верно, иначе false.</returns>
        private bool ValidateAllFields()
        {
            bool isValid = true;

            // Проверка индекса (целое число от 100000 до 999999)
            if (!int.TryParse(PostIndexTextBox.Text, out int index))
            {
                SetError(PostIndexTextBox, "Индекс должен быть целым числом");
                isValid = false;
            }
            else if (index < 100000 || index > 999999)
            {
                SetError(PostIndexTextBox, "Индекс должен быть шестизначным числом");
                isValid = false;
            }
            else
            {
                ClearError(PostIndexTextBox);
            }

            // Проверка страны (до 50 символов)
            try
            {
                ValueValidator.AssertStringOnLength(CountryTextBox.Text, 50, "Country");
                ClearError(CountryTextBox);
            }
            catch (ArgumentException ex)
            {
                SetError(CountryTextBox, ex.Message);
                isValid = false;
            }

            // Проверка города (до 50 символов)
            try
            {
                ValueValidator.AssertStringOnLength(CityTextBox.Text, 50, "City");
                ClearError(CityTextBox);
            }
            catch (ArgumentException ex)
            {
                SetError(CityTextBox, ex.Message);
                isValid = false;
            }

            // Проверка улицы (до 100 символов)
            try
            {
                ValueValidator.AssertStringOnLength(StreetTextBox.Text, 100, "Street");
                ClearError(StreetTextBox);
            }
            catch (ArgumentException ex)
            {
                SetError(StreetTextBox, ex.Message);
                isValid = false;
            }

            // Проверка дома (до 10 символов)
            try
            {
                ValueValidator.AssertStringOnLength(BuildingTextBox.Text, 10, "Building");
                ClearError(BuildingTextBox);
            }
            catch (ArgumentException ex)
            {
                SetError(BuildingTextBox, ex.Message);
                isValid = false;
            }

            // Проверка квартиры (до 10 символов)
            try
            {
                ValueValidator.AssertStringOnLength(ApartmentTextBox.Text, 10, "Apartment");
                ClearError(ApartmentTextBox);
            }
            catch (ArgumentException ex)
            {
                SetError(ApartmentTextBox, ex.Message);
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Подсвечивает поле красным и показывает всплывающую подсказку с ошибкой.
        /// </summary>
        /// <param name="control">Элемент управления.</param>
        /// <param name="message">Всплывающая подсказка.</param>
        private void SetError(Control control, string message)
        {
            control.BackColor = AppColors.ValidError;
            AddressToolTip.SetToolTip(control, message);
        }

        /// <summary>
        /// Сбрасывает подсветку и убирает подсказку.
        /// </summary>
        /// <param name="control">Элемент управления.</param>
        private void ClearError(Control control)
        {
            control.BackColor = AppColors.ValidOk;
            AddressToolTip.SetToolTip(control, string.Empty);
        }


    }
}
