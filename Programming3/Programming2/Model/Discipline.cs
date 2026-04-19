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
        /// Название дисциплины.
        /// </summary>
        public string name { get; set; }

        private int _grade;

        /// <summary>
        /// Оценка за дисциплину(от 2 до 5).
        /// </summary>
        public int Grade
        {
            get { return _grade; }
            set
            {
                Validator.AssertValueInRange(value, 2, 5, nameof(Grade));
                _grade = value;
            }
        }
        private int _semester;

        /// <summary>
        /// Номер семестра(положительный).
        /// </summary>
        public int Semester
        {
            get { return _semester; }
            set
            {
                Validator.AssertOnPositiveValue(value, nameof(Semester));
                _semester = value;
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Discipline"/> без инициализации полей.
        /// </summary>
        public Discipline()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Discipline"/>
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
