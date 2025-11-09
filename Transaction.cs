using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp33
{
    internal interface Transaction
    {
        bool Deposit(double amount);  // Внести деньги
        bool Withdraw(double amount);
    }
}
