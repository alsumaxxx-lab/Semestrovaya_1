using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;
[TestClass]
public class HtmlTemplateRendererErrorTests
{
    private readonly IHtmlTemplateRenderer _renderer = new HtmlTemplateRenderer();

    [TestMethod]
    public void RenderFromString_MissingEndif_ThrowsTemplateException()
    {
        string template = "<p>x</p>\n$if(IsActive)\n<p>y</p>";
        var model = new { IsActive = true };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "$endif");
        Assert.AreEqual(2, ex.Line);
    }

    [TestMethod]
    public void RenderFromString_MissingEndfor_ThrowsTemplateException()
    {
        string template = "$foreach(var i in Items)${i}";
        var model = new { Items = new[] { "a" } };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "$endfor");
    }

    [TestMethod]
    public void RenderFromString_UnknownProperty_ThrowsTemplateExceptionWithPropertyName()
    {
        string template = "первая строка\n${Nope}";
        var model = new { Name = "Alex" };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "Nope");
        Assert.AreEqual(2, ex.Line);
    }

    [TestMethod]
    public void RenderFromString_UnknownNestedProperty_ThrowsTemplateException()
    {
        var model = new { User = new { Name = "Alex" } };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString("${User.Age}", model));
        StringAssert.Contains(ex.Message, "Age");
    }

    [TestMethod]
    public void RenderFromString_InvalidForeachHeader_ThrowsTemplateException()
    {
        string template = "$foreach(item in Items)x$endfor";
        var model = new { Items = new[] { "a" } };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "$foreach");
    }

    [TestMethod]
    public void RenderFromString_ForeachOverNonCollection_ThrowsTemplateException()
    {
        string template = "$foreach(var i in Count)${i}$endfor";
        var model = new { Count = 5 };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "Count");
    }

    [TestMethod]
    public void RenderFromString_ElseWithoutIf_ThrowsTemplateException()
    {
        var model = new { A = true };
        Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString("x$else<b>y</b>", model));
    }

    [TestMethod]
    public void RenderFromString_EndifWithoutIf_ThrowsTemplateException()
    {
        var model = new { A = true };
        Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString("x$endif", model));
    }

    [TestMethod]
    public void RenderFromString_DuplicateElse_ThrowsTemplateException()
    {
        string template = "$if(A)1$else<i>2</i>$else<i>3</i>$endif";
        var model = new { A = true };
        Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
    }

    [TestMethod]
    public void RenderFromString_EndforClosesIf_ThrowsTemplateException()
    {
        string template = "$if(A)x$endfor";
        var model = new { A = true };
        var ex = Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString(template, model));
        StringAssert.Contains(ex.Message, "$endif");
    }

    [TestMethod]
    public void RenderFromString_InvalidExpression_ThrowsTemplateException()
    {
        var model = new { Name = "Alex" };
        Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderFromString("${Na me}", model));
    }
}
