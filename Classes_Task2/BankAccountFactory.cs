using System;
using System.Collections;

namespace Classes_Laba11
{
    public class BankAccountFactory
    {
        private Hashtable _accounts = new Hashtable();

        #region Создание счета (перегрузка)
        public int CreateAccount()
        {
            return AddAccount(new BankAccount()); 
        }

        public int CreateAccount(decimal balance)
        {
            return AddAccount(new BankAccount(balance)); 
        }

        public int CreateAccount(TypesOfAccount account)
        {
            return AddAccount(new BankAccount(account));
        }

        public int CreateAccount(decimal balance, TypesOfAccount account)
        {
            return AddAccount(new BankAccount(balance, account)); 
        }

        /// <summary>
        /// Кладет счет в хеш-таблицу и возвращает его номер
        /// </summary>
        private int AddAccount(BankAccount bankAccount)
        {
            _accounts.Add(bankAccount.BankNumber, bankAccount);
            return bankAccount.BankNumber;
        }
        #endregion
        #region Получить счет по номеру
        public BankAccount GetAccount(int bankNumber)
        {
            if (_accounts[bankNumber] is not BankAccount account)
                throw new ArgumentException($"Счет {bankNumber} не найден!");
            return account;
        }
        #endregion
        #region Закрыть счет 
        public void CloseAccount(int bankNumber)
        {
            if (_accounts.ContainsKey(bankNumber))
            {
                _accounts.Remove(bankNumber);
                Console.WriteLine($"Счет {bankNumber} успешно закрыт.");
            }
            else
            {
                Console.WriteLine($"Счет {bankNumber} не найден!");
            }
        }
        #endregion
        #region Вывести все открытые счета 
        public void PrintInfo()
        {
            Console.WriteLine("Список всех открытых счетов (на данный момент):");
            foreach (DictionaryEntry item in _accounts)
            {
                Console.WriteLine(item.Value);
            }
            Console.WriteLine();
        }
        #endregion
    }
}
