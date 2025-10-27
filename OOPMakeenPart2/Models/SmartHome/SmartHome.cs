using OOPMakeenPart2.Models.SmartHome.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.SmartHome
{
    public class SmartHome
    {
        private List<Device> devices = new List<Device>();
        public void AddDevice(Device device)
        {
            devices.Add(device);
        }

       
      
      
        }
    }

