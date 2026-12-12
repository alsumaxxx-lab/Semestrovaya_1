using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;
[TestClass]
public class HtmlTemplateRendererTddTests
{
    private readonly IHtmlTemplateRenderer _renderer = new HtmlTemplateRenderer();

    [TestMethod]
    public void RenderFromString_RawPlaceholder_DoesNotEncodeValue()
    {
        string template = "<div>${raw:Html}</div>";
        var model = new { Html = "<b>жирный</b>" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<div><b>жирный</b></div>", result);
    }

    [TestMethod]
    public void RenderFromString_PlainPlaceholder_StillEncodesValue()
    {
        string template = "<div>${Html}</div>";
        var model = new { Html = "<b>жирный</b>" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<div>&lt;b&gt;жирный&lt;/b&gt;</div>", result);
    }

    [TestMethod]
    public void RenderFromString_RawNestedProperty_DoesNotEncodeValue()
    {
        string template = "${raw:Page.Body}";
        var model = new { Page = new { Body = "<i>x</i>" } };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<i>x</i>", result);
    }
}
