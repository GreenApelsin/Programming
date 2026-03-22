using Programming2.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using myFilm = Programming2.Model.Film;
using MyRectangle = Programming2.Model.Rectangle;


namespace Programming2
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Добавление закрытого поля для массива прямоугольников
        /// </summary>
        private MyRectangle[] _rectangles;
        /// <summary>
        /// Добавление закрытого поля для текущего прямоугольника
        /// </summary>
        private MyRectangle _currentRectangle;

        /// <summary>
        /// Добавление закрытого поля для массива фильмов
        /// </summary>
        private myFilm[] _films;

        /// <summary>
        /// Добавление закрытого поля для текущего фильма
        /// </summary>
        private myFilm _currentFilm;
        

        public Form1()
        {
            InitializeComponent();

            Random random = new Random();
            _rectangles = new MyRectangle[5];
            //заполнение массива из прямоугольников случайными значениями
            for (int i = 0; i < _rectangles.Length; i++)
            {
                float length = random.Next(10, 101);
                float width = random.Next(10, 101);
                // присваиваем каждый прямоугольник элементу массива
                _rectangles[i] = new MyRectangle(length, width, "Orange");
            }
          
            rectanglesListBox.SelectedIndex = 0;

            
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
        /// обработчик лист бокса прямоугольников
        /// </summary>
        private void rectanglesListBox_SelectedIndexChanged(object sender, EventArgs e) 
        {
            int index = rectanglesListBox.SelectedIndex;
            if (index>=0 && index < _rectangles.Length) 
            {
                _currentRectangle = _rectangles[index];
                lengthTextBox.Text = _currentRectangle.Length.ToString();
                widthTextBox.Text = _currentRectangle.Width.ToString();
                colorTextBox.Text = _currentRectangle.color;
            }
        }

        /// <summary>
        /// метод для обработки исключений длины текущего прямоугольника 
        /// </summary>
        private void lengthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(lengthTextBox.Text);
                _currentRectangle.Length = value;
                lengthTextBox.BackColor = Color.White;

            }

            catch 
            {
                lengthTextBox.BackColor = Color.LightPink;
            }
        }

        /// <summary>
        /// метод для обработки исключений ширины текущего прямоугольника
        /// </summary>
        private void widthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(widthTextBox.Text);
                _currentRectangle.Width = value;
                widthTextBox.BackColor = Color.White;
            }
            catch
            {
                widthTextBox.BackColor = Color.LightPink;
            }

        }

        /// <summary>
        /// сохраняет изменение цвета в свойстве color текущего прямоугольника
        /// </summary>
        private void colorTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentRectangle.color = colorTextBox.Text;
        }

        /// <summary>
        /// метод для нахождения индекса прямоугольника с наибольшей шириной
        /// </summary>
        /// <param name="_rectangles">непустой массив прямоугольников из текст листа</param>
        /// <returns>индекс прямоугольника с макс индексом</returns>
        private int FindRectangleWithMaxWidth(MyRectangle[] _rectangles)
        {
            int maxIndex = 0;
            float maxWidth = _rectangles[0].Width;

            for (int i =1; i<_rectangles.Length; i++)
            {
                if (_rectangles[i].Width> maxWidth)
                {
                    maxWidth = _rectangles[i].Width;
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

        /// <summary>
        /// обработчик кнопки для установки выбора на прямоугольник с нужным индексом
        /// </summary>
        private void findButton_Click(object sender, EventArgs e)
        {
            int index = FindRectangleWithMaxWidth(_rectangles);
            rectanglesListBox.SelectedIndex = index;

        }

        /// <summary>
        /// обработчик лист бокса фильмов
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
        /// сохраняет изменение названия в свойстве name текущего фильма
        /// </summary>
        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentFilm.name = nameTextBox.Text;
        }

        /// <summary>
        /// метод для обработки исключений продолжительности текущего фильма
        /// </summary>
        private void lastingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int value = int.Parse(lastingTextBox.Text);
                _currentFilm.Lasting = value;
                lastingTextBox.BackColor = Color.White;
            }
            catch
            {
                lastingTextBox.BackColor = Color.LightPink;
            }
        }

        /// <summary>
        /// метод для обработки исключений года выпуска текущего фильма
        /// </summary>
        private void yearTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int value = int.Parse(yearTextBox.Text);
                _currentFilm.Year = value;
                yearTextBox.BackColor = Color.White;
            }
            catch
            {
                yearTextBox.BackColor = Color.LightPink;
            }
        }

        /// <summary>
        /// сохраняет изменение жанра в свойстве genre текущего фильма
        /// </summary>
        private void genreTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentFilm.genre = genreTextBox.Text;
        }

        /// <summary>
        /// метод для обработки исключений рейтинга текущего фильма
        /// </summary>
        private void ratingTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(ratingTextBox.Text);
                _currentFilm.Rating = value;
                ratingTextBox.BackColor = Color.White;
            }
            catch
            {
                ratingTextBox.BackColor = Color.LightPink;
            }
        }

        /// <summary>
        /// метод для поиска индекса фильма с максимальным рейтингом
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
        /// обработчик кнопки для установки выбора на фильм с нужным индексом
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
