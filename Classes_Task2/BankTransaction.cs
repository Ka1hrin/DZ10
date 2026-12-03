using System;

namespace Classes_Laba11
{
    public class BankTransaction
    {
        public readonly decimal Amount;
        public readonly DateTime Created;

        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Created = DateTime.Now;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Дата пополнения: {Created}, сумма пополнения: {Amount}");
        }
    }
}

