using System.Diagnostics;
using System.Net.NetworkInformation;

namespace Lab01.NetTools.Services;

/// <summary>
/// Сервис проверки доступности узла с помощью ICMP-пинга и пакетной проверки хостов из файла.
/// </summary>
public class PingService
{
    public async Task<(PingReply? Reply, long ElapsedMs, string? Error)> PingHostAsync(string host, int timeoutMs = 3000)
    {
        using var ping = new Ping();
        var sw = Stopwatch.StartNew();
        try
        {
            PingReply reply = await ping.SendPingAsync(host, timeoutMs);
            sw.Stop();
            return (reply, sw.ElapsedMilliseconds, null);
        }
        catch (Exception ex)
        {
            sw.Stop();
            return (null, sw.ElapsedMilliseconds, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<List<(string Host, string Status, long RoundtripMs)>> PingHostsFromFileAsync(string filePath)
    {
        var results = new List<(string Host, string Status, long RoundtripMs)>();

        if (!File.Exists(filePath))
        {
            await File.WriteAllLinesAsync(filePath, new[] { "localhost", "127.0.0.1", "google.com", "github.com" });
        }

        string[] lines = await File.ReadAllLinesAsync(filePath);
        foreach (string rawLine in lines)
        {
            string host = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(host) || host.StartsWith('#'))
                continue;

            var (reply, elapsedMs, error) = await PingHostAsync(host);
            if (error != null)
            {
                results.Add((host, $"Ошибка: {error}", elapsedMs));
            }
            else if (reply != null)
            {
                results.Add((host, reply.Status.ToString(), reply.RoundtripTime));
            }
        }

        return results;
    }
}
