using Programming2.Model;
using Programming2.Model.Enums;
using Programming2.Model.Geometry;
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

        /// <summary>
        /// // список всех прямоугольников
        /// </summary>
        private List<Model.Rectangle> _rectanglesList = new List<Model.Rectangle>();
        /// <summary>
        /// // текущий выбранный прямоугольник
        /// </summary>
        private Model.Rectangle _currentRectangleInList;

        /// <summary>
        /// список, который хранит ссылки на все панели, отображающие прямоугольники на канве
        /// </summary>
        private List<Panel> _rectanglePanels = new List<Panel>();



        public Form1()
        {
            InitializeComponent();
            LoadEnums();
            LoadSeasons();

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


        private Dictionary<string, Type> enumTypes = new Dictionary<string, Type>()
        {
            {"Color", typeof(Model.Enums.Color) },
            {"EducationForm", typeof(Model.Enums.EducationForm) },
            {"Genre", typeof(Model.Enums.Genre) },
            {"Manufacturer", typeof(Model.Enums.SmartphoneManufacturer) },
            {"Season", typeof(Model.Enums.Season) },
            {"Weekday", typeof(Model.Enums.Weekday) }
        };

        /// <summary>
        /// заполнение левого лист бокса
        /// </summary>
        private void LoadEnums()
        {
            EnumsListBox.Items.Clear();
            foreach (string name in enumTypes.Keys)
            {
                EnumsListBox.Items.Add(name);
            }
            EnumsListBox.SelectedIndex = 0;
        }

        /// <summary>
        /// обработчик левого лист бокса(чтобы в правом выводились значения)
        /// </summary>
        private void EnumsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedName = Convert.ToString(EnumsListBox.SelectedItem);
            if (selectedName != null && enumTypes.ContainsKey(selectedName))
            {
                Type enumType = enumTypes[selectedName];
                Array values = Enum.GetValues(enumType);
                ValuesListBox.Items.Clear();
                foreach (var value in values)
                {
                    ValuesListBox.Items.Add(value);
                }
                if (ValuesListBox.Items.Count > 0)
                    ValuesListBox.SelectedIndex = 0;
            }
        }
        /// <summary>
        /// обработчик правого лист бокса(чтобы в текст боксе выводилось соотв-ее числовое значение)
        /// </summary>
        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem != null)
            {
                int intValue = (int)ValuesListBox.SelectedItem;
                IntValueTextBox.Text = intValue.ToString();
            }
        }

        /// <summary>
        /// обработчик кнопки Parse
        /// </summary>
        private void btnParse_Click(object sender, EventArgs e)
        {
            string input = tbParseInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                tbParseResult.Text = "Введите название дня недели";
                return;
            }
            if (Enum.TryParse(input, true, out Weekday result)) //true игнорирует регистр
            {
                int numericValue = (int)result + 1;
                tbParseResult.Text = $"Это день недели ({result} = {numericValue})";
            }
            else
            {
                tbParseResult.Text = "Нет такого дня недели";
            }
        }

        /// <summary>
        /// заполнение ComboBox временами года
        /// </summary>
        private void LoadSeasons()
        {
            Array seasons = Enum.GetValues(typeof(Season));
            foreach (var season in seasons)
            {
                cbSeason.Items.Add(season);
            }
            cbSeason.SelectedIndex = 0;

        }

        /// <summary>
        /// обработчик кнопки Go!
        /// </summary>
        private void btnGo_Click(object sender, EventArgs e)
        {
            if (cbSeason.SelectedItem == null) return;

            Season selectedSeason = (Season)cbSeason.SelectedItem;

            switch (selectedSeason)
            {
                case Season.Summer:
                    MessageBox.Show("Ура! Солнце!", "Сезон");
                    break;
                case Season.Autumn:
                    BackColor = ColorTranslator.FromHtml("#e29c45");
                    break;
                case Season.Winter:
                    MessageBox.Show("Бррр! Холодно!", "Сезон");
                    break;
                case Season.Spring:
                    BackColor = ColorTranslator.FromHtml("#559c45");
                    break;
                default:
                    break;
            }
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

                // Обновление полей центра
                centerXTextBox.Text = _currentRectangle.Center.X.ToString();
                centerYTextBox.Text = _currentRectangle.Center.Y.ToString();

                idTextBox.Text = _currentRectangle.Id.ToString();

            }
        }

        /// <summary>
        /// метод для обработки исключений координаты X текущего прямоугольника и перерисовки прямоугольника при редактировании коорд-ты X
        /// </summary>
        private void rectXTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectXTextBox.SelectionStart;

            try
            {
                int x = int.Parse(rectXTextBox.Text);
                _currentRectangleInList.X = x;
                rectXTextBox.BackColor = System.Drawing.Color.White;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }

            catch
            {
                rectXTextBox.BackColor = System.Drawing.Color.LightPink;
            }

            // Восстанавливаем позицию курсора (если поле всё ещё в фокусе)
            if (rectXTextBox.Focused)
            {
                rectXTextBox.SelectionStart = cursorPos;
            }
        }



        /// <summary>
        /// метод для обработки исключений координаты Y текущего прямоугольника и перерисовки прямоугольника при редактировании коорд-ты Y
        /// </summary>
        private void rectYTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectYTextBox.SelectionStart;

            try
            {
                int y = int.Parse(rectYTextBox.Text);
                _currentRectangleInList.Y = y;
                rectYTextBox.BackColor = System.Drawing.Color.White;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }
            catch
            {
                rectYTextBox.BackColor = System.Drawing.Color.LightPink;
            }

            if (rectYTextBox.Focused) { rectYTextBox.SelectionStart = cursorPos; }
        }



        /// <summary>
        /// метод для обработки исключений высоты текущего прямоугольника и перерисовки прямоугольника при редактировании высоты
        /// </summary>
        private void lengthTextBox_TextChanged2(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;
            
            //сохранение курсора
            int cursorPos = rectLengthTextBox.SelectionStart;

            try
            {
                float l = float.Parse(rectLengthTextBox.Text);
                _currentRectangleInList.Length = l;
                rectLengthTextBox.BackColor = System.Drawing.Color.White;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();
            }
        
            catch
            {
                rectLengthTextBox.BackColor = System.Drawing.Color.LightPink;
                
            }

            if (rectLengthTextBox.Focused) { rectLengthTextBox.SelectionStart = cursorPos; }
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
                lengthTextBox.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                lengthTextBox.BackColor = System.Drawing.Color.LightPink;
            }
        }


        /// <summary>
        /// метод для обработки исключений ширины текущего прямоугольника и перерисовки прямоугольника при редактировании высоты
        /// </summary>
        private void widthTextBox_TextChanged2(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectWidthTextBox.SelectionStart;

            try
            {
                float w = float.Parse(rectWidthTextBox.Text);
                _currentRectangleInList.Width = w;
                rectWidthTextBox.BackColor = System.Drawing.Color.White;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }
            catch
            {
                rectWidthTextBox.BackColor = System.Drawing.Color.LightPink;
            }

            if (rectWidthTextBox.Focused) { rectWidthTextBox.SelectionStart = cursorPos; }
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
                widthTextBox.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                widthTextBox.BackColor = System.Drawing.Color.LightPink;
            }
        }

        /// <summary>
        /// сохраняет изменение цвета в свойстве color текущего прямоугольника
        /// </summary>
        private void colorTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentRectangle.color = colorTextBox.Text;
            UpdateCurrentRectangleInListBox();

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
                lastingTextBox.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                lastingTextBox.BackColor = System.Drawing.Color.LightPink;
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
                yearTextBox.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                yearTextBox.BackColor = System.Drawing.Color.LightPink;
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
                ratingTextBox.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                ratingTextBox.BackColor = System.Drawing.Color.LightPink;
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

        /// <summary>
        /// обработчик кнопки добавления прямоугольника
        /// </summary>
        private void addRectangleButton_Click(object sender, EventArgs e)
        {


            MyRectangle newRect = RectangleFactory.Randomize(canvasPanel.Width, canvasPanel.Height);


            _rectanglesList.Add(newRect);
            _currentRectangleInList = newRect;

            // панель для отображения
            Panel panel = new Panel();
            panel.Location = new Point((int)newRect.X, (int)newRect.Y);
            panel.Size = new Size((int)newRect.Width, (int)newRect.Length);
            panel.BackColor = System.Drawing.Color.FromArgb(127, 127, 255, 127); // зелёный полупрозрачный
            panel.BorderStyle = BorderStyle.FixedSingle; // для видимости границ

            // добавляет панель на канву и в список панелей
            canvasPanel.Controls.Add(panel);
            _rectanglePanels.Add(panel);

            rectangles2ListBox.Items.Add(GetRectangleDisplayString(newRect));
            rectangles2ListBox.SelectedIndex = rectangles2ListBox.Items.Count - 1;
            UpdateRectangleInfo(newRect);

            FindCollisions();

        }

        /// <summary>
        /// метод отображения прямоугольника в лист боксе в нужном формате
        /// </summary>
        /// <param name="rect">текущий прямоугольник</param>
        /// <returns></returns>
        private string GetRectangleDisplayString(MyRectangle rect)
        {

            return $"Id:{rect.Id} (X:{rect.X}, Y:{rect.Y}) W:{rect.Width} H:{rect.Length}";
        }

        
        /// <summary>
        /// метод удаляет удаляет выбранный треугольник из списка _rectanglesList и текст бокса
        /// </summary>
        private void removeRectangleButton_Click(object sender, EventArgs e)
        {
            if (rectangles2ListBox.SelectedIndex == -1) return;
            int index = rectangles2ListBox.SelectedIndex;

            // удаление панели с канвы
            Panel panelToRemove = _rectanglePanels[index];
            canvasPanel.Controls.Remove(panelToRemove);
            panelToRemove.Dispose();

            // удаляет прямоугольник из вспомогательных списков и ListBox
            _rectanglePanels.RemoveAt(index);
            _rectanglesList.RemoveAt(index);
            rectangles2ListBox.Items.RemoveAt(index);

            if (_rectanglesList.Count > 0)
            {
                rectangles2ListBox.SelectedIndex = index-1;
            }
            else
            {
                _currentRectangleInList = null;
                ClearRectangleInfo();
                
            }
        }

        /// <summary>
        /// при выборе прямоугольника в списке, все его данные отображаются в соответствующих текстовых полях под ListBox 
        /// </summary>
        private void rectanglesListBox_SelectedIndexChanged2(object sender, EventArgs e)
        {
            int index = rectangles2ListBox.SelectedIndex;
            if (index >= 0 && index < _rectanglesList.Count)
            {
                _currentRectangleInList = _rectanglesList[index];
                UpdateRectangleInfo(_currentRectangleInList);
            }
            else
            {
                _currentRectangleInList = null;
                ClearRectangleInfo();
            }
        }


        /// <summary>
        /// метод обновляет соответствующую строку в лист боксе при изменении данных о прямоугольнике в текстовом поле под лист боксом
        /// </summary>
        private void UpdateCurrentRectangleInListBox()
        {
            int index = rectangles2ListBox.SelectedIndex;
            if (index != -1 && _currentRectangleInList != null)
            {
                rectangles2ListBox.Items[index] = GetRectangleDisplayString(_currentRectangleInList);
            }
        }


        /// <summary>
        /// обработчик пересечений(считывает пересечения и окрашивает прямоугольник в соотв-ий цвет)
        /// </summary>
        private void FindCollisions()
        {
            foreach (Panel p in _rectanglePanels)
            {
                p.BackColor = System.Drawing.Color.FromArgb(127, 127, 255, 127); //салатовый
            }

            for (int i = 0; i < _rectanglesList.Count; i++)
            {
                for (int j = i + 1; j < _rectanglesList.Count; j++)
                {
                    if (CollisionManager.IsCollision(_rectanglesList[i], _rectanglesList[j]))
                    {
                        _rectanglePanels[i].BackColor = System.Drawing.Color.FromArgb(127, 255, 127, 127); // красный
                        _rectanglePanels[j].BackColor = System.Drawing.Color.FromArgb(127, 255, 127, 127);
                    }
                }
            }
        }


        /// <summary>
        /// метод обновляет панель на канве в соответствии с данными прямоугольника
        /// </summary>
        /// <param name="rect">текущий прямоугольник</param>
        private void UpdatePanelForRectangle(MyRectangle rect)
        {
            int idx = _rectanglesList.IndexOf(rect);
            if (idx >= 0 && idx < _rectanglePanels.Count)
            {
                Panel panel = _rectanglePanels[idx];
                panel.Location = new Point((int)rect.X, (int)rect.Y);
                panel.Size = new Size((int)rect.Width, (int)rect.Length);
            }
        }

        /// <summary>
        ///  метод обновляет текстовые поля информацией о выбранном прямоугольнике
        /// </summary>
        /// <param name="rect">выбранный прямоугольник</param>
        private void UpdateRectangleInfo(MyRectangle rect)
        {
            if (rect == null)
            {
                ClearRectangleInfo();
                return;
            }
            rectXTextBox.Text = rect.X.ToString();
            rectYTextBox.Text = rect.Y.ToString();
            rectWidthTextBox.Text = rect.Width.ToString();
            rectLengthTextBox.Text = rect.Length.ToString();
            rectIdTextBox.Text = rect.Id.ToString();
            

        }

        /// <summary>
        /// метод очищает текстовые поля
        /// </summary>
        private void ClearRectangleInfo()
        {
            rectXTextBox.Text = "";
            rectYTextBox.Text = "";
            rectWidthTextBox.Text = "";
            rectLengthTextBox.Text = "";
            rectIdTextBox.Text = "";
            

        }

    }
}
