using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using MinesweeperCoursework.Models;

namespace MinesweeperCoursework.Models
{
    public class ScoreManager
    {
        private static readonly string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "scores.json");

        private static readonly int MaxRecords = 10;

        public static List<ScoreRecord> GetRecords()
        {
            if (!File.Exists(FilePath))
                return new List<ScoreRecord>();

            try
            {
                string json = File.ReadAllText(FilePath);
                var serializer = new JavaScriptSerializer();
                return serializer.Deserialize<List<ScoreRecord>>(json) ?? new List<ScoreRecord>();
            }
            catch
            {
                return new List<ScoreRecord>();
            }
        }

        public static bool SaveRecord(ScoreRecord record)
        {
            var records = GetRecords();
            records.Add(record);
            records = records.OrderByDescending(r => r.Score).ToList();

            if (records.Count > MaxRecords)
                records = records.Take(MaxRecords).ToList();

            try
            {
                var serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(records);
                File.WriteAllText(FilePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsHighScore(int score)
        {
            var records = GetRecords();
            if (records.Count < MaxRecords)
                return true;

            var minScore = records.OrderByDescending(r => r.Score).Last().Score;
            return score > minScore;
        }

        public static List<ScoreRecord> GetTopRecords()
        {
            return GetRecords()
                .OrderByDescending(r => r.Score)
                .Take(MaxRecords)
                .ToList();
        }

        public static void ClearRecords()
        {
            if (File.Exists(FilePath))
                File.Delete(FilePath);
        }
    }
}