using System;
using System.Collections.Generic;
using System.IO;
using Classes_Laba11;

namespace Laba12
{
    public class BankAccount
    {
        private static int _bankId = 0;
        public int BankNumber { get; }
        private decimal _balance;
        private TypesOfAccount _account;
        private Queue<BankTransaction> _transactions;

        #region Переопределение 
        public static bool operator ==(BankAccount account1, BankAccount account2)
        {
            if (ReferenceEquals(account1, null) && ReferenceEquals(account2, null))
                return true;

            if (ReferenceEquals(account1, null) || ReferenceEquals(account2, null))
                return false;

            return account1.Balance == account2.Balance && account1.Account == account2.Account;
        }

        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            return !(account1 == account2);
        }

        public override bool Equals(object otherAccount)
        {
            if (otherAccount == null)
                return false;
            if (otherAccount is not BankAccount)
                return false;

            BankAccount account = (BankAccount)otherAccount;
            return this == account;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Balance, Account);
        }

        public override string ToString()
        {
            return $"Номер счета: {BankNumber}, тип счета: {BankHelp.EnumName(_account)}, баланс: {_balance}";
        }
        #endregion
        #region Прошлые номера 
        internal BankAccount()
        {
            BankNumber = BankId();
            Balance = 0;
            Account = TypesOfAccount.Current;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(decimal balance)
        {
            BankNumber = BankId();
            Balance = balance;
            Account = TypesOfAccount.Current;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(TypesOfAccount account)
        {
            BankNumber = BankId();
            Balance = 0;
            Account = account;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(decimal balance, TypesOfAccount account)
        {
            BankNumber = BankId();
            Balance = balance;
            Account = account;
            _transactions = new Queue<BankTransaction>();
        }


        public decimal Balance
        {
            get { return _balance; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Баланс не может быть отрицательным!");
                _balance = value;
            }
        }

        public TypesOfAccount Account
        {
            get { return _account; }
            private set
            {
                if (!Enum.IsDefined(typeof(TypesOfAccount), value))
                    throw new ArgumentException("Некорректный тип счета!");
                _account = value;
            }
        }

        public void Transfer(BankAccount bankAccount, decimal money)
        {
            if (bankAccount == this)
                throw new ArgumentException("Вы не можете перевести деньги на этот же счет!");
            if (bankAccount == null)
                throw new ArgumentNullException(nameof(bankAccount), "Счет не может быть пустым!");

            bankAccount.Withdraw(money);
            this.Deposit(money);

            Console.WriteLine($"Перевод {money} руб. выполнен успешно!");
        }

        private static int BankId()
        {
            return ++_bankId;
        }

        public decimal Withdraw(decimal value)
        {
            if (value > _balance)
                throw new ArgumentException("На счете недостаточно средств");
            if (value <= 0)
                throw new ArgumentException("Число не может быть отрицательным!");

            _balance -= value;
            BankTransaction bankTransaction = new BankTransaction(-value);
            _transactions.Enqueue(bankTransaction);

            return _balance;
        }

        public decimal Deposit(decimal value)
        {
            if (value <= 0)
                throw new ArgumentException("Число не может быть отрицательным!");

            _balance += value;
            BankTransaction bankTransaction = new BankTransaction(value);
            _transactions.Enqueue(bankTransaction);

            return _balance;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);

            using (StreamWriter file = new StreamWriter("Transactions.txt", true))
            {
                while (_transactions.Count > 0)
                {
                    BankTransaction item = _transactions.Dequeue();
                    file.WriteLine($"Номер счета: {BankNumber}, Дата: {item.Created}, Сумма: {item.Amount}");
                }
            }

            Console.WriteLine($"История транзакций счета {BankNumber} сохранена в файл Transactions.txt");
        }
    }
    #endregion

    internal static class BankHelp
    {
        public static string EnumName(TypesOfAccount account)
        {
            return account switch
            {
                TypesOfAccount.Current => "Текущий счет",
                TypesOfAccount.Savings => "Накопительный счет",
                _ => "Неизвестный тип счета!"
            };
        }
    }
}