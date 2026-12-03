using System;
using System.Collections.Generic;
using System.Globalization;

namespace DZ_10
{
    internal static class Program
    {
        private static void Main()
        {
            string studentsPath = "Project 1/Information/Students.txt";
            string journalPath = "Project 1/Information/Events.txt";

            Task1(studentsPath, journalPath);
            Task2();
        }

        #region Задача 1
        private static void Task1(string studentsPath, string journalPath)
        {
            List<Student> students;
            try
            {
                students = ReadFile.LoadStudents(studentsPath);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"{ex.Message}\n");
                return;
            }

            Dictionary<string, List<Student>> groups = new Dictionary<string, List<Student>>();
            foreach (var student in students)
            {
                if (!groups.ContainsKey(student.Group))
                    groups[student.Group] = new List<Student>();
                groups[student.Group].Add(student);
            }

            Console.WriteLine($"Считано студентов: {students.Count}, групп: {groups.Count}");
            foreach (string group in groups.Keys)
            {
                Console.WriteLine($"Группа {group}: {groups[group].Count} чел.");
            }

            if (groups.Count < 2)
            {
                Console.WriteLine("Розыгрыш проводится только при наличии как минимум двух групп!\n");
                return;
            }

            string title = ReadString("\nВведите название мероприятия: ");
            DateTime date = ReadDate("Введите дату мероприятия (дд.мм.гггг): ");
            int perGroup = ReadPositiveInt("Сколько человек нужно от каждой группы: ");

            Event schoolEvent = new Event(title, date, perGroup);
            string eventPath = $"Information/{schoolEvent.Title}_{schoolEvent.Date:dd.MM.yyyy}.txt";

            try
            {
                ReadFile.CreateEventFile(eventPath, schoolEvent);
            }
            catch (Exception)
            {
                Console.WriteLine("Не удалось создать файл мероприятия!\n");
                return;
            }
            Console.WriteLine($"Мероприятие {schoolEvent} записано в файл {eventPath}");

            List<Student> volunteers = ReadVolunteers(students);

            Lottery lottery = new Lottery(ReadFile.LoadRecentParticipants(journalPath, 3));
            List<Student> participants = lottery.Draw(groups, schoolEvent.PerGroup, volunteers);

            DateTime drawDate = DateTime.Now;
            ReadFile.AddParticipants(eventPath, participants);
            ReadFile.AddToJournal(journalPath, schoolEvent, drawDate, participants);

            Console.WriteLine($"\nРозыгрыш {drawDate:dd.MM.yyyy HH:mm}, мероприятие {schoolEvent}. Участники:");
            foreach (var student in participants)
            {
                if (volunteers.Contains(student))
                    Console.WriteLine($"{student} — сам(а) захотел(а)");
                else if (lottery.IsLazy(student))
                    Console.WriteLine($"{student} — давно не участвовал(а)");
                else
                    Console.WriteLine(student);
            }
            Console.WriteLine($"\nУчастники дописаны в файл мероприятия и в журнал {journalPath}\n");
        }

        /// <summary>
        /// Метод, который считывает желающих через запятую (Фамилия Имя)
        /// </summary>
        private static List<Student> ReadVolunteers(List<Student> students)
        {
            List<Student> volunteers = new List<Student>();

            Console.Write("Введите через запятую желающих участвовать (Фамилия Имя), или Enter, если их нет: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return volunteers;

            string[] names = input.Split(',');
            foreach (var item in names)
            {
                string name = item.Trim();
                if (name == "")
                    continue;

                //Ищем студента с таким именем в списке
                Student? found = null;
                foreach (var student in students)
                {
                    if (student.Name.ToLower() == name.ToLower())
                        found = student;
                }

                if (found == null)
                    Console.WriteLine($"Студент '{name}' не найден в списке.");
                else if (!volunteers.Contains(found))
                    volunteers.Add(found);
            }

            return volunteers;
        }
        #endregion

        #region Задача 2
        private static void Task2()
        {
            Console.WriteLine("Задача 2. Слежение за событиями по увлечениям.\n" +
                "Выберите событие из списка или введите свое. Если оно совпадет с чьим-то увлечением, человек отреагирует.\n");

            EventTracker tracker = new EventTracker();
            Person[] people =
            {
                new Person("Аня", Hobby.Series, "Наконец-то! Отменяю все планы на вечер, смотрю"),
                new Person("Максим", Hobby.Concerts, "Срочно покупаю билет в фан-зону на"),
                new Person("Дима", Hobby.Football, "Зову друзей и беру чипсы, сегодня смотрим"),
                new Person("Лиза", Hobby.Games, "Уже стою в очереди на предзаказ:"),
                new Person("Катя", Hobby.Series, "Без спойлеров! Сегодня ночью смотрю")
            };

            Console.WriteLine("Люди и их увлечения:");
            foreach (var person in people)
            {
                person.Subscribe(tracker);
                Console.WriteLine(person);
            }

            HobbyEvent[] events =
            {
                new HobbyEvent("Вышел новый сезон «Очень странных дел»", Hobby.Series),
                new HobbyEvent("Концерт Земфиры в Казани", Hobby.Concerts),
                new HobbyEvent("Финал Лиги чемпионов", Hobby.Football),
                new HobbyEvent("Релиз GTA VI", Hobby.Games),
                new HobbyEvent("Открытие выставки Айвазовского", Hobby.Art)
            };

            while (true)
            {
                Console.WriteLine("\nСписок событий:");
                for (int i = 0; i < events.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {events[i]}");
                }
                Console.WriteLine($"{events.Length + 1}. Ввести свое событие\n0. Выход");

                int choice = ReadIntInRange("Ваш выбор: ", 0, events.Length + 1);
                if (choice == 0)
                    break;

                HobbyEvent hobbyEvent;
                if (choice <= events.Length)
                    hobbyEvent = new HobbyEvent(events[choice - 1].Title, events[choice - 1].Hobby);
                else
                    hobbyEvent = ReadCustomEvent();

                int reactions = tracker.Publish(hobbyEvent);
                Console.WriteLine($"Отреагировало человек: {reactions}");
            }

            foreach (var person in people)
            {
                person.Unsubscribe(tracker);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Метод, в котором пользователь вводит свое событие и выбирает увлечение
        /// </summary>
        private static HobbyEvent ReadCustomEvent()
        {
            string title = ReadString("Введите название события: ");

            Hobby[] hobbies = Enum.GetValues<Hobby>();
            Console.WriteLine("К какому увлечению относится событие?");
            for (int i = 0; i < hobbies.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {HobbyEvent.HobbyName(hobbies[i])}");
            }
            int number = ReadIntInRange("Номер увлечения: ", 1, hobbies.Length);

            return new HobbyEvent(title, hobbies[number - 1]);
        }
        #endregion

        #region Ввод с проверкой
        /// <summary>
        /// Метод проверяет, что строка не пустая
        /// </summary>
        private static string ReadString(string prompt)
        {
            Console.Write(prompt);
            string? result = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(result))
            {
                Console.Write("Строка не может быть пустой, повторите ввод: ");
                result = Console.ReadLine();
            }
            return result.Trim();
        }

        /// <summary>
        /// Метод переводит строку в дату формата дд.мм.гггг
        /// </summary>
        private static DateTime ReadDate(string prompt)
        {
            Console.Write(prompt);
            DateTime result;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                Console.Write("Неверный формат даты, введите в виде дд.мм.гггг: ");
            }
            return result;
        }

        /// <summary>
        /// Метод переводит строку в положительное число
        /// </summary>
        private static int ReadPositiveInt(string prompt)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result) || result <= 0)
            {
                Console.Write("Введите целое положительное число: ");
            }
            return result;
        }

        /// <summary>
        /// Метод переводит строку в число от min до max
        /// </summary>
        private static int ReadIntInRange(string prompt, int min, int max)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result) || result < min || result > max)
            {
                Console.Write($"Введите целое число от {min} до {max}: ");
            }
            return result;
        }
        #endregion
    }
}
