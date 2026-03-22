using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Flight
    {
        /// <summary>
        /// Пункт вылета(автосвойство)
        /// </summary>
        public string departurePoint { get; set; }

        /// <summary>
        /// Пункт назначения(автосвойство)
        /// </summary>
        public string destination { get; set; }

        private int _flightTime;

        /// <summary>
        /// время полёта(положительное) ч/з открытые свойства
        /// </summary>
        public int FlightTime 
        {
            get { return _flightTime; }
            set 
            {
                if (value <= 0)
                    throw new ArgumentException("Время полёта не может быть <=0");
                _flightTime = value;
            }
        
        }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей.
        /// </summary>
        public Flight()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="departurePoint">Пункт вылета</param>
        /// <param name="destination">Пункт назначения</param>
        /// <param name="flightTime">Время полёта</param>
        public Flight(string departurePoint, string destination, int flightTime)
        {
            this.departurePoint = departurePoint;
            this.destination = destination;
            FlightTime = flightTime;
        }
    }
}
