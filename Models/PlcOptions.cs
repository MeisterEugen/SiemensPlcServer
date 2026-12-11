namespace SiemensPlcServer.Models;

public sealed class PlcOptions
{
    public const string Section = "Plc";
    public string IpAddress { get; set; } = "192.168.100.215";

    public int Port {get; set;} = 443;
    public string Username { get; set; } = "admin";
    public string Password { get; set; } = "";
    public bool AcceptInvalidCertificate { get; set; } = true;
    public int RequestTimeoutSeconds { get; set; } = 10;
    public int KeepAliveSeconds { get; set; } = 30;
    public int MaxTagsPerBulk { get; set; } = 200;
    public int MaxExpandTags { get; set; } = 400;
    public string WriteApiKey { get; set; } = "";
    public List<string> WriteAllow { get; set; } = new();
    public List<PollGroupOptions> Groups { get; set; } = new();

    /// <summary>
    /// Хост[:порт] для ApiStandardServiceFactory — она сама добавит "https://".
    /// Понимает адрес со схемой, с уже указанным портом и IPv6.
    /// </summary>
    public string Endpoint
    {
        get
        {
            var host = (IpAddress ?? "").Trim();
            if (host.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) host = host[8..];
            else if (host.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) host = host[7..];
            host = host.TrimEnd('/');

            if (host.Length == 0)
                throw new InvalidOperationException("Plc:IpAddress не задан");
            if (Port is < 1 or > 65535)
                throw new InvalidOperationException($"Plc:Port = {Port} вне диапазона 1..65535");

            // IPv6 без скобок
            if (host.Count(c => c == ':') > 1 && !host.StartsWith('[')) host = $"[{host}]";

            // порт уже вписан в адрес — не дублируем
            var hasPort = host.StartsWith('[') ? host.Contains("]:") : host.Contains(':');

            return hasPort || Port == 443 ? host : $"{host}:{Port}";
        }
    }

}

public sealed class PollGroupOptions
{
    public string Name { get; set; } = "";
    public int PeriodMs { get; set; } = 1000;
    public bool Enabled { get; set; } = true;
    public List<string> Tags { get; set; } = new();
}

public sealed class TelemetryOptions
{
    public const string Section = "Telemetry";
    public bool Enabled { get; set; } = true;
    public string BindAddress { get; set; } = "0.0.0.0";
    public int Port { get; set; } = 50100;
    public int ExpectedLength { get; set; } = 512;
    public string LayoutFile { get; set; } = "Config/telemetry.layout.json";
    public int StaleAfterMs { get; set; } = 1000;
    public int BroadcastPeriodMs { get; set; } = 100;
    public bool ConfigurePlcOnStartup { get; set; } = true;
    public string ServerIp { get; set; } = "192.168.1.172";
    public int PlcInterface { get; set; } = 2;
    public int PeriodMs { get; set; } = 100;
}