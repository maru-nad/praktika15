using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp33
{
    internal interface Transfer
    {
        bool TransferTo(Account targetAccount, double amount);
    }
}
