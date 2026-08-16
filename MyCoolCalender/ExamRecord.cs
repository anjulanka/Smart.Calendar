using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Smart.Timetable
{
    public class ExamRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ExamType { get; set; } = string.Empty;
        public int AttemptNumber { get; set; }
        public string SetNumber { get; set; } = string.Empty;
        public int TotalQuestions { get; set; }
        public int TotalAnswered { get; set; }
        public int TotalMissed { get; set; }
        public int TotalCorrect { get; set; }

        [JsonIgnore]
        public decimal Result => TotalQuestions > 0 ? (TotalCorrect * 100m) / TotalQuestions : 0m;

        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class ExamRecordData
    {
        public List<ExamRecord> Records { get; set; } = new List<ExamRecord>();
    }

    public static class ExamRecordOptions
    {
        public static readonly string[] ExamTypes =
        {
            "Verbal Reasoning",
            "Quantitative Reasoning",
            "Mathematics",
            "Reading"
        };

        public static readonly int[] AttemptNumbers = Enumerable.Range(1, 20).ToArray();

        public static readonly string[] SetNumbers = Enumerable.Range(1, 30)
            .Select(x => x.ToString())
            .Concat(new[] { "S1", "S2" })
            .ToArray();
    }
}
