using Classes_Laba11;
using BuildFactory;
namespace Laba11
{
    internal static class Laba11
    {
        private static void Main()
        {
            Task();
            Homework();
        }

        private static void Task()
        {
            Console.WriteLine("Упражнение 11");
            BankAccountFactory factory = new BankAccountFactory();

            int account1 = factory.CreateAccount();
            int account2 = factory.CreateAccount(9000m);
            int account3 = factory.CreateAccount(TypesOfAccount.Current);
            int account4 = factory.CreateAccount(3000m, TypesOfAccount.Savings);
            factory.PrintInfo();

            factory.CloseAccount(2);
            factory.CloseAccount(account3);
            factory.CloseAccount(5);
            factory.PrintInfo();
        }

        private static void Homework()
        {
            Console.WriteLine("Домашнее задание 11");
            House house1 = Creator.CreateBuild();
            House house2 = Creator.CreateBuild(30, 10, 200, 5);
            Creator.RemoveBuild(house1.BuildNumber);
        }

    }
}
