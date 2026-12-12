using System.Net;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.Handlers
{
    public class StaticFileHandler : Handler
    {
        public static readonly string StaticRoot =
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "static"));

        public StaticFileHandler(string requestPrefix) : base(requestPrefix)
        {
        }

        public override void HandleRequest(HttpListenerContext context)
        {
            string? filePath = FindFile(GetRelativePath(context));

            if (filePath == null)
            {
                PassToSuccessor(context);
                return;
            }

            SendFile(context.Response, filePath);
            Console.WriteLine($"200 {context.Request.Url!.AbsolutePath}");
        }

        public static string? FindFile(string relativePath) => FindFile(StaticRoot, relativePath);
        public static string? FindFile(string staticRoot, string relativePath)
        {
            staticRoot = Path.GetFullPath(staticRoot);

            relativePath = relativePath.Replace('\\', '/').Trim('/');
            if (relativePath == "")
                relativePath = "index.html";

            var candidates = new List<string> { relativePath };
            if (!Path.HasExtension(relativePath))
                candidates.Add(relativePath + ".html");

            foreach (string candidate in candidates)
            {
                string full = Path.GetFullPath(Path.Combine(staticRoot, candidate));

                if (!full.StartsWith(staticRoot + Path.DirectorySeparatorChar))
                    return null;

                if (File.Exists(full))
                    return full;
            }

            if (!Directory.Exists(staticRoot))
                return null;

            foreach (string candidate in candidates)
            {
                string? found = Directory
                    .EnumerateFiles(staticRoot, "*", SearchOption.AllDirectories)
                    .FirstOrDefault(f =>
                    {
                        string rel = Path.GetRelativePath(staticRoot, f).Replace('\\', '/');
                        return rel.Equals(candidate, StringComparison.OrdinalIgnoreCase)
                               || rel.EndsWith("/" + candidate, StringComparison.OrdinalIgnoreCase);
                    });

                if (found != null)
                    return found;
            }

            return null;
        }

        private static void SendFile(HttpListenerResponse response, string filePath)
        {
            byte[] buffer = File.ReadAllBytes(filePath);

            response.StatusCode = 200;
            response.ContentType = MimeTypes.GetByExtension(Path.GetExtension(filePath));
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer);
            response.Close();
        }
    }
}
