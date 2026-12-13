namespace MinesweeperCoursework.Models
{
    public enum DifficultyLevel
    {
        Novice,
        Amateur,
        Expert,
        Boss1,
        Boss2,
        Boss3,
        Boss4
    }

    public class Difficulty
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int MinesCount { get; set; }
        public int ScoreMultiplier { get; set; }
        public string Name { get; set; }

        public static Difficulty Get(DifficultyLevel level)
        {
            switch (level)
            {
                // ===== ОБЫЧНАЯ ИГРА (без изменений) =====
                case DifficultyLevel.Novice:
                    return new Difficulty { Width = 9, Height = 9, MinesCount = 10, ScoreMultiplier = 1, Name = "Новичок" };

                case DifficultyLevel.Amateur:
                    return new Difficulty { Width = 16, Height = 16, MinesCount = 40, ScoreMultiplier = 2, Name = "Любитель" };

                case DifficultyLevel.Expert:
                    return new Difficulty { Width = 32, Height = 16, MinesCount = 99, ScoreMultiplier = 3, Name = "Эксперт" };

                // ===== БОСС-РАШ (4 уровня) =====
                case DifficultyLevel.Boss1:
                    return new Difficulty { Width = 6, Height = 6, MinesCount = 5, ScoreMultiplier = 5, Name = "Босс-раш: Уровень 1 (6×6)" };

                case DifficultyLevel.Boss2:
                    return new Difficulty { Width = 9, Height = 9, MinesCount = 10, ScoreMultiplier = 5, Name = "Босс-раш: Уровень 2 (9×9)" };

                case DifficultyLevel.Boss3:
                    return new Difficulty { Width = 16, Height = 16, MinesCount = 40, ScoreMultiplier = 5, Name = "Босс-раш: Уровень 3 (16×16)" };

                case DifficultyLevel.Boss4:
                    return new Difficulty { Width = 16, Height = 32, MinesCount = 99, ScoreMultiplier = 5, Name = "Босс-раш: Финал (16×32)" };

                default:
                    return new Difficulty { Width = 9, Height = 9, MinesCount = 10, Name = "Кастом" };
            }
        }
    }
}