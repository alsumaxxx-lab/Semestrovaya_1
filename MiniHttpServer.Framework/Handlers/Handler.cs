using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Handlers
{
    public abstract class Handler
    {
        protected readonly string RequestPrefix;

        public Handler? Successor { get; set; }

        protected Handler(string requestPrefix) => RequestPrefix = requestPrefix;

        public abstract void HandleRequest(HttpListenerContext context);
        protected void PassToSuccessor(HttpListenerContext context)
        {
            if (Successor != null)
                Successor.HandleRequest(context);
            else
                HandleNotFound(context);
        }
        protected virtual void HandleNotFound(HttpListenerContext context)
        {
            string pagePath = Path.Combine(StaticFileHandler.StaticRoot, "404.html");
            string html = File.Exists(pagePath)
                ? File.ReadAllText(pagePath, Encoding.UTF8)
                : "<!doctype html><html lang=\"ru\"><meta charset=\"utf-8\"><title>404</title><h1>Страница не найдена</h1>";

            string siteRoot = RequestPrefix.TrimEnd('/') + "/";
            html = html.Replace("href=\"index.html\"", $"href=\"{siteRoot}\"")
                       .Replace("src=\"img/", $"src=\"{siteRoot}img/")
                       .Replace("href=\"img/", $"href=\"{siteRoot}img/")
                       .Replace("href=\"css/", $"href=\"{siteRoot}css/")
                       .Replace("src=\"js/", $"src=\"{siteRoot}js/")
                       .Replace("href=\"rules.html\"", $"href=\"{siteRoot}rules.html\"")
                       .Replace("href=\"cards.html\"", $"href=\"{siteRoot}cards.html\"")
                       .Replace("href=\"components.html\"", $"href=\"{siteRoot}components.html\"")
                       .Replace("action=\"cards.html\"", $"action=\"{siteRoot}cards.html\"")
                       .Replace("data-root=\"\"", $"data-root=\"{siteRoot}\"");

            SendText(context.Response, 404, html, "text/html; charset=utf-8");
        }

        protected string GetRelativePath(HttpListenerContext context) =>
            GetRelativePath(context.Request.Url!.AbsolutePath, RequestPrefix);
        public static string GetRelativePath(string absolutePath, string requestPrefix)
        {
            string path = Uri.UnescapeDataString(absolutePath);

            if (path.StartsWith(requestPrefix, StringComparison.OrdinalIgnoreCase))
                path = path.Substring(requestPrefix.Length);

            return path.TrimStart('/');
        }

        public static void SendText(HttpListenerResponse response, int statusCode, string text,
            string contentType = "text/plain; charset=utf-8")
        {
            byte[] buffer = Encoding.UTF8.GetBytes(text);

            response.StatusCode = statusCode;
            response.ContentType = contentType;
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer);
            response.Close();

            Console.WriteLine(statusCode);
        }
    }
}
