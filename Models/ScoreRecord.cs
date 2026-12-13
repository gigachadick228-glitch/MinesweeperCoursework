using System;

namespace MinesweeperCoursework.Models
{
    public class ScoreRecord
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public int TimeSeconds { get; set; }
        public string Difficulty { get; set; }
        public string GameMode { get; set; } // "Обычная" или "Босс-раш"
        public DateTime Date { get; set; }

        public ScoreRecord()
        {
            Date = DateTime.Now;
        }

        public ScoreRecord(string playerName, int score, int timeSeconds, string difficulty, string gameMode)
        {
            PlayerName = playerName;
            Score = score;
            TimeSeconds = timeSeconds;
            Difficulty = difficulty;
            GameMode = gameMode;
            Date = DateTime.Now;
        }

        // Форматированное время (мм:сс)
        public string FormattedTime
        {
            get
            {
                int minutes = TimeSeconds / 60;
                int seconds = TimeSeconds % 60;
                return string.Format("{0:D2}:{1:D2}", minutes, seconds);
            }
        }

        // Форматированная дата
        public string FormattedDate
        {
            get { return Date.ToString("dd.MM.yyyy"); }
        }
    }
}