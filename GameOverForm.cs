using System.Drawing;
using System.Windows.Forms;

namespace MinesweeperCoursework
{
    public class GameOverForm : Form
    {
        public GameOverForm()
        {
            Text = "Вы 200";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            KeyPreview = true;
            ShowInTaskbar = false;

            var mainText = new Label();
            mainText.Dock = DockStyle.Fill;
            mainText.Text = "Вы 200";
            mainText.ForeColor = Color.Black;
            mainText.BackColor = Color.White;
            mainText.Font = new Font("Arial", 64, FontStyle.Bold);
            mainText.TextAlign = ContentAlignment.BottomCenter;

            var instruction = new Label();
            instruction.Dock = DockStyle.Bottom;
            instruction.Height = 100;
            instruction.Text = "Нажмите любую кнопку для выхода в меню";
            instruction.ForeColor = Color.Black;
            instruction.BackColor = Color.White;
            instruction.Font = new Font("Arial", 17, FontStyle.Regular);
            instruction.TextAlign = ContentAlignment.TopCenter;

            Controls.Add(mainText);
            Controls.Add(instruction);

            KeyDown += (sender, e) => Close();
            MouseDown += (sender, e) => Close();
            mainText.Click += (sender, e) => Close();
            instruction.Click += (sender, e) => Close();
        }
    }
}
