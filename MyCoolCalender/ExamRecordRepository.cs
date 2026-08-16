using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;

namespace Smart.Timetable
{
    public class ExamRecordRepository
    {
        private readonly string _filePath;
        private const int MaxRetries = 5;
        private const int DelayMilliseconds = 200;

        public ExamRecordRepository(string filePath)
        {
            _filePath = filePath;
        }

        public ExamRecordData LoadData()
        {
            if (!File.Exists(_filePath))
            {
                return new ExamRecordData();
            }

            for (int i = 0; i < MaxRetries; i++)
            {
                try
                {
                    using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (var reader = new StreamReader(stream))
                    {
                        return JsonSerializer.Deserialize<ExamRecordData>(reader.ReadToEnd()) ?? new ExamRecordData();
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(DelayMilliseconds);
                }
            }

            return new ExamRecordData();
        }

        public bool SaveData(ExamRecordData data)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            for (int i = 0; i < MaxRetries; i++)
            {
                try
                {
                    using (var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                    using (var writer = new StreamWriter(stream))
                    {
                        writer.Write(json);
                        return true;
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(DelayMilliseconds);
                }
            }

            return false;
        }

        public bool AddRecord(ExamRecord record)
        {
            var data = LoadData();
            data.Records.Add(record);
            return SaveData(data);
        }

        public bool UpdateRecord(ExamRecord record)
        {
            var data = LoadData();
            int index = data.Records.FindIndex(x => x.Id == record.Id);
            if (index < 0)
            {
                return false;
            }

            data.Records[index] = record;
            return SaveData(data);
        }

        public bool DeleteRecord(System.Guid id)
        {
            var data = LoadData();
            var match = data.Records.FirstOrDefault(x => x.Id == id);
            if (match == null)
            {
                return false;
            }

            data.Records.Remove(match);
            return SaveData(data);
        }

        public ExamRecord? GetById(System.Guid id)
        {
            return LoadData().Records.FirstOrDefault(x => x.Id == id);
        }

        public List<ExamRecord> GetFilteredRecords(string? examType, string? setNumber)
        {
            var records = LoadData().Records.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(examType))
            {
                records = records.Where(x => x.ExamType == examType);
            }

            if (!string.IsNullOrWhiteSpace(setNumber))
            {
                records = records.Where(x => x.SetNumber == setNumber);
            }

            return records
                .OrderBy(x => x.ExamType)
                .ThenBy(x => x.SetNumber)
                .ThenBy(x => x.AttemptNumber)
                .ThenBy(x => x.RecordedOn)
                .ToList();
        }
    }
}
