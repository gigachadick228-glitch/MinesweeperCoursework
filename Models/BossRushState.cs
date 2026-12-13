namespace MinesweeperCoursework.Models
{
    // Хранит состояние между уровнями босс-раша
    public class BossRushState
    {
        // Общее время (секунды), накапливается между уровнями
        public int TotalSeconds { get; set; }

        // Заряды способностей (сбрасываются один раз в начале босс-раша)
        public int HailCharges { get; set; }
        public int ExplosionCharges { get; set; }
        public int SapperCharges { get; set; }

        // Текущий уровень (0..3) и всего уровней
        public int CurrentLevelIndex { get; set; }
        public int TotalLevels { get; set; }

        // Итоговый счёт (накапливается)
        public int TotalScore { get; set; }

        public BossRushState()
        {
            TotalSeconds = 0;
            HailCharges = 1;
            ExplosionCharges = 1;
            SapperCharges = 3;
            CurrentLevelIndex = 0;
            TotalLevels = 4;
            TotalScore = 0;
        }

        // Вернуть уровень по текущему индексу
        public DifficultyLevel GetCurrentLevel()
        {
            switch (CurrentLevelIndex)
            {
                case 0: return DifficultyLevel.Boss1;
                case 1: return DifficultyLevel.Boss2;
                case 2: return DifficultyLevel.Boss3;
                case 3: return DifficultyLevel.Boss4;
                default: return DifficultyLevel.Boss1;
            }
        }

        public bool HasNextLevel()
        {
            return CurrentLevelIndex < TotalLevels - 1;
        }

        public void AdvanceToNextLevel()
        {
            CurrentLevelIndex++;
        }
    }
}