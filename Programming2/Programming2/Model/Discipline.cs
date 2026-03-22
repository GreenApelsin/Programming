using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Discipline
    {
        /// <summary>
        /// Название дисциплины
        /// </summary>
        public string name { get; set; }

        private int _grade;

        /// <summary>
        /// Оценка за дисциплину(от 2 до 5) ч/з открытые свойства
        /// </summary>
        public int Grade
        {
            get { return _grade; }
            set
            {
                if (value < 2 || value > 5)
                    throw new ArgumentException("Оценка в диапазоне от 2 до 5");
                _grade = value;
            }
        }
        private int _semester;

        /// <summary>
        /// Номер семестра(положительный)
        /// </summary>
        public int Semester
        {
            get { return _semester; }
            set
            {
                if (value <0)
                    throw new ArgumentException("Семестр должен быть больше, чем 0");
                _semester = value;
            }
        }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей
        /// </summary>
        public Discipline()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="name">Название дисциплины</param>
        /// <param name="grade">Оценка</param>
        /// <param name="semester">Номер семестра</param>
        public Discipline(string name, int grade, int semester)
        {
            this.name = name;
            Grade = grade;
            Semester = semester;
        }

    }
}
