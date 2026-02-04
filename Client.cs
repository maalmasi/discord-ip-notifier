using Discord_Notifier.Helper;
using Discord_Notifier.Model;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Discord_Notifier;

public class Client
{
    private readonly Config _config;

    public Client(Config config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    public async Task<bool> Send()
    {
        List<DesktopWindow> windows = WindowHelper.GetDesktopWindows();

        if (windows == null || !windows.Any(x => x.Title == _config.TargetWindowTitle))
        {
            Console.WriteLine("Target window not found. Skipping notification.");
            return true;
        }

        IPAddress? ip = null;
        if (_config.UseIcanhazIp)
        {
            ip = await GetExternalIpAddress();
        }

        var request = new Request { Content = ip?.ToString() ?? "no-ip" };

        using (var client = new HttpClient())
        {
            if (string.IsNullOrWhiteSpace(_config.WebhookUrl))
            {
                throw new InvalidOperationException("Webhook URL is not configured.");
            }

            HttpResponseMessage response = await client.PostAsync(
                _config.WebhookUrl,
                 new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode;
        }
    }

    public static async Task<IPAddress?> GetExternalIpAddress()
    {
        string externalIpString = (await new HttpClient().GetStringAsync("http://icanhazip.com"))
            .Replace("\r\n", "").Replace("\n", "").Trim();
        if (!IPAddress.TryParse(externalIpString, out IPAddress? ipAddress))
        {
            return null;
        }

        return ipAddress;
    }
}

