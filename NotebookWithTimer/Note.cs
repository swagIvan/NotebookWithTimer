using System;

namespace NotebookWithTimer
{
    public class Note
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ReminderTime { get; set; }

        public Note(string title, string content)
        {
            Title = title;
            Content = content;
            CreatedDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Title} - {CreatedDate:dd.MM.yyyy HH:mm}";
        }
    }
}