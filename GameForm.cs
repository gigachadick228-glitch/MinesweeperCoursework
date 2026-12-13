using MinesweeperCoursework.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using WMPLib;
using System.Windows.Forms;
namespace MinesweeperCoursework
{
    public partial class GameForm : Form
    {
        // Поля логики
        private Difficulty difficulty;
        private MemoryStream explosionGifStream;
        private DifficultyLevel currentLevel;
        private Cell[,] cells;
        private PictureBox[,] cellControls;
        private int minesLeft;
        private int elapsedSeconds;
        private bool firstClickDone;
        private bool gameOver;
        private const int CELL_SIZE = 32;
        private Random rng = new Random();
        // Режим босс-раша (null = обычная игра)
        private BossRushState bossState;
        // Заряды абилки
        private int hailCharges = 1;
        private int explosionCharges = 1;
        private int sapperCharges = 3;

        // Элементы интерфейса (всё в одном topPanel)
        private Panel topPanel;
        private Panel scrollPanel;
        private TableLayoutPanel gridPanel;
        private Label lblMines;
        private Label lblTimer;
        private Button btnNewGame;
        private Button btnExit;
        private Button btnHail;
        private Button btnExplosion;
        private Button btnSapper;
        private Timer gameTimer;

        private sealed class WmpVideoHost : AxHost
        {
            public WmpVideoHost()
                : base("6BF52A52-394A-11D3-B153-00C04F79FAA6")
            {
            }

            public WMPLib.IWMPPlayer4 Player
            {
                get
                {
                    return (WMPLib.IWMPPlayer4)GetOcx();
                }
            }
        }

        public GameForm(DifficultyLevel level)
        {
            InitializeComponent();
            currentLevel = level;
            difficulty = Difficulty.Get(level);
            BuildAllInterface();
            StartNewGame();
        }
        // Конструктор для режима босс-раша
        public GameForm(DifficultyLevel level, BossRushState state)
        {
            InitializeComponent();
            currentLevel = level;
            difficulty = Difficulty.Get(level);
            bossState = state;
            BuildAllInterface();
            StartNewGame();
        }
        private void BuildAllInterface()
        {
            // Настройки формы
            if (bossState != null)
                this.Text = "Сапёр - Босс-раш (" + (bossState.CurrentLevelIndex + 1) + "/" + bossState.TotalLevels + ")";
            else
                this.Text = "Сапёр - " + difficulty.Name;
            this.BackColor = Color.FromArgb(192, 192, 192);
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;

            // Единая верхняя панель (всё в одну линию)
            topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.BackColor = Color.FromArgb(160, 160, 160);
            this.Controls.Add(topPanel);

            // Счётчик мин (слева)
            lblMines = new Label();
            lblMines.AutoSize = false;
            lblMines.Size = new Size(120, 40);
            lblMines.Location = new Point(10, 10);
            lblMines.Font = new Font("Consolas", 18, FontStyle.Bold);
            lblMines.ForeColor = Color.Red;
            lblMines.BackColor = Color.Black;
            lblMines.TextAlign = ContentAlignment.MiddleCenter;
            lblMines.Text = "000";
            topPanel.Controls.Add(lblMines);

            // Кнопка новой игры
            btnNewGame = new Button();
            btnNewGame.Size = new Size(120, 40);
            btnNewGame.Location = new Point(140, 10);
            btnNewGame.Font = new Font("Arial", 10, FontStyle.Bold);
            btnNewGame.Text = "Новая игра";
            btnNewGame.Click += btnNewGame_Click;
            topPanel.Controls.Add(btnNewGame);

            // Кнопка выхода в меню
            btnExit = new Button();
            btnExit.Size = new Size(120, 40);
            btnExit.Location = new Point(270, 10);
            btnExit.Font = new Font("Arial", 10, FontStyle.Bold);
            btnExit.Text = "Выход";
            btnExit.Click += btnExit_Click;
            topPanel.Controls.Add(btnExit);

            // Абилки (после кнопки выхода)
            btnHail = new Button();
            btnHail.Size = new Size(100, 40);
            btnHail.Location = new Point(400, 10);
            btnHail.Font = new Font("Arial", 9, FontStyle.Bold);
            btnHail.Text = "Град (1)";
            btnHail.BackColor = Color.LightBlue;
            btnHail.Click += btnHail_Click;
            topPanel.Controls.Add(btnHail);

            btnExplosion = new Button();
            btnExplosion.Size = new Size(100, 40);
            btnExplosion.Location = new Point(510, 10);
            btnExplosion.Font = new Font("Arial", 9, FontStyle.Bold);
            btnExplosion.Text = "Взрыв (1)";
            btnExplosion.BackColor = Color.LightCoral;
            btnExplosion.Click += btnExplosion_Click;
            topPanel.Controls.Add(btnExplosion);

            btnSapper = new Button();
            btnSapper.Size = new Size(100, 40);
            btnSapper.Location = new Point(620, 10);
            btnSapper.Font = new Font("Arial", 9, FontStyle.Bold);
            btnSapper.Text = "Сапёр (3)";
            btnSapper.BackColor = Color.LightGreen;
            btnSapper.Click += btnSapper_Click;
            topPanel.Controls.Add(btnSapper);

            // Таймер (справа)
            lblTimer = new Label();
            lblTimer.AutoSize = false;
            lblTimer.Size = new Size(120, 40);
            lblTimer.Location = new Point(730, 10);
            lblTimer.Font = new Font("Consolas", 18, FontStyle.Bold);
            lblTimer.ForeColor = Color.Red;
            lblTimer.BackColor = Color.Black;
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            lblTimer.Text = "000";
            topPanel.Controls.Add(lblTimer);

            // Панель прокрутки для поля
            scrollPanel = new Panel();
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.FromArgb(192, 192, 192);
            scrollPanel.Resize += (s, e) => CenterGridInScrollPanel();
            this.Controls.Add(scrollPanel);

            // Игровое поле
            gridPanel = new TableLayoutPanel();
            gridPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.None; // ← None, рамка уже в спрайте
            gridPanel.BackColor = Color.FromArgb(192, 192, 192);
            gridPanel.AutoSize = false; // ← явно false
            scrollPanel.Controls.Add(gridPanel);

            // Таймер
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += gameTimer_Tick;
            // Пересчитать центрирование после полного разворачивания окна
            this.Shown += (s, e) => CenterGridInScrollPanel();
        }

        private void StartNewGame()
        {
            firstClickDone = false;
            gameOver = false;
            elapsedSeconds = 0;
            minesLeft = difficulty.MinesCount;
            gameTimer.Stop();
            if (bossState != null)
            {
                // Босс-раш: берём заряды из общего состояния
                hailCharges = bossState.HailCharges;
                explosionCharges = bossState.ExplosionCharges;
                sapperCharges = bossState.SapperCharges;
                elapsedSeconds = bossState.TotalSeconds;
            }
            else
            {
                // Обычная игра: сбрасываем
                hailCharges = 1;
                explosionCharges = 1;
                sapperCharges = 3;
                elapsedSeconds = 0;
            }
            UpdateAbilitiesUI();

            btnNewGame.Text = "Новая игра";
            UpdateCounters();

            cells = new Cell[difficulty.Width, difficulty.Height];
            for (int x = 0; x < difficulty.Width; x++)
                for (int y = 0; y < difficulty.Height; y++)
                    cells[x, y] = new Cell(x, y);

            BuildGrid();
        }

        private void BuildGrid()
        {
            gridPanel.Controls.Clear();
            gridPanel.ColumnStyles.Clear();
            gridPanel.RowStyles.Clear();
            gridPanel.ColumnCount = difficulty.Width;
            gridPanel.RowCount = difficulty.Height;

            for (int i = 0; i < difficulty.Width; i++)
                gridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, CELL_SIZE));
            for (int i = 0; i < difficulty.Height; i++)
                gridPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, CELL_SIZE));

            cellControls = new PictureBox[difficulty.Width, difficulty.Height];
            for (int x = 0; x < difficulty.Width; x++)
            {
                for (int y = 0; y < difficulty.Height; y++)
                {
                    PictureBox pb = new PictureBox();
                    pb.Size = new Size(CELL_SIZE, CELL_SIZE);
                    pb.Margin = new Padding(0); // ← обнуляем отступ, иначе поле разъедется
                    pb.SizeMode = PictureBoxSizeMode.StretchImage;
                    pb.Image = Properties.Resources.ClosedCell;
                    pb.Cursor = Cursors.Hand;
                    pb.BackColor = Color.Transparent;

                    int cx = x, cy = y;
                    pb.MouseClick += (s, e) => Cell_MouseClick(cx, cy, e);

                    cellControls[x, y] = pb;
                    gridPanel.Controls.Add(pb, x, y);
                }
            }

            // Точный размер без границ и отступов
            gridPanel.Size = new Size(difficulty.Width * CELL_SIZE, difficulty.Height * CELL_SIZE);
            CenterGridInScrollPanel();
        }

        // Центрируем поле после создания
        private void CenterGridInScrollPanel()
        {
            if (gridPanel == null || scrollPanel == null) return;

            int x = Math.Max(0, (scrollPanel.ClientSize.Width - gridPanel.Width) / 2);
            int y = Math.Max(0, (scrollPanel.ClientSize.Height - gridPanel.Height) / 2);
            gridPanel.Location = new Point(x, y);
        }

        private void Cell_MouseClick(int x, int y, MouseEventArgs e)
        {
            if (gameOver) return;

            if (e.Button == MouseButtons.Left)
                Cell_Click(x, y);
            else if (e.Button == MouseButtons.Right)
                ToggleFlag(x, y);
        }

        private void Cell_Click(int x, int y)
        {
            if (gameOver) return;
            Cell cell = cells[x, y];

            if (cell.State == CellState.Open && cell.NeighborMines > 0)
            {
                ChordClick(x, y);
                return;
            }

            if (cell.State != CellState.Closed) return;

            if (!firstClickDone)
            {
                GenerateMines(x, y);
                firstClickDone = true;
                gameTimer.Start();
            }

            if (cell.HasMine)
            {
                LoseGame();
                return;
            }

            OpenCell(x, y);
            UpdateCellVisual(x, y);
            CheckWin();
        }

        private void ChordClick(int x, int y)
        {
            Cell cell = cells[x, y];
            if (cell.State != CellState.Open) return;

            int flagCount = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx, ny = y + dy;
                    if (nx >= 0 && nx < difficulty.Width && ny >= 0 && ny < difficulty.Height)
                    {
                        if (cells[nx, ny].State == CellState.Flagged)
                            flagCount++;
                    }
                }
            }

            if (flagCount == cell.NeighborMines)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = x + dx, ny = y + dy;
                        if (nx >= 0 && nx < difficulty.Width && ny >= 0 && ny < difficulty.Height)
                        {
                            Cell neighbor = cells[nx, ny];
                            if (neighbor.State == CellState.Closed)
                            {
                                if (neighbor.HasMine)
                                {
                                    LoseGame();
                                    return;
                                }
                                OpenCell(nx, ny);
                                UpdateCellVisual(nx, ny);
                            }
                        }
                    }
                }
                CheckWin();
            }
        }

        private void ToggleFlag(int x, int y)
        {
            if (gameOver || !firstClickDone) return;

            Cell cell = cells[x, y];
            if (cell.State == CellState.Open) return;

            if (cell.State == CellState.Closed)
            {
                cell.State = CellState.Flagged;
                minesLeft--;
            }
            else if (cell.State == CellState.Flagged)
            {
                cell.State = CellState.Closed;
                minesLeft++;
            }

            UpdateCounters();
            UpdateCellVisual(x, y);
        }

        private void btnHail_Click(object sender, EventArgs e)
        {
            if (gameOver || !firstClickDone || hailCharges <= 0) return;

            var safeCells = new List<(int sx, int sy)>();
            for (int x = 0; x < difficulty.Width; x++)
            {
                for (int y = 0; y < difficulty.Height; y++)
                {
                    if (cells[x, y].State == CellState.Closed && !cells[x, y].HasMine)
                        safeCells.Add((x, y));
                }
            }

            if (safeCells.Count == 0) return;

            int toOpen = Math.Min(3, safeCells.Count);
            for (int i = 0; i < toOpen; i++)
            {
                int idx = rng.Next(safeCells.Count);
                var (sx, sy) = safeCells[idx];

                // Анимация ракетки
                ShowHailAnimation(sx, sy);

                OpenCell(sx, sy);
                UpdateCellVisual(sx, sy);
                safeCells.RemoveAt(idx);
            }

            hailCharges--;
            if (bossState != null) bossState.HailCharges = hailCharges;
            UpdateAbilitiesUI();
            CheckWin();
        }

        private void btnExplosion_Click(object sender, EventArgs e)
        {
            if (gameOver || !firstClickDone || explosionCharges <= 0) return;

            // Собираем клетки 5+ ДО открытия
            var cellsToOpen = new List<(int x, int y)>();
            for (int x = 0; x < difficulty.Width; x++)
                for (int y = 0; y < difficulty.Height; y++)
                {
                    Cell cell = cells[x, y];
                    if (cell.State == CellState.Closed && cell.NeighborMines >= 5 && !cell.HasMine)
                        cellsToOpen.Add((x, y));
                }

            if (cellsToOpen.Count == 0)
            {
                MessageBox.Show("Нет клеток 5+ для открытия!", "Взрыв",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            explosionCharges--;
            if (bossState != null) bossState.ExplosionCharges = explosionCharges;
            UpdateAbilitiesUI();

            // Запускаем видео-анимацию
            PlayExplosionVideo(cellsToOpen);
        }

        private void btnSapper_Click(object sender, EventArgs e)
        {
            if (gameOver || !firstClickDone || sapperCharges <= 0) return;

            var mines = new List<(int sx, int sy)>();
            for (int x = 0; x < difficulty.Width; x++)
            {
                for (int y = 0; y < difficulty.Height; y++)
                {
                    if (cells[x, y].HasMine && cells[x, y].State == CellState.Closed)
                        mines.Add((x, y));
                }
            }

            if (mines.Count == 0) return;

            int idx = rng.Next(mines.Count);
            var (sx, sy) = mines[idx];

            // Анимация капибары
            ShowSapperAnimation(sx, sy);

            cells[sx, sy].State = CellState.Flagged;
            minesLeft--;
            UpdateCounters();
            UpdateCellVisual(sx, sy);

            sapperCharges--;
            if (bossState != null) bossState.SapperCharges = sapperCharges;
            UpdateAbilitiesUI();
        }

        private void UpdateAbilitiesUI()
        {
            btnHail.Text = "Град (" + hailCharges + ")";
            btnHail.Enabled = hailCharges > 0 && !gameOver;
            btnHail.BackColor = hailCharges > 0 ? Color.LightBlue : Color.LightGray;

            btnExplosion.Text = "Взрыв (" + explosionCharges + ")";
            btnExplosion.Enabled = explosionCharges > 0 && !gameOver;
            btnExplosion.BackColor = explosionCharges > 0 ? Color.LightCoral : Color.LightGray;

            btnSapper.Text = "Сапёр (" + sapperCharges + ")";
            btnSapper.Enabled = sapperCharges > 0 && !gameOver;
            btnSapper.BackColor = sapperCharges > 0 ? Color.LightGreen : Color.LightGray;
        }

        private void GenerateMines(int safeX, int safeY)
        {
            int placed = 0;
            while (placed < difficulty.MinesCount)
            {
                int x = rng.Next(difficulty.Width);
                int y = rng.Next(difficulty.Height);
                if (cells[x, y].HasMine) continue;
                if (x == safeX && y == safeY) continue;
                cells[x, y].HasMine = true;
                placed++;
            }

            for (int x = 0; x < difficulty.Width; x++)
                for (int y = 0; y < difficulty.Height; y++)
                    cells[x, y].NeighborMines = CountNeighborMines(x, y);
        }

        private int CountNeighborMines(int x, int y)
        {
            int count = 0;
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx, ny = y + dy;
                    if (nx >= 0 && nx < difficulty.Width &&
                        ny >= 0 && ny < difficulty.Height &&
                        cells[nx, ny].HasMine)
                        count++;
                }
            return count;
        }

        private void OpenCell(int x, int y)
        {
            if (x < 0 || x >= difficulty.Width || y < 0 || y >= difficulty.Height) return;
            Cell cell = cells[x, y];
            if (cell.State != CellState.Closed) return;
            if (cell.HasMine) return;

            cell.State = CellState.Open;
            UpdateCellVisual(x, y);

            if (cell.NeighborMines == 0)
            {
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                        if (dx != 0 || dy != 0)
                            OpenCell(x + dx, y + dy);
            }
        }

        private void UpdateCellVisual(int x, int y)
        {
            if (cellControls == null) return;
            PictureBox pb = cellControls[x, y];
            Cell cell = cells[x, y];

            switch (cell.State)
            {
                case CellState.Closed:
                    pb.Image = Properties.Resources.ClosedCell;
                    break;
                case CellState.Flagged:
                    pb.Image = Properties.Resources.Flagpng;
                    break;
                case CellState.Open:
                    if (cell.HasMine)
                        pb.Image = Properties.Resources.Minepng;
                    else if (cell.NeighborMines == 0)
                        pb.Image = Properties.Resources.OpenCellpng;
                    else
                        pb.Image = GetNumberImage(cell.NeighborMines);
                    break;
            }
        }

        private Image GetNumberImage(int n)
        {
            switch (n)
            {
                case 1: return Properties.Resources.Num1png;
                case 2: return Properties.Resources.Num2png;
                case 3: return Properties.Resources.Num3png;
                case 4: return Properties.Resources.Num4png;
                case 5: return Properties.Resources.Num5png;
                case 6: return Properties.Resources.Num6png;
                case 7: return Properties.Resources.Num7png;
                case 8: return Properties.Resources.Num8png;
                default: return Properties.Resources.OpenCellpng;
            }
        }

        private void LoseGame()
        {
            if (gameOver) return;

            gameOver = true;
            gameTimer.Stop();

            // Звук поражения запускается сразу после обнаружения мины.
            AudioManager.PlayEffect("Проигрыш.MP3");

            for (int x = 0; x < difficulty.Width; x++)
                for (int y = 0; y < difficulty.Height; y++)
                    if (cells[x, y].HasMine && cells[x, y].State != CellState.Flagged)
                    {
                        cells[x, y].State = CellState.Open;
                        UpdateCellVisual(x, y);
                    }

            UpdateAbilitiesUI();

            // Через полсекунды показываем минималистичный экран «Вы 200».
            Timer loseScreenTimer = new Timer();
            loseScreenTimer.Interval = 500;
            loseScreenTimer.Tick += (sender, e) =>
            {
                loseScreenTimer.Stop();
                loseScreenTimer.Dispose();

                using (GameOverForm gameOverForm = new GameOverForm())
                {
                    gameOverForm.ShowDialog(this);
                }

                if (bossState != null)
                {
                    // В босс-раше поражение завершает весь режим.
                    bossState.TotalSeconds = elapsedSeconds;
                    this.DialogResult = DialogResult.Cancel;
                }

                this.Close();
            };
            loseScreenTimer.Start();
        }

        private void CheckWin()
        {
            int opened = 0;
            for (int x = 0; x < difficulty.Width; x++)
                for (int y = 0; y < difficulty.Height; y++)
                    if (!cells[x, y].HasMine && cells[x, y].State == CellState.Open)
                        opened++;

            if (opened == difficulty.Width * difficulty.Height - difficulty.MinesCount)
            {
                gameOver = true;
                gameTimer.Stop();

                int score = CalculateScore();
                UpdateAbilitiesUI();

                if (bossState != null)
                {
                    bossState.TotalScore += score;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Останавливаем фоновую музыку перед звуком победы.
                    AudioManager.StopMenuMusic();

                    // Проигрываем только звук победы.
                    AudioManager.PlayEffect("Звук Победы.MP3");

                    string message = "Поздравляем! Вы выиграли!\n\n" +
                                        "Время: " + elapsedSeconds + " сек.\n" +
                        "Очки: " + score + "\n\n" +
                        "Введите ваше имя для таблицы рекордов:";

                    using (var inputForm = new Form())
                    {
                        inputForm.Text = "Новый рекорд!";
                        inputForm.Size = new Size(450, 280);
                        inputForm.StartPosition = FormStartPosition.CenterParent;
                        inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                        inputForm.MaximizeBox = false;
                        inputForm.MinimizeBox = false;

                        var lbl = new Label();
                        lbl.Text = message;
                        lbl.Location = new Point(10, 10);
                        lbl.Size = new Size(360, 80);
                        inputForm.Controls.Add(lbl);

                        var txtName = new TextBox();
                        txtName.Location = new Point(10, 150);
                        txtName.Size = new Size(360, 30);
                        txtName.Font = new Font("Arial", 12);
                        txtName.MaxLength = 20;
                        inputForm.Controls.Add(txtName);

                        var btnOk = new Button();
                        btnOk.Text = "Сохранить";
                        btnOk.Location = new Point(150, 200);
                        btnOk.Size = new Size(100, 30);
                        btnOk.DialogResult = DialogResult.OK;
                        inputForm.Controls.Add(btnOk);

                        inputForm.AcceptButton = btnOk;

                        if (inputForm.ShowDialog(this) == DialogResult.OK)
                        {
                            string playerName = string.IsNullOrWhiteSpace(txtName.Text) ? "Аноним" : txtName.Text.Trim();

                            var record = new ScoreRecord(
                                playerName,
                                score,
                                elapsedSeconds,
                                difficulty.Name,
                                "Обычная"
                            );

                            ScoreManager.SaveRecord(record);
                            MessageBox.Show("Рекорд сохранён!", "Поздравляем!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        private int CalculateScore()
        {
            int cellsCount = difficulty.Width * difficulty.Height;
            int baseScore = (cellsCount * 10 - elapsedSeconds * 5) * difficulty.ScoreMultiplier;
            int abilityPenalty = (1 - hailCharges) * 50 + (1 - explosionCharges) * 100 + (3 - sapperCharges) * 30;
            int finalScore = baseScore - abilityPenalty;
            if (finalScore < 0) finalScore = 0;
            return finalScore;
        }

        private void UpdateCounters()
        {
            lblMines.Text = Math.Max(0, minesLeft).ToString("D3");
            lblTimer.Text = Math.Min(elapsedSeconds, 999).ToString("D3");
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            if (bossState != null)
                bossState.TotalSeconds = elapsedSeconds;
            UpdateCounters();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Останавливаем таймер
            if (gameTimer != null)
                gameTimer.Stop();

            // Если босс-раш — отменяем
            if (bossState != null)
            {
                this.DialogResult = DialogResult.Cancel;
            }

            // Закрываем форму
            this.Close();
        }// Показать анимацию поверх поля
         // Анимация ракетки (летит сверху вниз к ячейке)
        private async void ShowHailAnimation(int x, int y)
        {
            PictureBox rocket = new PictureBox();
            rocket.Size = new Size(CELL_SIZE, CELL_SIZE);
            rocket.SizeMode = PictureBoxSizeMode.StretchImage;
            rocket.Image = Properties.Resources.Ракета;
            rocket.BackColor = Color.Transparent;

            // Получаем реальное расположение ячейки на форме
            PictureBox targetCell = cellControls[x, y];
            Point targetLocation = targetCell.PointToScreen(new Point(0, 0));
            Point formLocation = this.PointToClient(targetLocation);

            // Начальная позиция (сверху за пределами формы)
            int startX = formLocation.X;
            int startY = -CELL_SIZE;
            rocket.Location = new Point(startX, startY);

            this.Controls.Add(rocket);
            rocket.BringToFront();

            // Анимация падения
            int targetY = formLocation.Y;
            int steps = 20;
            int delay = 15;

            for (int i = 0; i < steps; i++)
            {
                int currentY = startY + (targetY - startY) * (i + 1) / steps;
                rocket.Location = new Point(startX, currentY);
                await Task.Delay(delay);
            }

            // Удаляем ракетку
            this.Controls.Remove(rocket);
            rocket.Dispose();
        }

        // Анимация капибары (бежит слева направо к ячейке)
        private async void ShowSapperAnimation(int x, int y)
        {
            PictureBox capybara = new PictureBox();
            capybara.Size = new Size(CELL_SIZE, CELL_SIZE);
            capybara.SizeMode = PictureBoxSizeMode.StretchImage;
            capybara.Image = Properties.Resources.Сапёр;
            capybara.BackColor = Color.Transparent;

            // Получаем реальное расположение ячейки на форме
            PictureBox targetCell = cellControls[x, y];
            Point targetLocation = targetCell.PointToScreen(new Point(0, 0));
            Point formLocation = this.PointToClient(targetLocation);

            // Начальная позиция (слева за пределами формы)
            int startX = -CELL_SIZE;
            int startY = formLocation.Y;
            capybara.Location = new Point(startX, startY);

            this.Controls.Add(capybara);
            capybara.BringToFront();

            // Анимация бега
            int targetX = formLocation.X;
            int steps = 20;
            int delay = 15;

            for (int i = 0; i < steps; i++)
            {
                int currentX = startX + (targetX - startX) * (i + 1) / steps;
                capybara.Location = new Point(currentX, startY);
                await Task.Delay(delay);
            }

            // Удаляем капибару
            this.Controls.Remove(capybara);
            capybara.Dispose();
        }

        // Видео-анимация взрыва через GIF (большой размер, по центру)

        // Видео-анимация взрыва через GIF (большой размер, по центру)

        private async void PlayExplosionVideo(List<(int x, int y)> cellsToOpen)
        {
            string videoPath = Path.Combine(
                Application.StartupPath,
                "Resources",
                "Взрыв.mp4"
            );

            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Не найден файл Resources\\Взрыв.mp4");
                OpenExplosionCells(cellsToOpen);
                return;
            }

            WmpVideoHost explosionVideo = new WmpVideoHost();

            explosionVideo.Size = new Size(800, 600);
            explosionVideo.Location = new Point(
                (this.ClientSize.Width - 800) / 2,
                (this.ClientSize.Height - 600) / 2
            );

            try
            {
                this.Controls.Add(explosionVideo);
                explosionVideo.BringToFront();
                explosionVideo.CreateControl();

                WMPLib.IWMPPlayer4 player = explosionVideo.Player;

                player.uiMode = "none";
                player.stretchToFit = true;
                player.enableContextMenu = false;
                player.settings.autoStart = false;

                player.URL = videoPath;
                player.controls.play();

                // Воспроизводим видео 2 секунды
                await Task.Delay(2000);

                player.controls.stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка воспроизведения видео: " + ex.Message
                );
            }
            finally
            {
                this.Controls.Remove(explosionVideo);
                explosionVideo.Dispose();
            }

            // Открываем клетки после видео
            foreach (var (x, y) in cellsToOpen)
            {
                if (gameOver) break;

                OpenCell(x, y);
                UpdateCellVisual(x, y);

                await Task.Delay(80);
            }

            CheckWin();
        }



        // Открытие клеток взрыва без анимации (запасной вариант)
        private void OpenExplosionCells(List<(int x, int y)> cellsToOpen)
        {
            foreach (var (x, y) in cellsToOpen)
            {
                Cell cell = cells[x, y];
                if (cell.HasMine)
                {
                    LoseGame();
                    return;
                }
                OpenCell(x, y);
                UpdateCellVisual(x, y);
            }
        }

    }
}