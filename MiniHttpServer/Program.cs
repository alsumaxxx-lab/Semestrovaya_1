using System.Text;
using System.Text.Json;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Services;

Console.OutputEncoding = Encoding.UTF8;
Settings setting = JsonSerializer.Deserialize<Settings>(File.ReadAllText("settings.json")) ?? new Settings();
setting.Server.Host = Environment.GetEnvironmentVariable("ORIS_HOST") ?? setting.Server.Host;
setting.Server.Port = Environment.GetEnvironmentVariable("ORIS_PORT") ?? setting.Server.Port;
Settings.Current = setting;

GameCardRepository.Initialize();

IUserSessionService sessions = new UserSessionService();
var server = new HttpServer(setting, sessions);
server.Start();
Console.WriteLine($"Сайт запущен: http://{setting.Server.Host}:{setting.Server.Port}/{setting.Server.Path}");
Console.WriteLine("Для остановки нажмите Enter.");
Console.ReadLine();
server.Stop();
