using System.Collections.Specialized;
using System.Net;
using System.Reflection;
using System.Web;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.Handlers
{
    public class ControllerHandler : Handler
    {
        private readonly RouteTable _routes;
        private readonly IUserSessionService _sessionService;

        public ControllerHandler(string requestPrefix, IUserSessionService sessionService)
            : this(requestPrefix, RouteTable.FromAssembly(Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()), sessionService)
        {
        }

        public ControllerHandler(string requestPrefix, RouteTable routes, IUserSessionService sessionService)
            : base(requestPrefix)
        {
            _routes = routes;
            _sessionService = sessionService;
        }
        private bool IsAuthorized(HttpListenerContext context, Type controllerType, MethodInfo method)
        {
            string? sessionId = context.Request.Cookies[AuthenticationDefaults.SessionCookieName]?.Value;
            return AuthorizationChecker.IsAuthorized(_sessionService, controllerType, method, sessionId);
        }

        public override void HandleRequest(HttpListenerContext context)
        {
            string path = GetRelativePath(context).Trim('/');
            string httpMethod = context.Request.HttpMethod;

            Route? route = _routes.Find(httpMethod, path);
            if (route == null)
            {
                PassToSuccessor(context);
                return;
            }
            if (!IsAuthorized(context, route.ControllerType, route.Method))
            {
                SendText(context.Response, 401, "<!doctype html><html lang=\"ru\"><meta charset=\"utf-8\"><h1>Требуется вход администратора</h1><p><a href=\"/connection/admin/login\">Перейти ко входу</a></p><p><a href=\"/connection/\">На главную</a></p></html>", "text/html; charset=utf-8");
                return;
            }

            NameValueCollection query = HttpUtility.ParseQueryString(context.Request.Url!.Query);
            NameValueCollection form = new();

            if (httpMethod == "POST" && context.Request.HasEntityBody)
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                form = ParameterBinder.ParseBody(reader.ReadToEnd());
            }

            object?[] args;
            try
            {
                args = ParameterBinder.Bind(route.Method.GetParameters(), query, form);
            }
            catch (ParameterBindingException ex)
            {
                SendText(context.Response, 400, "<!doctype html><html lang=\"ru\"><meta charset=\"utf-8\"><h1>Проверьте введённые данные</h1><p>" + WebUtility.HtmlEncode(ex.Message) + "</p><p><a href=\"/connection/admin/dashboard\">Вернуться в панель</a></p><p><a href=\"/connection/\">На главную</a></p></html>", "text/html; charset=utf-8");
                return;
            }

            object controller = Activator.CreateInstance(route.ControllerType)!;

            if (controller is BaseController baseController)
                baseController.Initialize(context, _sessionService);
            else
                route.ControllerType.GetProperty("Context")?.SetValue(controller, context);

            try
            {
                object? returned = route.Method.Invoke(controller, args);
                IHttpResult? result = ActionResultResolver.Resolve(returned);
                result?.Execute().WriteTo(context.Response);
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                throw ex.InnerException;
            }
            context.Response.Close();

            Console.WriteLine($"200 {httpMethod} {context.Request.Url.AbsolutePath}");
        }
    }
}
