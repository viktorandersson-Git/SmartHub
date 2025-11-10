using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SmartHub
{
    public class SmartThermostat : SmartDevice
    {
        public TempraturSensor Sensor { get; set; }
        public class TempraturSensor
        {
            public double Temp { get; set; }

            //private double _temp;
            //public double Temp
            //{
            //    get
            //    {
            //        return _temp;
            //    }
            //    set
            //    {
            //        _temp = value;
            //        if (_temp <= 0)
            //        {
            //            Console.WriteLine("Burr");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Feeling hot!");
            //        }

            //    }
            public TempraturSensor(double temp)
            {
                Temp = temp;
            }

        }



        public SmartThermostat(string name)
        {
            Name = name;
            Status = false;
            Sensor = new TempraturSensor(10);


        }



        public override void ShowInfo()
        {
            string onOff = Status ? "ON" : "OFF";
            Console.Write($"\nDevice: SmartThermostat\n" +
                $"Name: {Name}\n" +
                $"ON/OFF: {onOff}\n" +
                $"Temprature: {Sensor.Temp}, ");
            if (Sensor.Temp <= 0)
            {
                Console.Write("Burr");
            }
            else
            {
                Console.Write("Feeling hot!");
            }
        }
    }
}
