using System.Reflection;

namespace MiniHttpServer.Framework.Results;
public static class ActionResultResolver
{
    public static IHttpResult? Resolve(object? returned)
    {
        if (returned is Task task)
        {
            task.GetAwaiter().GetResult();

            Type type = task.GetType();
            returned = type.IsGenericType
                ? type.GetProperty("Result", BindingFlags.Public | BindingFlags.Instance)?.GetValue(task)
                : null;
        }

        return returned as IHttpResult;
    }
}
