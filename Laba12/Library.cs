using System;

namespace Laba12
{
    public delegate bool BookComparer(Book b1, Book b2);

    public class Library
    {
        private Book[] _books;

        public Library(Book[] books)
        {
            Books = books;
        }

        public Book[] Books
        {
            get { return _books; }
            set
            {
                if (value == null || value.Length == 0)
                    throw new ArgumentException("В массиве нет книг!");
                _books = value;
            }
        }

        #region Сортировка массива 
        public void Sort(BookComparer comparer)
        {
            if (comparer == null)
                throw new ArgumentException("Не задан критерий сортировки!");

            for (int i = 0; i < _books.Length - 1; i++)
            {
                for (int j = 0; j < _books.Length - 1 - i; j++)
                {
                    if (!comparer(_books[j], _books[j + 1]))
                    {
                        Book temp = _books[j];
                        _books[j] = _books[j + 1];
                        _books[j + 1] = temp;
                    }
                }
            }
        }
        #endregion
        public void PrintAll()
        {
            foreach (var book in _books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine();
        }
    }
}
