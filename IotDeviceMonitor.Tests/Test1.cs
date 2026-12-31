using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.Tests;

[TestClass]
public sealed class DeviceMonitorServiceTests
{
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
            var d2 = new NetworkDevice { Id = "dev-1", Name = "Duplicate", Status = DeviceStatus.Offline };

            Assert.IsTrue(service.Add(d1));
            Assert.IsFalse(service.Add(d2));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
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
            var stamp = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            bool updated = service.UpdateStatus("DEV-2", DeviceStatus.Maintenance, stamp);

            Assert.IsTrue(updated);
            Assert.AreEqual(DeviceStatus.Maintenance, service.GetById("DEV-2")!.Status);
            Assert.AreEqual(stamp, service.GetById("DEV-2")!.LastSeenUtc);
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
            writer.Save();

            var reader = new DeviceMonitorService(data, log);
            reader.Load();

            Assert.AreEqual(1, reader.GetAll().Count);
            Assert.AreEqual("Node", reader.GetById("DEV-3")!.Name);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}