using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public class MimeTypesTests
{
    [TestMethod]
    [DataRow(".html", "text/html; charset=utf-8")]
    [DataRow(".css", "text/css; charset=utf-8")]
    [DataRow(".js", "text/javascript; charset=utf-8")]
    [DataRow(".json", "application/json")]
    [DataRow(".png", "image/png")]
    [DataRow(".jpg", "image/jpeg")]
    [DataRow(".jpeg", "image/jpeg")]
    [DataRow(".svg", "image/svg+xml")]
    [DataRow(".pdf", "application/pdf")]
    [DataRow(".zip", "application/zip")]
    public void GetByExtension_KnownExtension_ReturnsMimeType(string extension, string expected)
    {
        string result = MimeTypes.GetByExtension(extension);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetByExtension_UpperCaseExtension_IsCaseInsensitive()
    {
        string result = MimeTypes.GetByExtension(".CSS");
        Assert.AreEqual("text/css; charset=utf-8", result);
    }

    [TestMethod]
    public void GetByExtension_ExtensionWithoutDot_ReturnsMimeType()
    {
        string result = MimeTypes.GetByExtension("html");
        Assert.AreEqual("text/html; charset=utf-8", result);
    }

    [TestMethod]
    [DataRow(".unknown")]
    [DataRow("")]
    [DataRow("   ")]
    public void GetByExtension_UnknownOrEmpty_ReturnsOctetStream(string extension)
    {
        string result = MimeTypes.GetByExtension(extension);
        Assert.AreEqual(MimeTypes.Default, result);
    }

    [TestMethod]
    public void GetByExtension_Null_ReturnsOctetStream()
    {
        string result = MimeTypes.GetByExtension(null);
        Assert.AreEqual("application/octet-stream", result);
    }
}
