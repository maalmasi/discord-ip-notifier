namespace Discord_Notifier.Model;

public class Config
{
    public string WebhookUrl { get; set; } = string.Empty;
    public string TargetWindowTitle { get; set; } = "Minecraft server";
    public bool UseIcanhazIp { get; set; } = true;
    public int Delay { get; set; }
}