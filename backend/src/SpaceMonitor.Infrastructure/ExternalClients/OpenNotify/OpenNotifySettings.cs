namespace SpaceMonitor.Infrastructure.ExternalClients.OpenNotify;

public class OpenNotifySettings
{
    public const string SectionName = "OpenNotify";

    public string BaseUrl { get; set; } = "http://api.open-notify.org";
}