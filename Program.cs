using Discord_Notifier;
using Discord_Notifier.Model;
using System.Text.Json;

string configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
if (!File.Exists(configFile))
{
    Console.Error.WriteLine($"Configuration file not found: {configFile}");
    return;
}

string json = await File.ReadAllTextAsync(configFile);
var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip };
Config config = JsonSerializer.Deserialize<Config>(json, options) ?? throw new InvalidOperationException("Failed to deserialize configuration.");

var client = new Client(config);
//await client.Send();

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    while (!cts.IsCancellationRequested)
    {
        try
        {
            await client.Send();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Send failed: {ex}");
        }

        await Task.Delay(TimeSpan.FromSeconds(config.Delay), cts.Token);
    }
}
catch (OperationCanceledException) { }