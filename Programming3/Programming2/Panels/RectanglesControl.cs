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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MyRectangle = Programming2.Model.Rectangle;

namespace Programming2.Panels
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с прямоугольниками (вкладка Classes).
    /// </summary>
    public partial class RectanglesControl : UserControl
    {

        /// <summary>
        /// Массиы прямоугольников.
        /// </summary>
        private MyRectangle[] _rectangles;

        /// <summary>
        /// Текущий выбранный прямоугольник.
        /// </summary>
        private MyRectangle _currentRectangle;


        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="RectanglesControl"/>
        /// </summary>
        public RectanglesControl()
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
        }


        /// <summary>
        /// Обработчик лист бокса прямоугольников.
        /// </summary>
        private void rectanglesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = rectanglesListBox.SelectedIndex;
            if (index >= 0 && index < _rectangles.Length)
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
        /// Метод для обработки исключений длины текущего прямоугольника.
        /// </summary>
        private void lengthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(lengthTextBox.Text);
                _currentRectangle.Length = value;
                lengthTextBox.BackColor = AppColors.ValidOk;
            }
            catch
            {
                lengthTextBox.BackColor = AppColors.ValidError;
            }
        }



        /// <summary>
        /// Метод для обработки исключений ширины текущего прямоугольника.
        /// </summary>
        private void widthTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                float value = float.Parse(widthTextBox.Text);
                _currentRectangle.Width = value;
                widthTextBox.BackColor = AppColors.ValidOk;
            }
            catch
            {
                widthTextBox.BackColor = AppColors.ValidError;
            }
        }

        /// <summary>
        /// Сохраняет изменение цвета в свойстве color текущего прямоугольника.
        /// </summary>
        private void colorTextBox_TextChanged(object sender, EventArgs e)
        {
            _currentRectangle.color = colorTextBox.Text;


        }

        /// <summary>
        /// Метод для нахождения индекса прямоугольника с наибольшей шириной.
        /// </summary>
        /// <param name="_rectangles">Непустой массив прямоугольников.</param>
        /// <returns>Индекс первого прямоугольника с максимальной шириной.</returns>
        private int FindRectangleWithMaxWidth(MyRectangle[] _rectangles)
        {
            int maxIndex = 0;
            float maxWidth = _rectangles[0].Width;

            for (int i = 1; i < _rectangles.Length; i++)
            {
                if (_rectangles[i].Width > maxWidth)
                {
                    maxWidth = _rectangles[i].Width;
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

        /// <summary>
        /// Обработчик кнопки для установки выбора на прямоугольник с нужным индексом.
        /// </summary>
        private void findButton_Click(object sender, EventArgs e)
        {
            int index = FindRectangleWithMaxWidth(_rectangles);
            rectanglesListBox.SelectedIndex = index;

        }


    }
}
