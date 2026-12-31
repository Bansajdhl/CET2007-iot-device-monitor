using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;
/// <summary>
/// This defines the storage and query interface for managed network devices.
/// </summary>
public interface IDeviceRepository
{
    IReadOnlyList<NetworkDevice> GetAll(); //Returns all tracked devices
    NetworkDevice? GetById(string deviceId); //Looks up a single device by ID
    bool Add(NetworkDevice device); //Rejects duplicate or invalid IDs
    bool UpdateStatus(string deviceId, DeviceStatus newStatus, DateTime? lastSeenUtc = null); //Updates state + timestamp
    bool Remove(string deviceId); //Deletes matching device if present
    IReadOnlyList<NetworkDevice> Search(string query); //Filters by matching text
    IReadOnlyList<NetworkDevice> GetSortedBy(string sortBy, bool descending = false); //Orders results
}