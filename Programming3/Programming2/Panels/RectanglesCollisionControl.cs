using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyRectangle = Programming2.Model.Rectangle;
using Programming2.Model;
using Programming2.Model.Enums;
using Programming2.Model.Geometry;

namespace Programming2.Panels
{
    /// <summary>
    /// Предоставляет пользовательский интерфейс для работы с прямоугольниками на канве: добавление, удаление, редактирование, проверка пересечений.
    /// </summary>
    public partial class RectanglesCollisionControl : UserControl
    {

        /// <summary>
        /// Список всех прямоугольников.
        /// </summary>
        private List<Model.Rectangle> _rectanglesList = new List<Model.Rectangle>();

        /// <summary>
        /// Текущий выбранный прямоугольник.
        /// </summary>
        private Model.Rectangle _currentRectangleInList;

        /// <summary>
        /// Список, который хранит ссылки на все панели, отображающие прямоугольники на канве.
        /// </summary>
        private List<Panel> _rectanglePanels = new List<Panel>();

        /// <summary>
        /// Создаёт экземпляр элемента управления <see cref="RectanglesCollisionControl"/>.
        /// </summary>
        public RectanglesCollisionControl()
        {
            InitializeComponent();
        }


        /// <summary>
        /// Метод для обработки исключений координаты X текущего прямоугольника и перерисовки прямоугольника при редактировании коорд-ты X.
        /// </summary>
        private void rectXTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectXTextBox.SelectionStart;

            try
            {
                int x = int.Parse(rectXTextBox.Text);
                _currentRectangleInList.X = x;
                rectXTextBox.BackColor = AppColors.ValidOk;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }

            catch
            {
                rectXTextBox.BackColor = AppColors.ValidError;
            }

            // Восстанавливаем позицию курсора (если поле всё ещё в фокусе)
            if (rectXTextBox.Focused)
            {
                rectXTextBox.SelectionStart = cursorPos;
            }
        }



        /// <summary>
        /// Метод для обработки исключений координаты Y текущего прямоугольника и перерисовки прямоугольника при редактировании коорд-ты Y.
        /// </summary>
        private void rectYTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectYTextBox.SelectionStart;

            try
            {
                int y = int.Parse(rectYTextBox.Text);
                _currentRectangleInList.Y = y;
                rectYTextBox.BackColor = AppColors.ValidOk;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }
            catch
            {
                rectYTextBox.BackColor = AppColors.ValidError;
            }

            if (rectYTextBox.Focused) { rectYTextBox.SelectionStart = cursorPos; }
        }



        /// <summary>
        /// Метод для обработки исключений высоты текущего прямоугольника и перерисовки прямоугольника при редактировании высоты.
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
                rectLengthTextBox.BackColor = AppColors.ValidOk;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();
            }

            catch
            {
                rectLengthTextBox.BackColor = AppColors.ValidError;

            }

            if (rectLengthTextBox.Focused) { rectLengthTextBox.SelectionStart = cursorPos; }
        }


        /// <summary>
        /// Метод для обработки исключений ширины текущего прямоугольника и перерисовки прямоугольника при редактировании высоты.
        /// </summary>
        private void widthTextBox_TextChanged2(object sender, EventArgs e)
        {
            if (_currentRectangleInList == null) return;

            int cursorPos = rectWidthTextBox.SelectionStart;

            try
            {
                float w = float.Parse(rectWidthTextBox.Text);
                _currentRectangleInList.Width = w;
                rectWidthTextBox.BackColor = AppColors.ValidOk;
                UpdatePanelForRectangle(_currentRectangleInList);
                UpdateCurrentRectangleInListBox();
                FindCollisions();

            }
            catch
            {
                rectWidthTextBox.BackColor = AppColors.ValidError;
            }

            if (rectWidthTextBox.Focused) { rectWidthTextBox.SelectionStart = cursorPos; }
        }

        /// <summary>
        /// Обработчик кнопки добавления прямоугольника.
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
        /// Метод отображения прямоугольника в лист боксе в нужном формате.
        /// </summary>
        /// <param name="rect">текущий прямоугольник</param>
        /// <returns></returns>
        private string GetRectangleDisplayString(MyRectangle rect)
        {

            return $"Id:{rect.Id} (X:{rect.X}, Y:{rect.Y}) W:{rect.Width} H:{rect.Length}";
        }


        /// <summary>
        /// Метод удаляет удаляет выбранный треугольник из списка _rectanglesList и текст бокса.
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
                rectangles2ListBox.SelectedIndex = index - 1;
            }
            else
            {
                _currentRectangleInList = null;
                ClearRectangleInfo();

            }
        }

        /// <summary>
        /// При выборе прямоугольника в списке, все его данные отображаются в соответствующих текстовых полях под ListBox.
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
        /// Метод обновляет соответствующую строку в лист боксе при изменении данных о прямоугольнике в текстовом поле под лист боксом.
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
        /// Обработчик пересечений(считывает пересечения и окрашивает прямоугольник в соотв-ий цвет).
        /// </summary>
        private void FindCollisions()
        {
            foreach (Panel p in _rectanglePanels)
            {
                p.BackColor = AppColors.CollisionGreen; //салатовый
            }

            for (int i = 0; i < _rectanglesList.Count; i++)
            {
                for (int j = i + 1; j < _rectanglesList.Count; j++)
                {
                    if (CollisionManager.IsCollision(_rectanglesList[i], _rectanglesList[j]))
                    {
                        _rectanglePanels[i].BackColor = AppColors.CollisionRed; // красный
                        _rectanglePanels[j].BackColor = AppColors.CollisionRed;
                    }
                }
            }
        }


        /// <summary>
        /// Метод обновляет панель на канве в соответствии с данными прямоугольника.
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
        ///  Метод обновляет текстовые поля информацией о выбранном прямоугольнике.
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
        /// Метод очищает текстовые поля.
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
