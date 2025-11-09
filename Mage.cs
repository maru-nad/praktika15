using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp32
{
    internal class Mage : Attack,Health
    {
        public string Name { get; }
        public Mage(string name)
        {
            Name = name;
        }
        public void Attack()
        {
            Console.WriteLine($"{Name} обрушивает на врага огненный шар!");
        }

        public void Heal()
        {
            Console.WriteLine($"{Name} накладывает исцеляющее заклинание.");
        }
    }
}
