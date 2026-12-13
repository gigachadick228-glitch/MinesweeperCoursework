using MinesweeperCoursework.Models;
using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;
using System.IO;

namespace MinesweeperCoursework
{
    public partial class Form1 : Form
    {
        private CheckBox chkMuteMusic;
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.LightGray;
            btnExit.Click += btnExit_Click;

            // Переключатель отключения фоновой музыки.
            chkMuteMusic = new CheckBox();
            chkMuteMusic.Text = "Убрать музыку";
            chkMuteMusic.AutoSize = false;
            chkMuteMusic.Size = new Size(190, 36);
            chkMuteMusic.Font = new Font("Arial", 13, FontStyle.Bold);
            chkMuteMusic.ForeColor = Color.White;
            chkMuteMusic.BackColor = Color.Transparent;
            chkMuteMusic.TextAlign = ContentAlignment.MiddleLeft;
            chkMuteMusic.Checked = !AudioManager.IsMusicEnabled;
            chkMuteMusic.CheckedChanged += chkMuteMusic_CheckedChanged;
            this.Controls.Add(chkMuteMusic);
            chkMuteMusic.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterAllControls();
            AudioManager.PlayMenuMusic();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterAllControls();
        }

        private void CenterAllControls()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            // Размер кнопок
            int buttonWidth = 300;
            int buttonHeight = 60;
            int centerX = (formWidth - buttonWidth) / 2;

            // Заголовок и кнопки размещаются единым блоком по центру окна.
            int labelWidth = 400;
            int labelHeight = 80;
            int labelCenterX = (formWidth - labelWidth) / 2;

            // Кнопки
            int buttonSpacing = 20;
            int titleToButtonsSpacing = 20;
            int totalButtonsHeight = 5 * buttonHeight + 4 * buttonSpacing;
            int totalContentHeight = labelHeight + titleToButtonsSpacing + totalButtonsHeight;
            int contentTop = Math.Max(10, (formHeight - totalContentHeight) / 2);
            int labelTop = contentTop;
            int startY = labelTop + labelHeight + titleToButtonsSpacing;

            САПЁР.Location = new Point(labelCenterX, labelTop);
            САПЁР.Size = new Size(labelWidth, labelHeight);
            САПЁР.Font = new Font("Arial", 36, FontStyle.Bold);
            САПЁР.TextAlign = ContentAlignment.MiddleCenter;

            btnPlay.Location = new Point(centerX, startY);
            btnPlay.Size = new Size(buttonWidth, buttonHeight);
            btnPlay.Font = new Font("Arial", 18, FontStyle.Bold);

            btnBossRush.Location = new Point(centerX, startY + buttonHeight + buttonSpacing);
            btnBossRush.Size = new Size(buttonWidth, buttonHeight);
            btnBossRush.Font = new Font("Arial", 18, FontStyle.Bold);

            btnRecords.Location = new Point(centerX, startY + 2 * (buttonHeight + buttonSpacing));
            btnRecords.Size = new Size(buttonWidth, buttonHeight);
            btnRecords.Font = new Font("Arial", 18, FontStyle.Bold);

            btnAbout.Location = new Point(centerX, startY + 3 * (buttonHeight + buttonSpacing));
            btnAbout.Size = new Size(buttonWidth, buttonHeight);
            btnAbout.Font = new Font("Arial", 18, FontStyle.Bold);

            btnExit.Location = new Point(centerX, startY + 4 * (buttonHeight + buttonSpacing));
            btnExit.Size = new Size(buttonWidth, buttonHeight);
            btnExit.Font = new Font("Arial", 18, FontStyle.Bold);

            btnPlay.TextAlign = ContentAlignment.MiddleCenter;
            btnBossRush.TextAlign = ContentAlignment.MiddleCenter;
            btnRecords.TextAlign = ContentAlignment.MiddleCenter;
            btnAbout.TextAlign = ContentAlignment.MiddleCenter;
            btnExit.TextAlign = ContentAlignment.MiddleCenter;
            btnAbout.Padding = new Padding(0);

            // Переключатель музыки — в правом верхнем углу.
            if (chkMuteMusic != null)
            {
                chkMuteMusic.Location = new Point(Math.Max(10, formWidth - 215), 25);
                chkMuteMusic.BringToFront();
            }
        }

        private void chkMuteMusic_CheckedChanged(object sender, EventArgs e)
        {
            AudioManager.SetMusicEnabled(!chkMuteMusic.Checked);
        }

        // Кнопка "Играть"
        private void btnPlay_Click(object sender, EventArgs e)
        {
            using (DifficultyForm difficultyForm = new DifficultyForm())
            {
                if (difficultyForm.ShowDialog(this) == DialogResult.OK)
                {
                    GameForm gameForm = new GameForm(difficultyForm.SelectedLevel);
                    gameForm.FormClosed += (s, args) =>
                    {
                        this.Show();

                        // Возвращаем музыку меню, если она не отключена пользователем.
                        AudioManager.PlayMenuMusic();
                    };
                    this.Hide();
                    gameForm.Show();
                }
                else
                {
                    // Игрок вернулся из выбора сложности в меню.
                }
            }
        }

        // Кнопка "Босс-раш"
        private void btnBossRush_Click(object sender, EventArgs e)
        {
            using (BossRushForm bossForm = new BossRushForm())
            {
                bossForm.ShowDialog(this);
            }
        }

        // Кнопка "Рекорды"
        private void btnRecords_Click(object sender, EventArgs e)
        {
            using (RecordsForm recordsForm = new RecordsForm())
            {
                recordsForm.ShowDialog(this);
            }
        }

        // Кнопка "Об авторе"
        // Кнопка "Об авторе"
        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog(this);
            }
        }

        // Кнопка "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            AudioManager.StopAll();
            Application.Exit();
        }
    }
}