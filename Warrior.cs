using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp32
{
    internal class Warrior : Attack
    {
        public string Name { get; }
        public Warrior(string name)
        {
            Name = name;
        }

        public void Attack()
        {
            Console.WriteLine($"{Name} наносит мощный удар мечом!");
        }
    }
}
