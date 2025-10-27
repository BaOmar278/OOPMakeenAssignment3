using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.SmartHome.Devices
{
    public abstract class Device : ISmartHome
    {
        public string name { get; set; }
        private bool isOn;
        public void TurnOnDevice(string name)
        {
            isOn = true;
        }
        public void TurnOffDevice(string name)
        {
            isOn = false;
        }
        public void ShowDeviceStatus(string name)
        {
            if (isOn)
            {
                Console.WriteLine($" {name} is On");
            }
            else
            {
                Console.WriteLine($" {name} is Off");
            }
        }
    }
}
