using System.Collections.Generic;

namespace MinesweeperCoursework.Models
{
    // Класс игрового поля
    public class GameField
    {
        // Двумерный массив ячеек
        private Cell[,] cells;

        // Ширина поля
        public int Width { get; private set; }

        // Высота поля
        public int Height { get; private set; }

        // Количество мин
        public int MinesCount { get; private set; }

        // Конструктор — создаёт пустое поле
        public GameField(int width, int height, int minesCount)
        {
            Width = width;
            Height = height;
            MinesCount = minesCount;
            cells = new Cell[width, height];

            // Создаём ячейки
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    cells[x, y] = new Cell(x, y);
                }
            }
        }

        // Получить ячейку по координатам
        public Cell GetCell(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return cells[x, y];
            }
            return null;
        }

        // Получить все ячейки (для отрисовки)
        public List<Cell> GetAllCells()
        {
            var allCells = new List<Cell>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    allCells.Add(cells[x, y]);
                }
            }
            return allCells;
        }

        // ЗАГЛУШКА: Генерация мин (пока ничего не делает)
        public void GenerateMines(int firstClickX, int firstClickY)
        {
            // Здесь будет логика расстановки мин
            // Пока оставим пустым
        }

        // ЗАГЛУШКА: Открыть ячейку (пока ничего не делает)
        public bool OpenCell(int x, int y)
        {
            // Здесь будет логика открытия ячейки
            return false;
        }

        // ЗАГЛУШКА: Поставить/убрать флаг
        public void ToggleFlag(int x, int y)
        {
            // Здесь будет логика установки флажка
        }

        // ЗАГЛУШКА: Проверка победы
        public bool CheckWin()
        {
            // Здесь будет проверка условия победы
            return false;
        }
    }
}