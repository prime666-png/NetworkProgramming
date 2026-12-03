using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Lab01.NetTools.Services;

/// <summary>
/// Сервис проверки возможности TCP-подключения к указанному хосту и порту с измерением времени отклика.
/// </summary>
public class TcpProbeService
{
    public async Task<(bool IsConnected, IPEndPoint? RemoteEndPoint, long ElapsedMs, string Message)> ProbeAsync(
        string host, int port, int timeoutMs = 3000)
    {
        using var client = new TcpClient();
        using var cts = new CancellationTokenSource(timeoutMs);
        var sw = Stopwatch.StartNew();

        try
        {
            await client.ConnectAsync(host, port, cts.Token);
            sw.Stop();
            var remoteEp = client.Client.RemoteEndPoint as IPEndPoint;
            return (true, remoteEp, sw.ElapsedMilliseconds, "Подключение успешно установлено");
        }
        catch (OperationCanceledException)
        {
            sw.Stop();
            return (false, null, sw.ElapsedMilliseconds, $"Превышен тайм-аут подключения ({timeoutMs} мс)");
        }
        catch (SocketException ex)
        {
            sw.Stop();
            return (false, null, sw.ElapsedMilliseconds, $"Ошибка сокета ({ex.SocketErrorCode}): {ex.Message}");
        }
        catch (Exception ex)
        {
            sw.Stop();
            return (false, null, sw.ElapsedMilliseconds, $"Ошибка: {ex.Message}");
        }
    }
}
