using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;
internal sealed class FakeRenderer : IHtmlTemplateRenderer
{
    public string Output { get; set; } = "<p>fake</p>";
    public string? LastFilePath { get; private set; }
    public object? LastModel { get; private set; }
    public int Calls { get; private set; }
    public Exception? ThrowOnRender { get; set; }

    public string RenderFromString(string htmlTemplate, object dataModel) => Output;

    public string RenderFromFile(string filePath, object dataModel)
    {
        Calls++;
        LastFilePath = filePath;
        LastModel = dataModel;
        if (ThrowOnRender != null) throw ThrowOnRender;
        return Output;
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel) => Output;
}

[TestClass]
public class PageResultTests
{
    private static readonly string Root = Path.Combine(Path.GetTempPath(), "page-result-tests-root");

    [TestMethod]
    public void Execute_ValidTemplate_ReturnsRendererOutputAsHtml()
    {
        var renderer = new FakeRenderer { Output = "<h1>готово</h1>" };
        var page = new PageResult("User/Profile.html", new { Name = "Alex" }, renderer, Root);
        HttpResponseData response = page.Execute();
        Assert.AreEqual(200, response.StatusCode);
        Assert.AreEqual("text/html; charset=utf-8", response.ContentType);
        Assert.AreEqual("<h1>готово</h1>", response.BodyAsString);
    }

    [TestMethod]
    public void Execute_ValidTemplate_PassesFullTemplatePathAndModelToRenderer()
    {
        var renderer = new FakeRenderer();
        var model = new { Name = "Alex" };
        var page = new PageResult("User/Profile.html", model, renderer, Root);
        page.Execute();
        string expectedPath = Path.GetFullPath(Path.Combine(Root, "User", "Profile.html"));
        Assert.AreEqual(1, renderer.Calls);
        Assert.AreEqual(expectedPath, renderer.LastFilePath);
        Assert.AreSame(model, renderer.LastModel);
    }

    [TestMethod]
    public void Execute_PathOutsideTemplatesRoot_ThrowsAndDoesNotCallRenderer()
    {
        var renderer = new FakeRenderer();
        var page = new PageResult("../secret.html", new { }, renderer, Root);
        Assert.ThrowsExactly<InvalidOperationException>(() => page.Execute());
        Assert.AreEqual(0, renderer.Calls);
    }

    [TestMethod]
    public void Execute_RendererThrowsTemplateException_ExceptionPropagates()
    {
        var renderer = new FakeRenderer { ThrowOnRender = new TemplateException("boom", 3) };
        var page = new PageResult("a.html", new { }, renderer, Root);
        var ex = Assert.ThrowsExactly<TemplateException>(() => page.Execute());
        Assert.AreEqual(3, ex.Line);
    }
}
