using MiniHttpServer.HtmlTemplating;
namespace MiniHttpServer.Framework.Results;

public class PageResult : IHttpResult
{
    public static string TemplatesRoot { get; set; } =
        Path.Combine(AppContext.BaseDirectory, "Templates");

    private readonly string _templatePath;
    private readonly object _model;
    private readonly IHtmlTemplateRenderer _renderer;
    private readonly string _templatesRoot;

    public PageResult(string templatePath, object model,
        IHtmlTemplateRenderer? renderer = null, string? templatesRoot = null)
    {
        _templatePath = templatePath;
        _model = model;
        _renderer = renderer ?? new HtmlTemplateRenderer();
        _templatesRoot = templatesRoot ?? TemplatesRoot;
    }

    public HttpResponseData Execute()
    {
        string root = Path.GetFullPath(_templatesRoot);
        string full = Path.GetFullPath(Path.Combine(root, _templatePath));
        if (!full.StartsWith(root + Path.DirectorySeparatorChar))
            throw new InvalidOperationException("Недопустимый путь к шаблону");
        string html = _renderer.RenderFromFile(full, _model);
        return new HtmlResult(html).Execute();
    }
}
