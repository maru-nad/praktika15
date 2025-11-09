using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp30
{
    internal class Lamp:Switch,Level
    {
        private int _level;
        public void TurnOn()
        {
            _level = 100;
            Console.WriteLine("Лампа включена. Яркость: 100");
        }

        public void TurnOff()
        {
            _level = 0;
            Console.WriteLine("Лампа выключена.");
        }

        public void SetLevel(int level)
        {
          
                if (level < 0)
                {
                    _level = 0;
                }
                else if (level > 100)
                {
                    _level = 100;
                }
                else
                {
                    _level = level;
                }
                Console.WriteLine($"Уровень лампы установлен на: {_level}");
            }
        public void DisplayStatus()
        {
            Console.WriteLine($"Текущее состояние лампы: Яркость = {_level}");
        }
    }
}

