using System;
using System.Drawing;
using System.Windows.Forms;
using MinesweeperCoursework.Models;

namespace MinesweeperCoursework
{
    public partial class BossRushForm : Form
    {
        private BossRushState state;

        public BossRushForm()
        {
            InitializeComponent();
            this.Text = "Босс-раш";
            this.BackColor = Color.FromArgb(160, 160, 160);
            this.WindowState = FormWindowState.Maximized;
            state = new BossRushState();
            // Логика НЕ в конструкторе, а в Load — иначе форма умрёт до ShowDialog
            this.Load += BossRushForm_Load;
        }

        private void BossRushForm_Load(object sender, EventArgs e)
        {
            bool finished = false;
            while (!finished)
            {
                DifficultyLevel level = state.GetCurrentLevel();
                using (GameForm game = new GameForm(level, state))
                {
                    DialogResult result = game.ShowDialog(this);
                    if (result == DialogResult.OK)
                    {
                        if (state.HasNextLevel())
                        {
                            state.AdvanceToNextLevel();
                            MessageBox.Show(
                                "Уровень " + (state.CurrentLevelIndex) + " пройден!\n" +
                                "Общее время: " + state.TotalSeconds + " сек.\n" +
                                "Накопленные очки: " + state.TotalScore + "\n\n" +
                                "Готовьтесь к следующему уровню!",
                                "Продолжение босс-раша",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                                "БОСС-РАШ ПРОЙДЕН!\n\n" +
                                "Общее время: " + state.TotalSeconds + " сек.\n" +
                                "Итоговые очки: " + state.TotalScore,
                                "Победа!",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            finished = true;
                        }
                    }
                    else
                    {
                        // Поражение или выход игрока
                        finished = true;
                    }
                }
            }
            this.Close();
        }
    }
}