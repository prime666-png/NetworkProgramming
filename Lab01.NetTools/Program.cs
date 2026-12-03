using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Lab01.NetTools.Services;

namespace Lab01.NetTools;

internal class Program
{
    private static readonly HostInfoService HostInfo = new();
    private static readonly DnsLookupService DnsLookup = new();
    private static readonly PingService PingSvc = new();
    private static readonly NetworkInterfaceService NicService = new();
    private static readonly TcpProbeService TcpProbe = new();
    private static readonly HistoryLoggerService Logger = new("history.txt");

    private static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("============================================================");
        Console.WriteLine("   NetTools — Практическая работа №1 (Сетевые операции .NET)");
        Console.WriteLine("============================================================");

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("
Выберите пункт меню (0-8): ");
            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    await HandleGetHostNameAsync();
                    break;
                case "2":
                    await HandleGetLocalIpsAsync();
                    break;
                case "3":
                    await HandleDnsLookupAsync();
                    break;
                case "4":
                    await HandlePingHostAsync();
                    break;
                case "5":
                    await HandleGetNetworkInterfacesAsync();
                    break;
                case "6":
                    await HandleTcpProbeAsync();
                    break;
                case "7":
                    await HandleBatchPingFromFileAsync();
                    break;
                case "8":
                    await HandleShowHistoryAsync();
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("Завершение работы приложения NetTools.");
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню. Пожалуйста, введите число от 0 до 8.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("
--------------------------- МЕНЮ ---------------------------");
        Console.WriteLine("1. Получить имя текущего компьютера");
        Console.WriteLine("2. Получить список локальных IP-адресов");
        Console.WriteLine("3. Выполнить DNS-запрос по имени хоста");
        Console.WriteLine("4. Проверить доступность узла с помощью ICMP-пинга");
        Console.WriteLine("5. Получить список сетевых интерфейсов");
        Console.WriteLine("6. Проверить возможность TCP-подключения к хосту и порту");
        Console.WriteLine("7. [Доп.] Проверить несколько хостов из файла (hosts.txt)");
        Console.WriteLine("8. [Доп.] Просмотреть историю запросов (history.txt)");
        Console.WriteLine("0. Выход");
        Console.WriteLine("------------------------------------------------------------");
    }

    private static async Task HandleGetHostNameAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            string hostName = HostInfo.GetHostName();
            sw.Stop();
            Console.WriteLine($"
[Результат] Имя текущего компьютера: {hostName} (время: {sw.ElapsedMilliseconds} мс)");
            await Logger.LogAsync("Имя компьютера", hostName, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            Console.WriteLine($"[Ошибка] Не удалось получить имя компьютера: {ex.Message}");
        }
    }

    private static async Task HandleGetLocalIpsAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var ips = await HostInfo.GetLocalIpAddressesAsync();
            sw.Stop();

            Console.WriteLine($"
[Результат] Найдено локальных IP-адресов: {ips.Count} (время: {sw.ElapsedMilliseconds} мс)");
            foreach (var ip in ips)
            {
                string family = ip.AddressFamily == AddressFamily.InterNetwork ? "IPv4" : "IPv6";
                Console.WriteLine($"  - {ip} ({family})");
            }

            await Logger.LogAsync("Локальные IP-адреса", string.Join(", ", ips), sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            Console.WriteLine($"[Ошибка] Не удалось получить локальные IP-адреса: {ex.Message}");
        }
    }

    private static async Task HandleDnsLookupAsync()
    {
        Console.Write("Введите имя хоста или домен (например, google.com или localhost): ");
        string? host = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            Console.WriteLine("[Предупреждение] Имя хоста не может быть пустым.");
            return;
        }

        var (entry, elapsedMs, error) = await DnsLookup.ResolveHostAsync(host);
        if (error != null || entry == null)
        {
            Console.WriteLine($"[Ошибка DNS] Не удалось разрешить '{host}': {error} (время: {elapsedMs} мс)");
            await Logger.LogAsync($"DNS-запрос ({host})", $"Ошибка: {error}", elapsedMs);
            return;
        }

        Console.WriteLine($"
[Результат DNS] Каноническое имя: {entry.HostName} (время отклика: {elapsedMs} мс)");
        foreach (var ip in entry.AddressList)
        {
            string family = ip.AddressFamily == AddressFamily.InterNetwork ? "IPv4" : "IPv6";
            Console.WriteLine($"  - {ip} ({family})");
        }

        await Logger.LogAsync($"DNS-запрос ({host})", string.Join(", ", entry.AddressList.Select(a => a.ToString())), elapsedMs);
    }

    private static async Task HandlePingHostAsync()
    {
        Console.Write("Введите хост или IP-адрес для ICMP-пинга (например, 127.0.0.1 или ya.ru): ");
        string? host = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            Console.WriteLine("[Предупреждение] Хост не может быть пустым.");
            return;
        }

        var (reply, elapsedMs, error) = await PingSvc.PingHostAsync(host);
        if (error != null || reply == null)
        {
            Console.WriteLine($"[Ошибка Ping] Узел '{host}' недоступен: {error} (время: {elapsedMs} мс)");
            await Logger.LogAsync($"ICMP Ping ({host})", $"Ошибка: {error}", elapsedMs);
            return;
        }

        Console.WriteLine($"
[Результат Ping] Узел: {host}");
        Console.WriteLine($"  Статус:         {reply.Status}");
        if (reply.Status == System.Net.NetworkInformation.IPStatus.Success)
        {
            Console.WriteLine($"  Адрес ответа:   {reply.Address}");
            Console.WriteLine($"  Время отклика:  {reply.RoundtripTime} мс (общее время операции: {elapsedMs} мс)");
            Console.WriteLine($"  TTL:            {reply.Options?.Ttl}");
            Console.WriteLine($"  Размер буфера:  {reply.Buffer.Length} байт");
        }

        await Logger.LogAsync($"ICMP Ping ({host})", $"Статус={reply.Status}, RTT={reply.RoundtripTime} мс", elapsedMs);
    }

    private static async Task HandleGetNetworkInterfacesAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var interfaces = NicService.GetNetworkInterfaces();
            sw.Stop();

            Console.WriteLine($"
[Результат] Найдено сетевых интерфейсов: {interfaces.Count} (время: {sw.ElapsedMilliseconds} мс)");
            foreach (var nic in interfaces)
            {
                Console.WriteLine($"  * {nic.Name} [{nic.Status}]");
                Console.WriteLine($"    Описание:   {nic.Description}");
                Console.WriteLine($"    Тип:        {nic.Type} | MAC: {nic.MacAddress} | Скорость: {nic.SpeedMbps} Мбит/с");
                if (nic.IpAddresses.Count > 0)
                    Console.WriteLine($"    IP-адреса:  {string.Join("; ", nic.IpAddresses)}");
            }

            await Logger.LogAsync("Сетевые интерфейсы", $"Найдено интерфейсов: {interfaces.Count}", sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            Console.WriteLine($"[Ошибка] Не удалось получить список интерфейсов: {ex.Message}");
        }
    }

    private static async Task HandleTcpProbeAsync()
    {
        Console.Write("Введите имя хоста или IP-адрес (например, google.com или 127.0.0.1): ");
        string? host = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            Console.WriteLine("[Предупреждение] Хост не может быть пустым.");
            return;
        }

        Console.Write("Введите TCP-порт (например, 80 или 443): ");
        string? portStr = Console.ReadLine()?.Trim();
        if (!int.TryParse(portStr, out int port) || port is < 1 or > 65535)
        {
            Console.WriteLine("[Предупреждение] Некорректный номер порта (допустимо 1..65535).");
            return;
        }

        var (isConnected, remoteEp, elapsedMs, message) = await TcpProbe.ProbeAsync(host, port);
        Console.WriteLine($"
[Результат TCP-проверки] {host}:{port}");
        Console.WriteLine($"  Доступность:    {(isConnected ? "ДОСТУПЕН" : "НЕДОСТУПЕН")}");
        if (remoteEp != null)
            Console.WriteLine($"  Удалённый узел: {remoteEp}");
        Console.WriteLine($"  Время отклика:  {elapsedMs} мс");
        Console.WriteLine($"  Подробности:    {message}");

        await Logger.LogAsync($"TCP Probe ({host}:{port})", $"{message} ({elapsedMs} мс)", elapsedMs);
    }

    private static async Task HandleBatchPingFromFileAsync()
    {
        Console.Write("Введите путь к файлу со списком хостов (Enter для 'hosts.txt'): ");
        string? filePath = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(filePath))
            filePath = "hosts.txt";

        var sw = Stopwatch.StartNew();
        var results = await PingSvc.PingHostsFromFileAsync(filePath);
        sw.Stop();

        Console.WriteLine($"
[Пакетная проверка хостов из '{filePath}'] (общее время: {sw.ElapsedMilliseconds} мс)");
        foreach (var (host, status, rtt) in results)
        {
            Console.WriteLine($"  - {host,-20} | Статус: {status,-15} | Время отклика: {rtt} мс");
        }

        await Logger.LogAsync($"Пакетный Ping ({filePath})", $"Проверено узлов: {results.Count}", sw.ElapsedMilliseconds);
    }

    private static async Task HandleShowHistoryAsync()
    {
        string history = await Logger.ReadHistoryAsync();
        Console.WriteLine("
--- История выполненных запросов (history.txt) ---");
        Console.WriteLine(history);
    }
}
