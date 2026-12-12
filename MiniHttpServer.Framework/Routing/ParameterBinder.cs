using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Web;

namespace MiniHttpServer.Framework.Routing;
public class ParameterBindingException : Exception
{
    public string ParameterName { get; }

    public ParameterBindingException(string parameterName, string message) : base(message)
    {
        ParameterName = parameterName;
    }
}
public static class ParameterBinder
{
    public static NameValueCollection ParseBody(string? body) =>
        string.IsNullOrEmpty(body) ? new NameValueCollection() : HttpUtility.ParseQueryString(body);
    public static object?[] Bind(ParameterInfo[] parameters, NameValueCollection query, NameValueCollection form)
    {
        var args = new object?[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo p = parameters[i];
            string? raw = p.Name == null ? null : (form[p.Name] ?? query[p.Name]);

            if (raw == null)
            {
                args[i] = p.HasDefaultValue
                    ? p.DefaultValue
                    : (p.ParameterType.IsValueType && Nullable.GetUnderlyingType(p.ParameterType) == null
                        ? Activator.CreateInstance(p.ParameterType)
                        : null);
                continue;
            }

            args[i] = ConvertValue(raw, p.ParameterType, p.Name ?? "");
        }

        return args;
    }

    public static object? ConvertValue(string value, Type targetType, string parameterName)
    {
        Type type = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (type == typeof(string))
            return value;

        try
        {
            if (type.IsEnum)
            {
                if (Enum.TryParse(type, value, true, out object? e) && Enum.IsDefined(type, e!))
                    return e;
                throw new FormatException();
            }

            return System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            throw new ParameterBindingException(parameterName,
                $"Параметр '{parameterName}': значение '{value}' нельзя преобразовать в {type.Name}");
        }
    }
}
