using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class ResultStatusCodeTests
{
    [TestMethod]
    public void JsonResult_WithStatusCode_ReturnsThatStatus()
    {
        var result = new JsonResult(new { Success = false }, 401);
        HttpResponseData response = result.Execute();
        Assert.AreEqual(401, response.StatusCode);
        Assert.AreEqual("{\"Success\":false}", response.BodyAsString);
    }

    [TestMethod]
    public void JsonResult_WithoutStatusCode_Returns200()
    {
        HttpResponseData response = new JsonResult(new { A = 1 }).Execute();
        Assert.AreEqual(200, response.StatusCode);
    }

    [TestMethod]
    public void HtmlResult_WithStatusCode_ReturnsThatStatus()
    {
        HttpResponseData response = new HtmlResult("<p>нет</p>", 403).Execute();
        Assert.AreEqual(403, response.StatusCode);
    }
}
