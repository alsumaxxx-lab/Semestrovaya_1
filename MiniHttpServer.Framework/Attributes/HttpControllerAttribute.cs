namespace MiniHttpServer.Framework.Attributes;
[AttributeUsage(AttributeTargets.Class)]
public class HttpControllerAttribute : Attribute
{
    public string? Name { get; }
    public HttpControllerAttribute(string? name = null) => Name = name;
}
[AttributeUsage(AttributeTargets.Class)]
public class ControllerAttribute : HttpControllerAttribute
{
    public ControllerAttribute(string? name = null) : base(name) { }
}
