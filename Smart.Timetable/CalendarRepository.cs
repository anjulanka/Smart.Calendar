using System.IO;
using System.Text.Json;
using System.Threading;

namespace Smart.Timetable
{
    public class CalendarRepository
    {
        private readonly string _filePath;
        private const int MaxRetries = 5;
        private const int DelayMilliseconds = 200;

        public CalendarRepository(string filePath) => _filePath = filePath;

        public CalendarData LoadData()
        {
            if (!File.Exists(_filePath)) return new CalendarData();
            for (int i = 0; i < MaxRetries; i++)
            {
                try
                {
                    using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (var reader = new StreamReader(stream))
                    {
                        return JsonSerializer.Deserialize<CalendarData>(reader.ReadToEnd()) ?? new CalendarData();
                    }
                }
                catch (IOException) { Thread.Sleep(DelayMilliseconds); }
            }
            return new CalendarData();
        }

        public bool SaveData(CalendarData data)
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
                catch (IOException) { Thread.Sleep(DelayMilliseconds); }
            }
            return false;
        }
    }
}
