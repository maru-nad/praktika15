using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp33
{
    internal class Account : Transaction, Transfer
    {
        public string AccountNumber { get; }
        public double Balance { get; private set; }

        // Конструктор
        public Account(string accountNumber, double Balance = 0)
        {
            AccountNumber = accountNumber;
           
            Balance = Math.Max(0, Balance);
            Console.WriteLine($"Счет {AccountNumber} создан. Баланс: {Balance:C}");
        }

        public bool Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Внесено: {amount:C} на счет {AccountNumber}. Новый баланс: {Balance:C}");
                return true;
            }
            else
            {
                Console.WriteLine($"Ошибка: Сумма внесения ({amount:C}) должна быть больше нуля.");
                return false;
            }
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма снятия ({amount:C}) должна быть больше нуля.");
                return false;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Снято: {amount:C} со счета {AccountNumber}. Новый баланс: {Balance:C}");
                return true;
            }
            else
            {
                Console.WriteLine($"Ошибка: Недостаточно средств на счете {AccountNumber}. Требуется {amount:C}, доступно {Balance:C}.");
                return false;
            }
        }

        public bool TransferTo(Account targetAccount, double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка перевода: Сумма ({amount:C}) должна быть больше нуля.");
                return false;
            }
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка перевода: Целевой счет не указан.");
                return false;
            }
            if (targetAccount == this)
            {
                Console.WriteLine("Ошибка перевода: Нельзя перевести деньги на тот же счет.");
                return false;
            }

            if (Withdraw(amount))
            {
                targetAccount.Deposit(amount);
                Console.WriteLine($"Перевод {amount:C} со счета {AccountNumber} на счет {targetAccount.AccountNumber} успешно завершен.");
                return true;
            }
            else
            {
                Console.WriteLine($"Перевод {amount:C} со счета {AccountNumber} на счет {targetAccount.AccountNumber} не удался.");
                return false;
            }
        }
    }
}
