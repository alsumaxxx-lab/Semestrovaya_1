namespace MiniHttpServer.HtmlTemplating;
public class TemplateException : Exception
{
    public int Line { get; }

    public TemplateException(string message, int line)
        : base($"Ошибка шаблона (строка {line}): {message}")
    {
        Line = line;
    }
}
