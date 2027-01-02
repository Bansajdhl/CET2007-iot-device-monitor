using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor.Models
{
    /// <summary>
    /// Represents the operational states that a monitored IoT/network device can be in.
    /// </summary>
    public enum DeviceStatus
    {
        Unknown = 0,  //Default state
        Online = 1,//Actively responding 
        Offline = 2, //Unreachable / disconnected
        Maintenance = 3, //Temporarily taken offline for servicing
        Error = 4 //Fault detected
    }
}
