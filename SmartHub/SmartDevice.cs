using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHub
{
    public abstract class SmartDevice
    {
        public string Name { get; set; } = string.Empty;
        public bool Status { get; set; }

        public void TurnON()
        {

        }
        public void TurnOFF()
        {

        }

        public abstract void ShowInfo();
        

        
    }



}
