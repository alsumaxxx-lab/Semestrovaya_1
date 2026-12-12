using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers;
[TestClass]
public class StaticFileLookupTests
{
    private string _base = null!;
    private string _root = null!;

    [TestInitialize]
    public void CreateFiles()
    {
        _base = Path.Combine(Path.GetTempPath(), "static-tests-" + Guid.NewGuid().ToString("N"));
        _root = Path.Combine(_base, "static");
        Directory.CreateDirectory(Path.Combine(_root, "css"));
        Directory.CreateDirectory(Path.Combine(_root, "Login Form"));
        File.WriteAllText(Path.Combine(_root, "index.html"), "index");
        File.WriteAllText(Path.Combine(_root, "css", "style.css"), "css");
        File.WriteAllText(Path.Combine(_root, "Login Form", "login.html"), "login");
        File.WriteAllText(Path.Combine(_base, "secret.txt"), "secret"); // вне каталога static
    }

    [TestCleanup]
    public void DeleteFiles()
    {
        if (Directory.Exists(_base))
            Directory.Delete(_base, recursive: true);
    }

    [TestMethod]
    public void FindFile_EmptyPath_ReturnsIndexHtml()
    {
        string? result = StaticFileHandler.FindFile(_root, "");
        Assert.AreEqual(Path.Combine(Path.GetFullPath(_root), "index.html"), result);
    }

    [TestMethod]
    public void FindFile_ExistingFile_ReturnsFullPath()
    {
        string? result = StaticFileHandler.FindFile(_root, "css/style.css");
        Assert.AreEqual(Path.Combine(Path.GetFullPath(_root), "css", "style.css"), result);
    }

    [TestMethod]
    public void FindFile_NameWithoutExtension_FindsHtmlInSubdirectory()
    {
        string? result = StaticFileHandler.FindFile(_root, "login");
        Assert.IsNotNull(result);
        Assert.IsTrue(result.EndsWith("login.html", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public void FindFile_MissingFile_ReturnsNull()
    {
        string? result = StaticFileHandler.FindFile(_root, "nothing.png");
        Assert.IsNull(result);
    }

    [TestMethod]
    public void FindFile_PathTraversal_ReturnsNull()
    {
        string? result = StaticFileHandler.FindFile(_root, "../secret.txt");
        Assert.IsNull(result);
    }
}
