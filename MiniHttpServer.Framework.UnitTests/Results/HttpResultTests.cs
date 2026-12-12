using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class HttpResultTests
{
    [TestMethod]
    public void JsonResult_Execute_ReturnsSerializedJson()
    {
        var result = new JsonResult(new { Name = "Alex", Age = 20 });
        HttpResponseData response = result.Execute();
        Assert.AreEqual(200, response.StatusCode);
        Assert.AreEqual("application/json; charset=utf-8", response.ContentType);
        Assert.AreEqual("{\"Name\":\"Alex\",\"Age\":20}", response.BodyAsString);
    }

    [TestMethod]
    public void JsonResult_Execute_SerializesCollections()
    {
        var result = new JsonResult(new[] { 1, 2, 3 });
        HttpResponseData response = result.Execute();
        Assert.AreEqual("[1,2,3]", response.BodyAsString);
    }

    [TestMethod]
    public void HtmlResult_Execute_ReturnsHtmlWithUtf8ContentType()
    {
        var result = new HtmlResult("<h1>Привет</h1>");
        HttpResponseData response = result.Execute();
        Assert.AreEqual(200, response.StatusCode);
        Assert.AreEqual("text/html; charset=utf-8", response.ContentType);
        Assert.AreEqual("<h1>Привет</h1>", response.BodyAsString);
    }

    [TestMethod]
    public void HtmlResult_Execute_EncodesBodyAsUtf8()
    {
        var result = new HtmlResult("Привет");
        HttpResponseData response = result.Execute();
        CollectionAssert.AreEqual(System.Text.Encoding.UTF8.GetBytes("Привет"), response.Body);
    }
}
