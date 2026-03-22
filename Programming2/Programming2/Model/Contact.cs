using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Contact
    {
        /// <summary>
        /// Имя контакта(автосвойство)
        /// </summary>
        /// 
        public string name { get; set; }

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
        public Contact(string name, string email, string phone)
        {
            this.name = name;
            this.phone = phone;
            this.email = email;
        }
    }
}
