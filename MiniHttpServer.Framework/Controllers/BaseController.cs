using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;
namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    protected IUserSessionService SessionService { get; private set; } = null!;
    public void Initialize(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        SessionService = sessionService ?? throw new ArgumentNullException(nameof(sessionService));
    }

    protected IHttpResult Page(string templatePath, object model) => new PageResult(templatePath, model);
    protected IHttpResult Json(object data, int statusCode = 200) => new JsonResult(data, statusCode);
    protected IHttpResult Html(string html, int statusCode = 200) => new HtmlResult(html, statusCode);
}
