using System;

namespace NotebookWithTimer
{
    public class Reminder
    {
        public string Message { get; set; }
        public DateTime ReminderTime { get; set; }
        public bool IsTriggered { get; set; }

        public Reminder(string message, DateTime reminderTime)
        {
            Message = message;
            ReminderTime = reminderTime;
            IsTriggered = false;
        }

        public bool ShouldTrigger()
        {
            return !IsTriggered && DateTime.Now >= ReminderTime;
        }
    }
}