using System.Diagnostics;
using System.Net;

namespace Lab01.NetTools.Services;

/// <summary>
/// Сервис выполнения DNS-запросов по имени хоста с измерением времени отклика.
/// </summary>
public class DnsLookupService
{
    public async Task<(IPHostEntry? Entry, long ElapsedMs, string? Error)> ResolveHostAsync(string hostNameOrAddress)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            IPHostEntry entry = await Dns.GetHostEntryAsync(hostNameOrAddress);
            sw.Stop();
            return (entry, sw.ElapsedMilliseconds, null);
        }
        catch (Exception ex)
        {
            sw.Stop();
            return (null, sw.ElapsedMilliseconds, ex.Message);
        }
    }
}
