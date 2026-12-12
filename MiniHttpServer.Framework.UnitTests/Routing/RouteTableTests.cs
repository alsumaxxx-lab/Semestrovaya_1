using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class RouteTableTests
{
    private static RouteTable CreateTable() =>
        new(new[] { typeof(SampleController), typeof(DemoController), typeof(PlainClass) });

    [TestMethod]
    public void Find_GetAttribute_ReturnsRouteForMethod()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("GET", "sample/list");
        Assert.IsNotNull(route);
        Assert.AreEqual(typeof(SampleController), route.ControllerType);
        Assert.AreEqual("List", route.Method.Name);
        Assert.AreEqual("GET", route.HttpMethod);
    }

    [TestMethod]
    public void Find_PostAttribute_ReturnsPostRoute()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("POST", "sample/save");
        Assert.IsNotNull(route);
        Assert.AreEqual("Save", route.Method.Name);
        Assert.AreEqual("POST", route.HttpMethod);
    }

    [TestMethod]
    public void Find_WrongHttpMethod_ReturnsNull()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("POST", "sample/list");
        Assert.IsNull(route);
    }

    [TestMethod]
    public void Routes_MethodWithBothAttributes_CreatesGetAndPostRoutes()
    {
        RouteTable table = CreateTable();
        var methods = table.Routes.Where(r => r.Key == "sample/both").Select(r => r.HttpMethod).OrderBy(m => m).ToList();
        CollectionAssert.AreEqual(new[] { "GET", "POST" }, methods);
    }

    [TestMethod]
    public void Find_MethodWithoutRouteAttribute_ReturnsNull()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("GET", "sample/NotARoute");
        Assert.IsNull(route);
    }

    [TestMethod]
    public void Routes_ClassWithoutControllerAttribute_IsIgnored()
    {
        RouteTable table = CreateTable();
        bool hasPlain = table.Routes.Any(r => r.ControllerType == typeof(PlainClass));
        Assert.IsFalse(hasPlain);
    }

    [TestMethod]
    public void Find_AttributeWithoutArguments_UsesClassAndMethodNames()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("GET", "demo/hello");
        Assert.IsNotNull(route);
        Assert.AreEqual("Hello", route.Method.Name);
    }

    [TestMethod]
    [DataRow("SAMPLE/LIST")]
    [DataRow("/sample/list")]
    [DataRow("sample/list/")]
    public void Find_PathVariants_IgnoresCaseAndOuterSlashes(string path)
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("GET", path);
        Assert.IsNotNull(route);
    }

    [TestMethod]
    public void Find_LowerCaseHttpMethod_ReturnsRoute()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("get", "sample/list");
        Assert.IsNotNull(route);
    }

    [TestMethod]
    public void Find_UnknownPath_ReturnsNull()
    {
        RouteTable table = CreateTable();
        Route? route = table.Find("GET", "nothing/here");
        Assert.IsNull(route);
    }
}
