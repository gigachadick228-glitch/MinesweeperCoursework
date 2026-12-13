using System;
using System.Drawing;
using System.Windows.Forms;
using MinesweeperCoursework.Models;

namespace MinesweeperCoursework
{
    public partial class RecordsForm : Form
    {
        private DataGridView dgvRecords;
        private Button btnBack;
        private Button btnClear;
        private Label lblTitle;

        public RecordsForm()
        {
            // InitializeComponent(); ← ЭТУ СТРОКУ УДАЛИТЬ
            BuildInterface();
            LoadRecords();
        }

        private void BuildInterface()
        {
            this.Text = "Таблица рекордов";
            this.BackColor = Color.FromArgb(192, 192, 192);
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "ТАБЛИЦА РЕКОРДОВ";
            lblTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(10, 20);
            this.Controls.Add(lblTitle);

            // Таблица
            dgvRecords = new DataGridView();
            dgvRecords.Location = new Point(10, 80);
            dgvRecords.Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 180);
            dgvRecords.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvRecords.BackgroundColor = Color.White;
            dgvRecords.ReadOnly = true;
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.MultiSelect = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecords.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkBlue;
            dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecords.EnableHeadersVisualStyles = false;

            dgvRecords.DefaultCellStyle.Font = new Font("Arial", 11);
            dgvRecords.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
            dgvRecords.DefaultCellStyle.SelectionBackColor = Color.DarkBlue;
            dgvRecords.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(dgvRecords);

            // Кнопка "Очистить"
            btnClear = new Button();
            btnClear.Text = "Очистить рекорды";
            btnClear.Size = new Size(200, 50);
            btnClear.Location = new Point(10, this.ClientSize.Height - 70);
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClear.BackColor = Color.LightCoral;
            btnClear.Click += btnClear_Click;
            this.Controls.Add(btnClear);

            // Кнопка "Назад"
            btnBack = new Button();
            btnBack.Text = "Назад";
            btnBack.Size = new Size(200, 50);
            btnBack.Location = new Point(this.ClientSize.Width - 210, this.ClientSize.Height - 70);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Arial", 11, FontStyle.Bold);
            btnBack.BackColor = Color.LightGreen;
            btnBack.Click += btnBack_Click;
            this.Controls.Add(btnBack);

            this.Resize += (s, e) =>
            {
                btnBack.Location = new Point(this.ClientSize.Width - 210, this.ClientSize.Height - 70);
                btnClear.Location = new Point(10, this.ClientSize.Height - 70);
            };
        }

        private void LoadRecords()
        {
            dgvRecords.Columns.Clear();

            dgvRecords.Columns.Add("Place", "Место");
            dgvRecords.Columns.Add("Name", "Имя");
            dgvRecords.Columns.Add("Score", "Очки");
            dgvRecords.Columns.Add("Time", "Время");
            dgvRecords.Columns.Add("Difficulty", "Сложность");
            dgvRecords.Columns.Add("Mode", "Режим");
            dgvRecords.Columns.Add("Date", "Дата");

            dgvRecords.Columns["Place"].FillWeight = 10;
            dgvRecords.Columns["Name"].FillWeight = 25;
            dgvRecords.Columns["Score"].FillWeight = 15;
            dgvRecords.Columns["Time"].FillWeight = 15;
            dgvRecords.Columns["Difficulty"].FillWeight = 20;
            dgvRecords.Columns["Mode"].FillWeight = 15;
            dgvRecords.Columns["Date"].FillWeight = 15;

            var records = ScoreManager.GetTopRecords();

            if (records.Count == 0)
            {
                dgvRecords.Rows.Add("—", "Нет рекордов", "—", "—", "—", "—", "—");
                dgvRecords.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
                dgvRecords.Rows[0].DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Italic);
            }
            else
            {
                for (int i = 0; i < records.Count; i++)
                {
                    var record = records[i];
                    dgvRecords.Rows.Add(
                        (i + 1).ToString(),
                        record.PlayerName,
                        record.Score.ToString(),
                        record.FormattedTime,
                        record.Difficulty,
                        record.GameMode,
                        record.FormattedDate
                    );

                    if (i == 0)
                        dgvRecords.Rows[i].DefaultCellStyle.ForeColor = Color.Gold;
                    else if (i == 1)
                        dgvRecords.Rows[i].DefaultCellStyle.ForeColor = Color.Silver;
                    else if (i == 2)
                        dgvRecords.Rows[i].DefaultCellStyle.ForeColor = Color.Brown;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить все рекорды?\nЭто действие нельзя отменить.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                ScoreManager.ClearRecords();
                LoadRecords();
                MessageBox.Show("Все рекорды удалены.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}