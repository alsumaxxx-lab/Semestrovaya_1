using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework;

public class HttpServer
{
    private readonly HttpListener server;
    private readonly string urlPrefix;
    private readonly Handler firstHandler;
    public HttpServer(Settings setting, IUserSessionService sessionService)
    {
        server = new HttpListener();

        string path = setting.Server.Path.Trim('/');
        string requestPrefix = path == "" ? "/" : $"/{path}/";

        urlPrefix = $"http://{setting.Server.Host}:{setting.Server.Port}{requestPrefix}";
        server.Prefixes.Add(urlPrefix);

        var controllerHandler = new ControllerHandler(requestPrefix, sessionService);
        var staticFileHandler = new StaticFileHandler(requestPrefix);
        controllerHandler.Successor = staticFileHandler;
        firstHandler = controllerHandler;
    }

    public void Start()
    {
        server.Start();
        _ = Listen();
    }

    public void Stop()
    {
        server.Stop();
        Console.WriteLine("Сервер завершил работу");
    }

    private async Task Listen()
    {
        while (server.IsListening)
        {
            try
            {
                var context = await server.GetContextAsync();
                _ = Task.Run(() => ProcessRequest(context));
            }
            catch (HttpListenerException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }
    }

    private void ProcessRequest(HttpListenerContext context)
    {
        try
        {
            firstHandler.HandleRequest(context);
        }
        catch (TemplateException ex)
        {
            Console.WriteLine(ex.Message);
            TrySendError(context, ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка обработки: " + ex);
            TrySendError(context, $"500 Internal Server Error\n{ex.GetType().Name}: {ex.Message}");
        }
    }

    private static void TrySendError(HttpListenerContext context, string message)
    {
        try
        {
            Handler.SendText(context.Response, 500, "<!doctype html><html lang=\"ru\"><meta charset=\"utf-8\"><title>Ошибка сервера</title><body><h1>Не удалось обработать запрос</h1><p>" + WebUtility.HtmlEncode(message) + "</p><p><a href=\"/connection/\">Вернуться на главную</a></p></body></html>", "text/html; charset=utf-8");
        }
        catch
        {
        }
    }
}
