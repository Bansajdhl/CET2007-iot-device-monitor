using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor;

internal static class Program
{
    private const string DataFile = "devices.json"; // Persisted device store in working directory
    private const string LogFile = "audit.log"; // Append-only action log

    private static void Main()
    {
        var service = new DeviceMonitorService(DataFile, LogFile);
        IDeviceRepository repo = service; // Program interacts through the repository abstraction
        service.Load(); // Restore saved devices before starting the menu loop

        while (true)
        {
            Console.WriteLine("\n=== IoT Device Monitor (CET2007) ===");
            Console.WriteLine("1. List all devices");
            Console.WriteLine("2. Add device");
            Console.WriteLine("3. Update device status");
            Console.WriteLine("4. Search devices");
            Console.WriteLine("5. Sort devices");
            Console.WriteLine("6. Export report");
            Console.WriteLine("7. Save & Exit");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    ListDevices(repo);
                    break;
                case "2":
                    AddDevice(repo);
                    break;
                case "3":
                    UpdateStatus(repo);
                    break;
                case "4":
                    SearchDevices(repo);
                    break;
                case "5":
                    SortDevices(repo);
                    break;
                case "6":
                    service.ExportReport("device-report.txt"); // Uses service-only export outside IDeviceRepository
                    Console.WriteLine("Report exported to device-report.txt.");
                    break;
                case "7":
                    service.Save(); // Flush changes to JSON before exiting
                    Console.WriteLine("Saved. Goodbye.");
                    return;
                default:
                    Console.WriteLine("Invalid option. Try 1-7.");
                    break;
            }
        }
    }

    private static void ListDevices(IDeviceRepository repo)
    {
        var devices = repo.GetAll();
        if (devices.Count == 0)
        {
            Console.WriteLine("No devices registered.");
            return;
        }

        foreach (var d in devices)
        {
            Console.WriteLine($"{d.Id} | {d.Name} | {d.Status} | LastSeenUtc: {d.LastSeenUtc:u}");
        }
    }

    private static void AddDevice(IDeviceRepository repo)
    {
        Console.Write("Device ID: ");
        string id = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Device Name: ");
        string name = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("ID and Name are required.");
            return;
        }

        var device = new NetworkDevice
        {
            Id = id,
            Name = name,
            Status = DeviceStatus.Online,
            LastSeenUtc = DateTime.UtcNow
        };

        Console.WriteLine(repo.Add(device) ? "Device added." : "Duplicate ID or invalid device.");
    }

    private static void UpdateStatus(IDeviceRepository repo)
    {
        Console.Write("Device ID: ");
        string id = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("New Status (Unknown, Online, Offline, Maintenance, Error): ");
        string raw = Console.ReadLine()?.Trim() ?? string.Empty;

        // Accept case-insensitive enum names from console input
        if (!Enum.TryParse<DeviceStatus>(raw, ignoreCase: true, out var status))
        {
            Console.WriteLine("Invalid status.");
            return;
        }

        Console.WriteLine(repo.UpdateStatus(id, status, DateTime.UtcNow)
            ? "Status updated."
            : "Device not found.");
    }

    private static void SearchDevices(IDeviceRepository repo)
    {
        Console.Write("Search query: ");
        string query = Console.ReadLine()?.Trim() ?? string.Empty;
        foreach (var d in repo.Search(query))
        {
            Console.WriteLine($"{d.Id} | {d.Name} | {d.Status}");
        }
    }

    private static void SortDevices(IDeviceRepository repo)
    {
        Console.Write("Sort by (id, name, status, lastseen): ");
        string field = Console.ReadLine()?.Trim() ?? "id";
        foreach (var d in repo.GetSortedBy(field))
        {
            Console.WriteLine($"{d.Id} | {d.Name} | {d.Status} | {d.LastSeenUtc:u}");
        }
    }
}