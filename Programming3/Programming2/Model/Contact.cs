using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming3.Model
{
    internal class Contact
    {

        /// <summary>
        /// Имя контакта.
        /// </summary>
        private string _name;

        /// <summary>
        /// Возвращает и задаёт имя контакта.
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

        /// <summary>
        /// Фамилия контакта.
        /// </summary>
        private string _surname;

        /// <summary>
        /// Возвращает и задаёт фамилию контакта.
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
        /// Метод на проверку, что имя/фамилия содержит только символы английского алфавита.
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
        /// Почта.
        /// </summary>
        /// 
        public string email { get; set; }


        /// <summary>
        /// Номер телефона.
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Contact"/> без инициализации полей.
        /// </summary>
        public Contact()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Contact"/>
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
