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
        /// Пункт вылета.
        /// </summary>
        public string departurePoint { get; set; }

        /// <summary>
        /// Пункт назначения.
        /// </summary>
        public string destination { get; set; }


        /// <summary>
        /// Время полёта.
        /// </summary>
        private int _flightTime;

        /// <summary>
        /// Возвращает и задаёт время полёта(положительное).
        /// </summary>
        public int FlightTime 
        {
            get { return _flightTime; }
            set 
            {
                Validator.AssertOnPositiveValue(value, nameof(FlightTime));
                _flightTime = value;
            }
        
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Flight"/> без инициализации полей.
        /// </summary>
        public Flight()
        {

        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="Flight"/>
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
