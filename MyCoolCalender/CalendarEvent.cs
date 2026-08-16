using System;
using System.Collections.Generic;

namespace Smart.Timetable
{
    public class CalendarEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }

        // For a repeating weekly timetable, the Date part represents the chosen DayOfWeek.
        // The Time part represents the daily activation time.
        public DateTime StartTime { get; set; }
        public bool IsReminderTriggered { get; set; }
    }

    public class CalendarData
    {
        public List<CalendarEvent> Events { get; set; } = new List<CalendarEvent>();
    }
}
