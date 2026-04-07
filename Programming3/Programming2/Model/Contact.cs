using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming3.Model
{
    internal class Contact
    {


        private string _name;

        /// <summary>
        /// Имя контакта ч/з открытые свойства и созданный метод
        /// </summary>
        /// 
        public string Name 
        {
            get {  return _name;}
            set
            {
                AssertStringContainsOnlyLetters(value, nameof(Name));
                _name = value;
            }
        }

        private string _surname;

        /// <summary>
        /// Фамилия контакта ч/з открытые свойства и созданный метод
        /// </summary>
        public string Surname 
        {
            get { return _surname; }
            set 
            {
                AssertStringContainsOnlyLetters(value, nameof(Surname));
                _surname = value;
            }
        }

        /// <summary>
        /// метод на проверку, что имя/фамилия содержит только символы английского алфавита
        /// </summary>
        /// <param name="value">Проверяемая строка</param>
        /// <param name="propertyName">Имя свойства для возвращения ошибки</param>
        /// <exception cref="ArgumentNullException">если строка пустая</exception>
        /// <exception cref="ArgumentException">если строка содержит нелатинские символы</exception>
        private void AssertStringContainsOnlyLetters(string value, string propertyName)
        {
            if (string.IsNullOrEmpty(value)) { throw new ArgumentNullException("Введите имя"); }
            
            foreach (char c in value) 
            {
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
                {
                    throw new ArgumentException($"{propertyName} содержит только английские буквы");
                }
            }

        }

        /// <summary>
        /// Почта(автосвойство)
        /// </summary>
        /// 
        public string email { get; set; }
        /// <summary>
        /// Номер телефона(автосвойство)
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей
        /// </summary>
        public Contact()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="name">Имя контакта</param>
        /// <param name="email">Почта</param>
        /// <param name="phone">Номер телефона</param>
        public Contact(string name, string surname, string email, string phone)
        {
            Name = name;
            Surname = surname;
            this.phone = phone;
            this.email = email;
        }
    }
}
