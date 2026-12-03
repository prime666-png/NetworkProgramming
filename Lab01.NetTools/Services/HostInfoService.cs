using System.Net;
using System.Net.Sockets;

namespace Lab01.NetTools.Services;

/// <summary>
/// Сервис получения имени текущего компьютера и локальных IP-адресов.
/// </summary>
public class HostInfoService
{
    public string GetHostName()
    {
        return Dns.GetHostName();
    }

    public async Task<IReadOnlyList<IPAddress>> GetLocalIpAddressesAsync()
    {
        string hostName = Dns.GetHostName();
        IPHostEntry hostEntry = await Dns.GetHostEntryAsync(hostName);
        return hostEntry.AddressList
            .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork || ip.AddressFamily == AddressFamily.InterNetworkV6)
            .ToList();
    }
}
