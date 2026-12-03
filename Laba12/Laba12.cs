using Classes_Laba11;
using System;

namespace Laba12
{
    public class Laba12
    {
        private static void Main()
        {
            Task1();
            Task2();
            Honework1();
            Homtwork2();
        }

        private static void Task1()
        {
            Console.WriteLine("Упражнение 12.1");

            BankAccountFactory factory = new BankAccountFactory();

            int accNum = factory.CreateAccount(1000m);

            BankAccount acc1 = new BankAccount(1000m);
            BankAccount acc2 = acc1; 
            BankAccount acc3 = new BankAccount(2000m);

            Console.WriteLine($"acc1 == acc2: {acc1 == acc2}\nacc1 == acc3: {acc1 == acc3}\nacc1 != acc3: {acc1 != acc3}\n" +
                $"acc1.Equals(acc2): {acc1.Equals(acc2)}\nacc1.Equals(null): {acc1.Equals(null)}");

            int hash1 = acc1.GetHashCode();
            int hash2 = acc2.GetHashCode();
            Console.WriteLine($"Hash acc1: {hash1}\nHash acc2: {hash2}\nХеш-коды равны: {hash1 == hash2}");
        }

        private static void Task2()
        {
            Console.WriteLine("Упражнение 12.2");
            RationalNumber num1 = new RationalNumber(1, 2);
            RationalNumber num2 = new RationalNumber(3, 4); 

            Console.WriteLine($"{num1} + {num2} = {num1 + num2}\n{num1} * {num2} = {num1 * num2}\n{num1} < {num2}: {num1 < num2}\n{num1} == {num2}: {num1 == num2}"); 

            RationalNumber num3 = num1;
            num3++;
            Console.WriteLine($"Инкремент 1/2: {num3}"); 

            float floatNum = (float)num1; 
            int intNum = (int)num2;     

            Console.WriteLine($"Дробь {num1} как float: {floatNum}\nДробь {num2} как int: {intNum}"); 
        }

        private static void Honework1()
        {
            Console.WriteLine("Домашнее задание 12.1");
            ComplexNumber c1 = new ComplexNumber(3, 2);
            ComplexNumber c2 = new ComplexNumber(1, -4);
            Console.WriteLine($"Первое число:  {c1}\nВторое число:  {c2}");
            Console.WriteLine($"{c1} + {c2} = {c1 + c2}\n{c1} - {c2} = {c1 - c2}"); 

            ComplexNumber c3 = new ComplexNumber(3, 2); 
            ComplexNumber c4 = new ComplexNumber(2, 2); 

            Console.WriteLine($"c1 == c3: {c1 == c3}\nc1 == c4: {c1 == c4}\nc1 != c4: {c1 != c4}"); 

            Console.WriteLine($"c1.Equals(c3): {c1.Equals(c3)}\nХеш-коды c1 и c3 равны: {c1.GetHashCode() == c3.GetHashCode()}");
        }

        private static void Homtwork2()
        {
            Console.WriteLine("Домашнее задание 12.2");

            Book[] books =
            {
                new Book("Война и мир", "Толстой", "АСТ"),
                new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
                new Book("1984", "Оруэлл", "Азбука"),
                new Book("Преступление и наказание", "Достоевский", "АСТ")
            };

            Library library = new Library(books);
            library.PrintAll();

            library.Sort(Book.IsTitleFirst);
            library.PrintAll();

            library.Sort(Book.IsAuthorFirst);
            library.PrintAll();

            library.Sort(Book.IsPublisherFirst);
            library.PrintAll();
        }
    }
}
