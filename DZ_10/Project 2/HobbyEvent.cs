using System;

namespace DZ_10
{
    public class HobbyEvent
    {
        private string _title = string.Empty;

        public HobbyEvent(string title, Hobby hobby)
        {
            Title = title;
            Hobby = hobby;
        }

        public string Title
        {
            get { return _title; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название события не может быть пустым!");
                _title = value.Trim();
            }
        }

        public Hobby Hobby { get; }

        /// <summary>
        /// Сколько человек отреагировало на событие
        /// </summary>
        public int Reactions { get; private set; }

        public void AddReaction()
        {
            Reactions++;
        }

        public static string HobbyName(Hobby hobby)
        {
            return hobby switch
            {
                Hobby.Series => "Сериалы",
                Hobby.Concerts => "Концерты",
                Hobby.Football => "Футбол",
                Hobby.Games => "Видеоигры",
                Hobby.Art => "Искусство",
                _ => "Неизвестное увлечение"
            };
        }

        public override string ToString()
        {
            return $"{Title} [{HobbyName(Hobby)}]";
        }
    }
}