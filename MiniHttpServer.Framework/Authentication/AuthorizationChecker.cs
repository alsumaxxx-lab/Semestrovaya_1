using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Authentication;
public static class AuthorizationChecker
{
    public static bool RequiresAuthorization(Type controllerType, MethodInfo method)
    {
        ArgumentNullException.ThrowIfNull(controllerType);
        ArgumentNullException.ThrowIfNull(method);

        return controllerType.IsDefined(typeof(AuthorizeAttribute), inherit: true)
               || method.IsDefined(typeof(AuthorizeAttribute), inherit: true);
    }
    public static bool IsAuthorized(
        IUserSessionService sessionService,
        Type controllerType,
        MethodInfo method,
        string? sessionId)
    {
        ArgumentNullException.ThrowIfNull(sessionService);

        if (!RequiresAuthorization(controllerType, method))
            return true;

        return sessionService.GetUserId(sessionId).HasValue;
    }
}
