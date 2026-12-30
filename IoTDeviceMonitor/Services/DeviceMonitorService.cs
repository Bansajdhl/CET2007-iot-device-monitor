using System.Text;
using System.Text.Json;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services
{
    public class DeviceMonitorService : IDeviceRepository
    {
        private readonly string _dataFilePath;
        private readonly string _logFilePath;
        private readonly List<NetworkDevice> _devices = [];

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public DeviceMonitorService(string dataFilePath, string logFilePath)
        {
            _dataFilePath = dataFilePath;
            _logFilePath = logFilePath;
        }

        public IReadOnlyList<NetworkDevice> GetAll() => _devices.AsReadOnly();

        public NetworkDevice? GetById(string deviceId) =>
            _devices.FirstOrDefault(d => string.Equals(d.Id, deviceId, StringComparison.OrdinalIgnoreCase));

        public bool Add(NetworkDevice device)
        {
            if (string.IsNullOrWhiteSpace(device.Id) || GetById(device.Id) is not null)
            {
                return false;
            }

            _devices.Add(device);
            AppendLog($"ADD {device.Id} ({device.Name}) status={device.Status}");
            return true;
        }

        public bool UpdateStatus(string deviceId, DeviceStatus newStatus, DateTime? lastSeenUtc = null)
        {
            var device = GetById(deviceId);
            if (device is null)
            {
                return false;
            }

            device.Status = newStatus;
            device.LastSeenUtc = lastSeenUtc ?? DateTime.UtcNow;
            AppendLog($"STATUS {device.Id} -> {newStatus}");
            return true;
        }
        public bool Remove(string deviceId)
        {
            var device = GetById(deviceId);
            if (device is null)
            {
                return false;
            }

            _devices.Remove(device);
            AppendLog($"REMOVE {device.Id}");
            return true;
        }

        public IReadOnlyList<NetworkDevice> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return GetAll();
            }

            return _devices
                .Where(d =>
                    d.Id.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    d.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    d.IPAddress.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    d.Location.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        public IReadOnlyList<NetworkDevice> GetSortedBy(string sortBy, bool descending = false)
        {
            IEnumerable<NetworkDevice> ordered = sortBy.Trim().ToLowerInvariant() switch
            {
                "name" => _devices.OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase),
                "status" => _devices.OrderBy(d => d.Status),
                "lastseen" => _devices.OrderBy(d => d.LastSeenUtc),
                _ => _devices.OrderBy(d => d.Id, StringComparer.OrdinalIgnoreCase)
            };

            return (descending ? ordered.Reverse() : ordered).ToList();
        }

        public void Load()
        {
            _devices.Clear();
            if (!File.Exists(_dataFilePath))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(_dataFilePath);
                var loaded = JsonSerializer.Deserialize<List<NetworkDevice>>(json, JsonOptions);
                if (loaded is not null)
                {
                    _devices.AddRange(loaded);
                }
            }
            catch (JsonException)
            {
                AppendLog($"WARN Malformed JSON in {_dataFilePath}; starting with empty device list.");
            }
        }

        public void Save()
        {
            string json = JsonSerializer.Serialize(_devices, JsonOptions);
            File.WriteAllText(_dataFilePath, json);
            AppendLog($"SAVE {_devices.Count} devices to {_dataFilePath}");
        }

        public void ExportReport(string outputPath)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"IoT Device Monitor Report (UTC): {DateTime.UtcNow:u}");
            sb.AppendLine($"Total Devices: {_devices.Count}");
            sb.AppendLine(new string('-', 60));

            foreach (var d in _devices)
            {
                sb.AppendLine(d.ToString());
            }

            File.WriteAllText(outputPath, sb.ToString());
            AppendLog($"EXPORT report to {outputPath}");
        }

        private void AppendLog(string message)
        {
            string line = $"{DateTime.UtcNow:u} | {message}{Environment.NewLine}";
            File.AppendAllText(_logFilePath, line);
        }
    }
}
