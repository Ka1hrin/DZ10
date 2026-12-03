using System;
using System.Collections.Generic;
using System.IO;

namespace DZ_10
{
    public static class ReadFile
    {
        /// <summary>
        /// Метод, который загружает студентов и их группы из файла
        /// </summary>
        public static List<Student> LoadStudents(string pathfile)
        {
            if (!File.Exists(pathfile))
                throw new ArgumentException($"Файл {pathfile} не найден!");

            List<Student> students = new List<Student>();

            string[] lines = File.ReadAllLines(pathfile);

            foreach (var line in lines)
            {
                string[] parts = line.Split(';');

                if (parts.Length >= 2)
                {
                    string name = parts[0].Trim();
                    string group = parts[1].Trim();

                    try
                    {
                        students.Add(new Student(name, group));
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Студент '{name}' не добавлен: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"Ошибка в строке: {line}");
                }
            }

            return students;
        }

        /// <summary>
        /// Метод, который возвращает имена всех, кто участвовал в последних count мероприятиях
        /// </summary>
        public static List<string> LoadRecentParticipants(string pathfile, int count)
        {
            List<string> names = new List<string>();

            if (!File.Exists(pathfile))
                return names;

            string[] lines = File.ReadAllLines(pathfile);

            int start = lines.Length - count;
            if (start < 0)
                start = 0;

            for (int i = start; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                if (parts.Length == 3)
                {
                    string[] participants = parts[2].Split(',');

                    foreach (var item in participants)
                    {
                        string name = item.Split('(')[0].Trim();

                        if (name != "" && !names.Contains(name))
                            names.Add(name);
                    }
                }
                else
                {
                    Console.WriteLine($"Ошибка в строке журнала: {lines[i]}");
                }
            }

            return names;
        }

        /// <summary>
        /// Метод, который создает файл мероприятия и записывает в него информацию о нем
        /// </summary>
        public static void CreateEventFile(string pathfile, Event schoolEvent)
        {
            using (StreamWriter file = new StreamWriter(pathfile, false))
            {
                file.WriteLine($"Мероприятие: {schoolEvent.Title}");
                file.WriteLine($"Дата проведения: {schoolEvent.Date:dd.MM.yyyy}");
                file.WriteLine($"Участников от каждой группы: {schoolEvent.PerGroup}");
            }
        }

        /// <summary>
        /// Метод, который дозаписывает участников в файл мероприятия
        /// </summary>
        public static void AddParticipants(string pathfile, List<Student> participants)
        {
            using (StreamWriter file = new StreamWriter(pathfile, true))
            {
                file.WriteLine("Участники:");
                foreach (var student in participants)
                {
                    file.WriteLine(student);
                }
            }
        }

        /// <summary>
        /// Метод, который создает журнал (если его еще нет) и дописывает в него розыгрыш
        /// </summary>
        public static void AddToJournal(string pathfile, Event schoolEvent, DateTime drawDate, List<Student> participants)
        {
            using (StreamWriter file = new StreamWriter(pathfile, true))
            {
                file.WriteLine($"{drawDate:dd.MM.yyyy HH:mm}; {schoolEvent}; {string.Join(", ", participants)}");
            }
        }
    }
}