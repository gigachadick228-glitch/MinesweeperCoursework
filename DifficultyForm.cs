using MinesweeperCoursework.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MinesweeperCoursework
{
    public partial class DifficultyForm : Form
    {
        // Переменная для хранения выбранной сложности
        // Она будет доступна извне после закрытия формы
        public DifficultyLevel SelectedLevel { get; private set; }

        public DifficultyForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.LightGray;
        }

        // Этот метод вызывается, когда форма полностью загрузилась
        private void DifficultyForm_Load(object sender, EventArgs e)
        {
            CenterAllControls();
        }

        // При изменении размера окна — пересчитываем позиции
        private void DifficultyForm_Resize(object sender, EventArgs e)
        {
            CenterAllControls();
        }

        // Метод центрирования всех элементов
        private void CenterAllControls()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int buttonWidth = 350;
            int buttonHeight = 60;
            int centerX = (formWidth - buttonWidth) / 2;

            // Заголовок
            lblTitle.Location = new Point((formWidth - 400) / 2, 80);
            lblTitle.Size = new Size(400, 50);
            lblTitle.Font = new Font("Arial", 28, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Кнопки сложностей — располагаем по центру экрана
            int totalButtonsHeight = 3 * buttonHeight + 2 * 20;
            int startY = (formHeight - totalButtonsHeight) / 2;

            btnNovice.Location = new Point(centerX, startY);
            btnNovice.Size = new Size(buttonWidth, buttonHeight);
            btnNovice.Font = new Font("Arial", 16, FontStyle.Bold);

            btnAmateur.Location = new Point(centerX, startY + buttonHeight + 20);
            btnAmateur.Size = new Size(buttonWidth, buttonHeight);
            btnAmateur.Font = new Font("Arial", 16, FontStyle.Bold);

            btnExpert.Location = new Point(centerX, startY + 2 * (buttonHeight + 20));
            btnExpert.Size = new Size(buttonWidth, buttonHeight);
            btnExpert.Font = new Font("Arial", 16, FontStyle.Bold);

            // Кнопка "Назад" — внизу по центру
            btnBack.Location = new Point((formWidth - 200) / 2, formHeight - 100);
            btnBack.Size = new Size(200, 50);
            btnBack.Font = new Font("Arial", 14, FontStyle.Bold);
        }

        // Клик по "Новичок"
        private void btnNovice_Click(object sender, EventArgs e)
        {
            SelectedLevel = DifficultyLevel.Novice;
            this.DialogResult = DialogResult.OK; // Говорим: "выбор сделан"
            this.Close(); // Закрываем форму
        }

        // Клик по "Любитель"
        private void btnAmateur_Click(object sender, EventArgs e)
        {
            SelectedLevel = DifficultyLevel.Amateur;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Клик по "Эксперт"
        private void btnExpert_Click(object sender, EventArgs e)
        {
            SelectedLevel = DifficultyLevel.Expert;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Клик по "Назад"
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Говорим: "отмена"
            this.Close();
        }
    }
}