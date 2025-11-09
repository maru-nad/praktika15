using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp29
{
    public class Robot : IWorkable, IChargeable
    {
        public string Name { get; }
        public int Energy { get; private set; } 

        public Robot(string Name, int Energy = 100)
        {
            this.Name = Name;
            if (Energy > 0 && Energy < 100)
            {
                this.Energy = Energy;
            }
            Console.WriteLine($"Робот {Name} создан с начальной энергией: {Energy}");
        }

        public void Work()
        {
            if (Energy == 0)
            {
                Console.WriteLine($"Робот '{Name}': Не могу работать, энергия на нуле!");
                return;
            }
            Energy = Math.Max(0, Energy - 20);
            Console.WriteLine($"Робот {Name} работает. Текущая энергия: {Energy}");
        }
        public void Charge()
        {
            Energy = Math.Min(100, Energy + 50);
            Console.WriteLine($"Робот {Name} заряжается. Текущая энергия: {Energy}");
        }

    }

}
