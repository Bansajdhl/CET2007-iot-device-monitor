using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor.Models
{
    public enum DeviceStatus
    {
        Unknown = 0,
        Online = 1,
        Offline = 2,
        Maintenance = 3,
        Error = 4
    }
}
