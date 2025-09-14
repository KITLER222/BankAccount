using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount bankAccount = new BankAccount();

            Console.WriteLine("Введите имя владельца:");
            bankAccount.Owner = Console.ReadLine();

            Console.Write("Введите сумму депозита:");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            bankAccount.Deposit(depositAmount);

            Console.Write("Введите сумму снятия:");
            decimal withdrawAmount = decimal.Parse(Console.ReadLine());
            bankAccount.Withdraw(withdrawAmount);

            Console.WriteLine($"Текущий баланс: {bankAccount.GetBalance()}");
        }
    }
}
