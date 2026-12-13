using System;
using System.Drawing;
using System.Windows.Forms;

namespace MinesweeperCoursework
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Text = "Об авторе";
            this.BackColor = Color.FromArgb(192, 192, 192);
            this.ClientSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "САПЁР";
            lblTitle.Font = new Font("Arial", 28, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(180, 20);
            this.Controls.Add(lblTitle);

            // Подзаголовок
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Курсовая работа";
            lblSubtitle.Font = new Font("Arial", 16, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.DarkGray;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(160, 60);
            this.Controls.Add(lblSubtitle);

            // Разделитель
            Label lblLine = new Label();
            lblLine.Text = "—————————————————————";
            lblLine.Font = new Font("Arial", 12);
            lblLine.ForeColor = Color.Gray;
            lblLine.AutoSize = true;
            lblLine.Location = new Point(100, 100);
            this.Controls.Add(lblLine);

            // Информация об авторе
            Label lblAuthor = new Label();
            lblAuthor.Text = "Выполнил: Ковязин Иван Евгеньевич";
            lblAuthor.Font = new Font("Arial", 14, FontStyle.Bold);
            lblAuthor.ForeColor = Color.Black;
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(80, 130);
            this.Controls.Add(lblAuthor);

            Label lblGroup = new Label();
            lblGroup.Text = "Группа: И353Б";
            lblGroup.Font = new Font("Arial", 12);
            lblGroup.ForeColor = Color.Black;
            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(180, 160);
            this.Controls.Add(lblGroup);

            // Описание
            Label lblDesc = new Label();
            lblDesc.Text = "Игра \"Сапёр\" с\nрежимом босс-раша, способностями\nи таблицей рекордов.";
            lblDesc.Font = new Font("Arial", 11);
            lblDesc.ForeColor = Color.DimGray;
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(120, 200);
            lblDesc.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblDesc);

            // Год
            Label lblYear = new Label();
            lblYear.Text = "2026 г.";
            lblYear.Font = new Font("Arial", 10);
            lblYear.ForeColor = Color.Gray;
            lblYear.AutoSize = true;
            lblYear.Location = new Point(230, 280);
            this.Controls.Add(lblYear);

            // Кнопка "Закрыть"
            Button btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Size = new Size(150, 40);
            btnClose.Location = new Point(175, 320);
            btnClose.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClose.BackColor = Color.LightGreen;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }
    }
}