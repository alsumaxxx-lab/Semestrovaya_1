using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;
[TestClass]
public class HtmlTemplateRendererFileTests
{
    private readonly IHtmlTemplateRenderer _renderer = new HtmlTemplateRenderer();
    private string _dir = null!;

    [TestInitialize]
    public void CreateTempDirectory()
    {
        _dir = Path.Combine(Path.GetTempPath(), "tpl-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TestCleanup]
    public void DeleteTempDirectory()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, recursive: true);
    }

    [TestMethod]
    public void RenderFromFile_ExistingTemplate_ReturnsRenderedHtml()
    {
        string input = Path.Combine(_dir, "in.html");
        File.WriteAllText(input, "<h1>Привет, ${Name}!</h1>");
        var model = new { Name = "Алсу" };
        string result = _renderer.RenderFromFile(input, model);
        Assert.AreEqual("<h1>Привет, Алсу!</h1>", result);
    }

    [TestMethod]
    public void RenderFromFile_MissingFile_ThrowsFileNotFoundException()
    {
        string missing = Path.Combine(_dir, "missing.html");
        Assert.ThrowsExactly<FileNotFoundException>(() => _renderer.RenderFromFile(missing, new { }));
    }

    [TestMethod]
    public void RenderToFile_ValidTemplate_WritesResultToFileAndReturnsIt()
    {
        string input = Path.Combine(_dir, "in.html");
        string output = Path.Combine(_dir, "out.html");
        File.WriteAllText(input, "<p>${Name}</p>");
        var model = new { Name = "Alex" };
        string returned = _renderer.RenderToFile(input, output, model);
        Assert.AreEqual("<p>Alex</p>", returned);
        Assert.IsTrue(File.Exists(output));
        Assert.AreEqual("<p>Alex</p>", File.ReadAllText(output));
    }

    [TestMethod]
    public void RenderToFile_InvalidTemplate_DoesNotCreateOutputFile()
    {
        string input = Path.Combine(_dir, "in.html");
        string output = Path.Combine(_dir, "out.html");
        File.WriteAllText(input, "$if(A)<p>без закрытия</p>");
        Assert.ThrowsExactly<TemplateException>(() => _renderer.RenderToFile(input, output, new { A = true }));
        Assert.IsFalse(File.Exists(output));
    }
}
