using System;

namespace DZ_10
{
    public class Event
    {
        private string _title = string.Empty;
        private int _perGroup;

        public Event(string title, DateTime date, int perGroup)
        {
            Title = title;
            Date = date;
            PerGroup = perGroup;
        }

        public DateTime Date { get; }

        public string Title
        {
            get { return _title; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название мероприятия не может быть пустым!");
                _title = value.Trim().Replace(';', ',');
            }
        }

        public int PerGroup
        {
            get { return _perGroup; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество участников от группы должно быть положительным!");
                _perGroup = value;
            }
        }

        public override string ToString()
        {
            return $"«{Title}» на {Date:dd.MM.yyyy}";
        }
    }
}