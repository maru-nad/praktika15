using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp31
{
    internal class Phone : Price, Warranty
    {
        public string Model { get; }
        private double _price;
        private int _warrantyMonths;

        public Phone(string model, double price, int warrantyMonths)
        {
            Model = model;
            _price = price;
            _warrantyMonths = warrantyMonths;
        }

        public double GetPrice()
        {
            return _price;
        }

        public int GetWarrantyPeriodMonths()
        {
            return _warrantyMonths;
        }

        public void DisplayInfo() 
        {
            Console.WriteLine($"Телефон: {Model}, Цена: {GetPrice():C}, Гарантия: {GetWarrantyPeriodMonths()} мес.");
        }
    }

}
