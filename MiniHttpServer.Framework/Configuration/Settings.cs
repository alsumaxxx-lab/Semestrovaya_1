namespace MiniHttpServer.Framework.Configuration;

public class Settings
{
    public Server Server { get; set; } = new();
    public static Settings Current { get; set; } = new();
}

public class Server
{
    public string Port { get; set; } = "7777";
    public string Host { get; set; } = "127.0.0.1";
    public string Path { get; set; } = "connection";
}
