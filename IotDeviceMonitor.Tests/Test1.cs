using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.Tests;

[TestClass]
public sealed class DeviceMonitorServiceTests
{
    // Isolate each test in a unique temp folder so parallel runs and file I/O do not collide
    private static (string DataPath, string LogPath, string Dir) CreateTempPaths()
    {
        string dir = Path.Combine(Path.GetTempPath(), "IoTDeviceMonitorTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return (Path.Combine(dir, "devices.json"), Path.Combine(dir, "audit.log"), dir);
    }

    [TestMethod]
    public void Add_DuplicateId_ReturnsFalse()
    {
        var (data, log, dir) = CreateTempPaths();
        try
        {
            var service = new DeviceMonitorService(data, log);
            var d1 = new NetworkDevice { Id = "DEV-1", Name = "Sensor 1", Status = DeviceStatus.Online };
            var d2 = new NetworkDevice { Id = "dev-1", Name = "Duplicate", Status = DeviceStatus.Offline }; // Mixed case tests ID deduplication

            Assert.IsTrue(service.Add(d1)); // First insert should succeed
            Assert.IsFalse(service.Add(d2)); // Second insert with same ID should be rejected
        }
        finally
        {
            Directory.Delete(dir, recursive: true); // Clean up temp artifacts even if an assertion fails
        }
    }

    [TestMethod]
    public void UpdateStatus_ExistingDevice_UpdatesStatusAndLastSeen()
    {
        var (data, log, dir) = CreateTempPaths();
        try
        {
            var service = new DeviceMonitorService(data, log);
            service.Add(new NetworkDevice { Id = "DEV-2", Name = "Gateway", Status = DeviceStatus.Online });
            var stamp = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc); // Fixed UTC timestamp for deterministic assertion

            bool updated = service.UpdateStatus("DEV-2", DeviceStatus.Maintenance, stamp);

            Assert.IsTrue(updated); // Confirm existing device was modified
            Assert.AreEqual(DeviceStatus.Maintenance, service.GetById("DEV-2")!.Status); // Verify enum state changed
            Assert.AreEqual(stamp, service.GetById("DEV-2")!.LastSeenUtc); // Verify explicit timestamp was stored
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [TestMethod]
    public void SaveAndLoad_RoundTripsDevices()
    {
        var (data, log, dir) = CreateTempPaths();
        try
        {
            var writer = new DeviceMonitorService(data, log);
            writer.Add(new NetworkDevice { Id = "DEV-3", Name = "Node", Status = DeviceStatus.Error });
            writer.Save(); // Flush in-memory device list to JSON disk file

            var reader = new DeviceMonitorService(data, log); // Separate instance verifies disk persistence, not memory
            reader.Load();

            Assert.AreEqual(1, reader.GetAll().Count); // Ensure single device survived serialization
            Assert.AreEqual("Node", reader.GetById("DEV-3")!.Name); // Confirm key fields match after reload
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}