using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.SmartHome
{
    public interface ISmartHome
    {
        void TurnOnDevice(string deviceName);
        void TurnOffDevice(string deviceName);
        void ShowDeviceStatus(string deviceName);
    }
}
