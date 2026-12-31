using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

public interface IDeviceRepository
{
    IReadOnlyList<NetworkDevice> GetAll();
    NetworkDevice? GetById(string deviceId);
    bool Add(NetworkDevice device);
    bool UpdateStatus(string deviceId, DeviceStatus newStatus, DateTime? lastSeenUtc = null);
    bool Remove(string deviceId);
    IReadOnlyList<NetworkDevice> Search(string query);
    IReadOnlyList<NetworkDevice> GetSortedBy(string sortBy, bool descending = false);
}