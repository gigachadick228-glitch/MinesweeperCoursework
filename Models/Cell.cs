namespace MinesweeperCoursework.Models
{
    // Перечисление состояний ячейки
    public enum CellState
    {
        Closed,    // Закрыта (не открыта)
        Open,      // Открыта
        Flagged,   // Помечена флажком
        Question   // Помечена вопросиком (опционально)
    }

    // Класс одной ячейки игрового поля
    public class Cell
    {
        // Координаты ячейки на поле
        public int X { get; set; }
        public int Y { get; set; }

        // Содержит ли ячейка мину
        public bool HasMine { get; set; }

        // Количество мин в соседних ячейках (0-8)
        public int NeighborMines { get; set; }

        // Текущее состояние ячейки
        public CellState State { get; set; }

        // Конструктор — создаёт закрытую ячейку без мины
        public Cell(int x, int y)
        {
            X = x;
            Y = y;
            State = CellState.Closed;
            HasMine = false;
            NeighborMines = 0;
        }

        // Метод для сброса ячейки (понадобится при перезапуске игры)
        public void Reset()
        {
            State = CellState.Closed;
            HasMine = false;
            NeighborMines = 0;
        }
    }
}