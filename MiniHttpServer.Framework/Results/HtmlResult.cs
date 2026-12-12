using System.Text;
namespace MiniHttpServer.Framework.Results;

public class HtmlResult : IHttpResult
{
    private readonly string _html;
    private readonly int _statusCode;

    public HtmlResult(string html, int statusCode = 200)
    {
        _html = html;
        _statusCode = statusCode;
    }

    public HttpResponseData Execute() =>
        new(_statusCode, "text/html; charset=utf-8", Encoding.UTF8.GetBytes(_html));
}
