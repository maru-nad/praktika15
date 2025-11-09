using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp31
{
    internal class Laptop : Price
    {
        public string Model { get; }
        private double _price;

        public Laptop(string model,double price)
        {
            Model = model;
            _price = price;
        }

        public double GetPrice()
        {
            return _price;
        }

        public void DisplayInfo() 
        {
            Console.WriteLine($"Ноутбук: {Model}, Цена: {GetPrice():C}");
        }
    }
}
