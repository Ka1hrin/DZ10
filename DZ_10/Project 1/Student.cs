using System;

namespace DZ_10
{
    public class Student
    {
        private string _name = string.Empty;
        private string _group = string.Empty;

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
        }

        public string Name
        {
            get { return _name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя студента не может быть пустым!");
                _name = value.Trim();
            }
        }

        public string Group
        {
            get { return _group; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Группа не может быть пустой!");
                _group = value.Trim();
            }
        }

        /// <summary>
        /// Создает студента из строки файла 
        /// </summary>
        public static Student Parse(string line)
        {
            string[] parts = line.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                throw new FormatException($"Неверный формат строки: \"{line}\"");

            return new Student(parts[0], parts[1]);
        }

        public override string ToString()
        {
            return $"{Name} ({Group})";
        }
    }
}