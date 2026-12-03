using System;

namespace Laba12
{
    public class Book
    {
        private string _name = string.Empty;
        private string _author = string.Empty;
        private string _publishing = string.Empty;

        public Book(string name, string author, string publishing)
        {
            Name = name;
            Author = author;
            Publishing = publishing;
        }
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Строка не может быть пустой!");
                _name = value;
            }
        }
        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Строка не может быть пустой!");
                _author = value;
            }
        }
        public string Publishing
        {
            get { return _publishing; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Строка не может быть пустой!");
                _publishing = value;
            }
        }
        #region Методы сортировки   
        internal static bool IsTitleFirst(Book b1, Book b2)
        {
            return string.Compare(b1.Name, b2.Name) < 0;
        }

        internal static bool IsAuthorFirst(Book b1, Book b2)
        {
            return string.Compare(b1.Author, b2.Author) < 0;
        }

        internal static bool IsPublisherFirst(Book b1, Book b2)
        {
            return string.Compare(b1.Publishing, b2.Publishing) < 0;
        }
        #endregion
        public override string ToString()
        {
            return $"«{Name}», Автор: {Author}, Издательство: {Publishing}";
        }
    }
}
