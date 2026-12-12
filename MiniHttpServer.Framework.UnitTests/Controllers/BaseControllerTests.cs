using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Controllers;

[TestClass]
public class BaseControllerTests
{
    private sealed class TestController : BaseController
    {
        public IHttpResult CallPage() => Page("a.html", new { });
        public IHttpResult CallJson() => Json(new { A = 1 });
        public IHttpResult CallHtml() => Html("<p>x</p>");
    }

    [TestMethod]
    public void Page_ReturnsPageResult()
    {
        var controller = new TestController();
        IHttpResult result = controller.CallPage();
        Assert.IsInstanceOfType<PageResult>(result);
    }

    [TestMethod]
    public void Json_ReturnsJsonResultWithSerializedBody()
    {
        var controller = new TestController();
        IHttpResult result = controller.CallJson();
        Assert.IsInstanceOfType<JsonResult>(result);
        Assert.AreEqual("{\"A\":1}", result.Execute().BodyAsString);
    }

    [TestMethod]
    public void Html_ReturnsHtmlResultWithGivenMarkup()
    {
        var controller = new TestController();
        IHttpResult result = controller.CallHtml();
        Assert.IsInstanceOfType<HtmlResult>(result);
        Assert.AreEqual("<p>x</p>", result.Execute().BodyAsString);
    }
}
