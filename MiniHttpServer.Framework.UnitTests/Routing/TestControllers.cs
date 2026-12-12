using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[HttpController("sample")]
public class SampleController
{
    [Get("list")] public void List() { }
    [Post("save")] public void Save() { }
    [Get("both")] [Post("both")] public void Both() { }
    public void NotARoute() { }
}

[Controller]
public class DemoController
{
    [Get] public void Hello() { }
    [Post] public void Submit() { }
}
public class PlainClass
{
    [Get("x")] public void X() { }
}
