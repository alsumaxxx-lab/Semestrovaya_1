using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;
public sealed record HttpResponseData(int StatusCode, string ContentType, byte[] Body)
{
    public string BodyAsString => Encoding.UTF8.GetString(Body);

    public void WriteTo(HttpListenerResponse response)
    {
        response.StatusCode = StatusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = Body.Length;
        response.OutputStream.Write(Body);
    }
}
