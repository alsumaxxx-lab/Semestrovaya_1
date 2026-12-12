using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing;

public sealed record Route(string Key, string HttpMethod, Type ControllerType, MethodInfo Method);
public class RouteTable
{
    private readonly List<Route> _routes = new();

    public IReadOnlyList<Route> Routes => _routes;

    public RouteTable(IEnumerable<Type> types)
    {
        foreach (Type type in types)
        {
            var controllerAttr = type.GetCustomAttribute<HttpControllerAttribute>();
            if (controllerAttr == null) continue;

            string controllerName = GetControllerName(type, controllerAttr);

            foreach (MethodInfo method in type.GetMethods(
                         BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var get = method.GetCustomAttribute<GetAttribute>();
                if (get != null)
                    _routes.Add(new Route($"{controllerName}/{get.Route ?? method.Name}", "GET", type, method));

                var post = method.GetCustomAttribute<PostAttribute>();
                if (post != null)
                    _routes.Add(new Route($"{controllerName}/{post.Route ?? method.Name}", "POST", type, method));
            }
        }
    }

    public static RouteTable FromAssembly(Assembly assembly) => new(assembly.GetTypes());
    public static string GetControllerName(Type type, HttpControllerAttribute attribute) =>
        attribute.Name
        ?? (type.Name.EndsWith("Controller", StringComparison.Ordinal) && type.Name.Length > "Controller".Length
            ? type.Name[..^"Controller".Length]
            : type.Name);
    public Route? Find(string httpMethod, string path)
    {
        path = path.Trim('/');
        return _routes.FirstOrDefault(r =>
            r.HttpMethod.Equals(httpMethod, StringComparison.OrdinalIgnoreCase) &&
            r.Key.Equals(path, StringComparison.OrdinalIgnoreCase));
    }
}
