using System;
using System.Collections.Generic;

namespace DZ_10
{ class Lottery
    {
        private static Random _random = new Random();
        private List<string> _recentParticipants;

        public Lottery(List<string> recentParticipants)
        {
            RecentParticipants = recentParticipants;
        }

        /// <summary>
        /// Имена тех, кто участвовал в последних трех мероприятиях
        /// </summary>
        public List<string> RecentParticipants
        {
            get { return _recentParticipants; }
            private set
            {
                if (value == null)
                    throw new ArgumentException("Список последних участников не может быть пустым!");
                _recentParticipants = value;
            }
        }

        #region Розыгрыш
        /// <summary>
        /// Набирает от каждой группы perGroup человек.
        /// Сначала места занимают желающие, остальные места разыгрываются.
        /// </summary>
        public List<Student> Draw(Dictionary<string, List<Student>> groups, int perGroup, List<Student> volunteers)
        {
            List<Student> result = new List<Student>();

            foreach (string group in groups.Keys)
            {
                List<Student> chosen = new List<Student>();

                foreach (Student volunteer in volunteers)
                {
                    if (volunteer.Group == group)
                    {
                        if (chosen.Count < perGroup)
                            chosen.Add(volunteer);
                        else
                            Console.WriteLine($"{volunteer} хочет участвовать, но места от группы {group} уже заняты.");
                    }
                }

                List<Student> candidates = new List<Student>();
                foreach (Student student in groups[group])
                {
                    if (!chosen.Contains(student))
                        candidates.Add(student);
                }

                if (candidates.Count < perGroup - chosen.Count)
                    Console.WriteLine($"В группе {group} не хватает студентов, участвуют все.");

                while (chosen.Count < perGroup && candidates.Count > 0)
                {
                    Student winner = ChooseWinner(candidates);
                    chosen.Add(winner);
                    candidates.Remove(winner);
                }

                result.AddRange(chosen);
            }

            return result;
        }

        /// <summary>
        /// Выбирает одного студента. Халявщик кладется в список "билетиков" 3 раза,
        /// остальные 1 раз, поэтому у халявщика шанс выше в 3 раза.
        /// </summary>
        private Student ChooseWinner(List<Student> candidates)
        {
            List<Student> tickets = new List<Student>();

            foreach (Student student in candidates)
            {
                if (IsLazy(student))
                {
                    tickets.Add(student);
                    tickets.Add(student);
                    tickets.Add(student);
                }
                else
                {
                    tickets.Add(student);
                }
            }

            int index = _random.Next(tickets.Count);
            return tickets[index];
        }
        #endregion

        /// <summary>
        /// Халявщик: не участвовал ни в одном из последних трех мероприятий
        /// </summary>
        public bool IsLazy(Student student)
        {
            return !_recentParticipants.Contains(student.Name);
        }
    }
}