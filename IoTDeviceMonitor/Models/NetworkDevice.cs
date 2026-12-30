using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace IoTDeviceMonitor.Models
{
    public class NetworkDevice
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public DeviceStatus Status { get; set; } = DeviceStatus.Unknown;
        public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
        public string Location { get; set; } = string.Empty;

        public override string ToString() =>
            $"Id: {Id}, Name: {Name}, IPAddress: {IPAddress}, Status: {Status}, LastSeenUtc: {LastSeenUtc}";
    }
}
