using System.Text;
using System.Text.Json;
namespace MiniHttpServer.Framework.Results;

public class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data;
        _statusCode = statusCode;
    }

    public HttpResponseData Execute() =>
        new(_statusCode, "application/json; charset=utf-8", Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_data)));
}
