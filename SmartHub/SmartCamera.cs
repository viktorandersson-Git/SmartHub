using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SmartHub
{
    internal class SmartCamera : SmartDevice
    {
        public SmartCamera(string name)
        {
            Name = name;
            Status = false;
        }

        public override void ShowInfo()
        {
            string onOff = Status ? "ON" : "OFF";
            Console.Write($"\nDevice: SmartThermostat\n" +
                $"Name: {Name}\n" +
                $"ON/OFF: {onOff}\n");
        }
    }
}
