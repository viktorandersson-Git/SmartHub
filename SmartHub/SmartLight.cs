using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHub
{
    internal class SmartLight : SmartDevice
    {
        public SmartLight(string name)
        {
            Name = name;
            Status = false;
        }

        public override void ShowInfo()
        {
            string onOff = Status ? "ON" : "OFF";
            Console.WriteLine($"\nDevice: SmartLight\n" +
                $"Name: {Name}\n" +
                $"ON/OFF: {onOff}");
        }
    }
}
