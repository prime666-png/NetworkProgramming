using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Lab01.NetTools.Services;

public record NetworkInterfaceInfo(
    string Name,
    string Description,
    string Type,
    string Status,
    string MacAddress,
    long SpeedMbps,
    List<string> IpAddresses);

/// <summary>
/// Сервис получения списка сетевых интерфейсов и их параметров.
/// </summary>
public class NetworkInterfaceService
{
    public List<NetworkInterfaceInfo> GetNetworkInterfaces()
    {
        var list = new List<NetworkInterfaceInfo>();
        NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();

        foreach (NetworkInterface nic in interfaces)
        {
            var ipProps = nic.GetIPProperties();
            var ips = ipProps.UnicastAddresses
                .Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork ||
                            u.Address.AddressFamily == AddressFamily.InterNetworkV6)
                .Select(u => $"{u.Address} (маска: {u.IPv4Mask})")
                .ToList();

            string mac = BitConverter.ToString(nic.GetPhysicalAddress().GetAddressBytes());
            if (string.IsNullOrEmpty(mac)) mac = "Н/Д";

            long speedMbps = nic.Speed > 0 ? nic.Speed / 1_000_000 : 0;

            list.Add(new NetworkInterfaceInfo(
                nic.Name,
                nic.Description,
                nic.NetworkInterfaceType.ToString(),
                nic.OperationalStatus.ToString(),
                mac,
                speedMbps,
                ips));
        }

        return list;
    }
}
