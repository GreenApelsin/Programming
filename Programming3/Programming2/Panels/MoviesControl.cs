using Programming2.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using myFilm = Programming2.Model.Film;

namespace Programming2.Panels
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с фильмами.
    /// </summary>
    public partial class MoviesControl : UserControl
    {

        /// <summary>
        /// Массив фильмов.
        /// </summary>
        private myFilm[] _films;

        /// <summary>
        /// Текущий выбранный фильм.
        /// </summary>
        private myFilm _currentFilm;

        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="MoviesControl"/>.
        /// </summary>
        public MoviesControl()
        {
            InitializeComponent();
            Random random = new Random();

            _films = new Film[5];
            int currentYear = DateTime.Now.Year;
            //заполнение массива из фильмов случайными значениями
            for (int i = 0; i < _films.Length; i++)
            {
                string name = $"Film {i + 1}";
                int lating = random.Next(60, 181);
                int year = random.Next(1900, currentYear + 1);
                string genre = "Drama";
                float rating = (float)(random.NextDouble() * 10);
                _films[i] = new Film(name, lating, year, genre, rating);
            }

            filmsListBox.SelectedIndex = 0;
        }


        /// <summary>
        /// Обновляет текстовые поля в лист боксе при смене фильма.
        /// </summary>
        private void filmsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = filmsListBox.SelectedIndex;
            if (index >= 0 && index < _films.Length)
            {
                _currentFilm = _films[index];
                // Обновляем текстовые поля
                nameTextBox.Text = _currentFilm.name;
                lastingTextBox.Text = _currentFilm.Lasting.ToString();
                yearTextBox.Text = _currentFilm.Year.ToString();
                genreTextBox.Text = _currentFilm.genre;
                ratingTextBox.Text = _currentFilm.Rating.ToString();
            }
        }

        /// <summary>
        /// Сохраняет изменение названия в свойстве name текущего фильма.
        /// </summary>
        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentFilm.name = nameTextBox.Text;
        }

        /// <summary>
        /// Метод для обработки исключений продолжительности текущего фильма.
        /// </summary>
        private void lastingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int value = int.Parse(lastingTextBox.Text);
                _currentFilm.Lasting = value;
                lastingTextBox.BackColor = AppColors.ValidOk;
            }
            catch
            {
                lastingTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Метод для обработки исключений года выпуска текущего фильма.
        /// </summary>
        private void yearTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int value = int.Parse(yearTextBox.Text);
                _currentFilm.Year = value;
                yearTextBox.BackColor = AppColors.ValidOk;
            }
            catch
            {
                yearTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Сохраняет изменение жанра в свойстве genre текущего фильма.
        /// </summary>
        private void genreTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentFilm.genre = genreTextBox.Text;
        }

        /// <summary>
        /// Метод для обработки исключений рейтинга текущего фильма.
        /// </summary>
        private void ratingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(ratingTextBox.Text);
                _currentFilm.Rating = value;
                ratingTextBox.BackColor = AppColors.ValidOk;
            }
            catch
            {
                ratingTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Метод для поиска индекса фильма с максимальным рейтингом.
        /// </summary>
        /// <param name="films">массив фильмов</param>
        /// <returns>индекс фильма с макс рейтингом</returns>
        private int FindFilmWithMaxRating(Film[] films)
        {
            int maxIndex = 0;
            double maxRating = films[0].Rating;

            for (int i = 1; i < films.Length; i++)
            {
                if (films[i].Rating > maxRating)
                {
                    maxRating = films[i].Rating;
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

        /// <summary>
        /// Обработчик кнопки для установки выбора на фильм с нужным индексом.
        /// </summary>
        private void findFilmButton_Click(object sender, EventArgs e)
        {
            int index = FindFilmWithMaxRating(_films);
            if (index >= 0 && index < filmsListBox.Items.Count)
            {
                filmsListBox.SelectedIndex = index;
            }
        }
    }
}
