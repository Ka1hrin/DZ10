using System;

namespace DZ_10
{
    /// <summary>
    /// Человек с увлечением, реагирует на события своего хобби
    /// </summary>
    public class Person
    {
        private string _name = string.Empty;
        private string _reaction = string.Empty;

        public Person(string name, Hobby hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }

        public string Name
        {
            get { return _name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя не может быть пустым!");
                _name = value;
            }
        }

        public Hobby Hobby { get; }

        public string Reaction
        {
            get { return _reaction; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Реакция не может быть пустой!");
                _reaction = value;
            }
        }

        #region Подписка на события
        public void Subscribe(EventTracker tracker)
        {
            tracker.EventHappened += OnEventHappened;
        }

        public void Unsubscribe(EventTracker tracker)
        {
            tracker.EventHappened -= OnEventHappened;
        }

        /// <summary>
        /// Обработчик: реагирует, только если событие совпало с увлечением
        /// </summary>
        private void OnEventHappened(HobbyEvent hobbyEvent)
        {
            if (hobbyEvent.Hobby != Hobby)
                return;

            hobbyEvent.AddReaction();
            Console.WriteLine($"{Name} ({HobbyEvent.HobbyName(Hobby)}): {Reaction} «{hobbyEvent.Title}»");
        }
        #endregion

        public override string ToString()
        {
            return $"{Name} — увлечение: {HobbyEvent.HobbyName(Hobby)}";
        }
    }
}