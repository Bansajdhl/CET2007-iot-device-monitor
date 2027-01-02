using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace IoTDeviceMonitor.Models
{
    //This class represents a single IoT/network device being monitored by the system.
    public class NetworkDevice
    {
        public string Id { get; set; } = string.Empty;  // Unique identifier used for lookups and deduplication
        public string Name { get; set; } = string.Empty;// Human-readable device label
        public string IPAddress { get; set; } = string.Empty;// Assigned IPv4/IPv6 address
        public DeviceStatus Status { get; set; } = DeviceStatus.Unknown;// Current operational state
        public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;// Timestamp of last recorded contact (UTC)
        public string Location { get; set; } = string.Empty;// Physical room, rack, or site name

        /// <summary>
        /// Formats key fields of the device for console output and debug.
        /// </summary>
        public override string ToString() =>
            $"Id: {Id}, Name: {Name}, IPAddress: {IPAddress}, Status: {Status}, LastSeenUtc: {LastSeenUtc}";
    }
}
