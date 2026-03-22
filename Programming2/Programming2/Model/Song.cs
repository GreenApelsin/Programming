using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming2.Model
{
    internal class Song
    {
        /// <summary>
        /// Название песни
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Исполнитель
        /// </summary>
        public string singer { get; set; }

        /// <summary>
        /// Настроение песни
        /// </summary>
        public string vibe { get; set; }

        /// <summary>
        /// Создание конструктора без аргументов, для возможности создания объектов без инициализации полей
        /// </summary>
        public Song()
        {

        }

        /// <summary>
        /// Инициализация всех полей класса(через проверки из свойств)
        /// </summary>
        /// <param name="name">Название песни</param>
        /// <param name="singer">Исполнитель</param>
        /// <param name="vibe">Настроение песни</param>
        public Song(string name, string singer, string vibe)
        {
            this.name = name;
            this.singer = singer;
            this.vibe = vibe;
        }
    }
}
