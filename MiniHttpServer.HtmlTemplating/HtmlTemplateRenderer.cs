using System.Collections;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace MiniHttpServer.HtmlTemplating;

public class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);

        List<Node> nodes = Parse(htmlTemplate);
        var sb = new StringBuilder();
        RenderNodes(nodes, new Scope(dataModel), sb);
        return sb.ToString();
    }

    public string RenderFromFile(string filePath, object dataModel)
    {
        string template = File.ReadAllText(filePath);
        return RenderFromString(template, dataModel);
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
    {
        string result = RenderFromFile(inputFilePath, dataModel);
        File.WriteAllText(outputFilePath, result);
        return result;
    }

    private abstract class Node { public int Line; }
    private sealed class TextNode : Node { public string Text = ""; }
    private sealed class VarNode : Node { public string Path = ""; public bool Raw; }
    private sealed class IfNode : Node
    {
        public string Condition = "";
        public bool Negate;
        public List<Node> Then = new();
        public List<Node> Else = new();
    }
    private sealed class ForeachNode : Node
    {
        public string ItemName = "";
        public string CollectionPath = "";
        public List<Node> Body = new();
    }

    private static readonly Regex TokenRegex = new(
        @"\$\{(?<var>[^}]*)\}" +
        @"|\$if\s*\((?<if>[^)]*)\)" +
        @"|\$else(?![A-Za-z0-9_])" +
        @"|\$endif(?![A-Za-z0-9_])" +
        @"|\$foreach\s*\((?<fe>[^)]*)\)" +
        @"|\$endfor(?![A-Za-z0-9_])",
        RegexOptions.Compiled);

    private static readonly Regex ForeachHeader = new(
        @"^\s*var\s+(?<item>[A-Za-z_]\w*)\s+in\s+(?<coll>[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*)\s*$",
        RegexOptions.Compiled);

    private static readonly Regex PathRegex = new(
        @"^[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*$", RegexOptions.Compiled);

    private sealed class Frame
    {
        public Node Owner = null!;
        public List<Node> ParentList = null!;
        public bool InElse;
    }

    private static List<Node> Parse(string t)
    {
        var root = new List<Node>();
        var stack = new Stack<Frame>();
        List<Node> current = root;
        int pos = 0;

        foreach (Match m in TokenRegex.Matches(t))
        {
            if (m.Index > pos)
                current.Add(new TextNode { Text = t.Substring(pos, m.Index - pos), Line = LineOf(t, pos) });
            pos = m.Index + m.Length;
            int line = LineOf(t, m.Index);

            if (m.Groups["var"].Success)
            {
                string path = m.Groups["var"].Value.Trim();
                bool raw = path.StartsWith("raw:", StringComparison.Ordinal);
                if (raw) path = path.Substring(4).Trim();
                if (!PathRegex.IsMatch(path))
                    throw new TemplateException($"некорректное выражение '${{{path}}}'. Ожидается ${{Property}} или ${{Obj.Property}}", line);
                current.Add(new VarNode { Path = path, Raw = raw, Line = line });
            }
            else if (m.Groups["if"].Success)
            {
                string cond = m.Groups["if"].Value.Trim();
                bool negate = cond.StartsWith('!');
                if (negate) cond = cond.Substring(1).Trim();
                if (!PathRegex.IsMatch(cond))
                    throw new TemplateException($"некорректное условие $if({m.Groups["if"].Value})", line);

                var node = new IfNode { Condition = cond, Negate = negate, Line = line };
                current.Add(node);
                stack.Push(new Frame { Owner = node, ParentList = current });
                current = node.Then;
            }
            else if (m.Value.StartsWith("$else"))
            {
                if (stack.Count == 0 || stack.Peek().Owner is not IfNode ifNode)
                    throw new TemplateException("$else без соответствующего $if", line);
                Frame f = stack.Peek();
                if (f.InElse)
                    throw new TemplateException("повторный $else внутри одного $if", line);
                f.InElse = true;
                current = ifNode.Else;
            }
            else if (m.Value.StartsWith("$endif"))
            {
                if (stack.Count == 0)
                    throw new TemplateException("$endif без соответствующего $if", line);
                Frame f = stack.Pop();
                if (f.Owner is not IfNode)
                    throw new TemplateException(
                        $"$endif закрывает $foreach, открытый на строке {f.Owner.Line}; ожидался $endfor", line);
                current = f.ParentList;
            }
            else if (m.Groups["fe"].Success)
            {
                Match h = ForeachHeader.Match(m.Groups["fe"].Value);
                if (!h.Success)
                    throw new TemplateException(
                        $"некорректный $foreach({m.Groups["fe"].Value.Trim()}). Ожидается $foreach(var item in Collection)", line);

                var node = new ForeachNode
                {
                    ItemName = h.Groups["item"].Value,
                    CollectionPath = h.Groups["coll"].Value,
                    Line = line
                };
                current.Add(node);
                stack.Push(new Frame { Owner = node, ParentList = current });
                current = node.Body;
            }
            else
            {
                if (stack.Count == 0)
                    throw new TemplateException("$endfor без соответствующего $foreach", line);
                Frame f = stack.Pop();
                if (f.Owner is not ForeachNode)
                    throw new TemplateException(
                        $"$endfor закрывает $if, открытый на строке {f.Owner.Line}; ожидался $endif", line);
                current = f.ParentList;
            }
        }

        if (pos < t.Length)
            current.Add(new TextNode { Text = t.Substring(pos), Line = LineOf(t, pos) });

        if (stack.Count > 0)
        {
            Node open = stack.Peek().Owner;
            string name = open is IfNode ? "$if (нет $endif)" : "$foreach (нет $endfor)";
            throw new TemplateException($"не закрыта конструкция {name}", open.Line);
        }

        return root;
    }

    private static int LineOf(string text, int index)
    {
        int line = 1;
        for (int i = 0; i < index && i < text.Length; i++)
            if (text[i] == '\n') line++;
        return line;
    }

    private sealed class Scope
    {
        private readonly Dictionary<string, object?> _locals;
        public object Model { get; }

        public Scope(object model) : this(model, new Dictionary<string, object?>()) { }

        private Scope(object model, Dictionary<string, object?> locals)
        {
            Model = model;
            _locals = locals;
        }

        public Scope With(string name, object? value)
        {
            var copy = new Dictionary<string, object?>(_locals) { [name] = value };
            return new Scope(Model, copy);
        }

        public bool TryGetLocal(string name, out object? value) => _locals.TryGetValue(name, out value);
    }

    private static void RenderNodes(List<Node> nodes, Scope scope, StringBuilder sb)
    {
        foreach (Node node in nodes)
        {
            switch (node)
            {
                case TextNode text:
                    sb.Append(text.Text);
                    break;

                case VarNode v:
                    object? value = Resolve(v.Path, scope, v.Line);
                    sb.Append(v.Raw ? ToText(value) : WebUtility.HtmlEncode(ToText(value)));
                    break;

                case IfNode ifNode:
                    bool truth = IsTrue(Resolve(ifNode.Condition, scope, ifNode.Line));
                    if (ifNode.Negate) truth = !truth;
                    RenderNodes(truth ? ifNode.Then : ifNode.Else, scope, sb);
                    break;

                case ForeachNode fe:
                    object? coll = Resolve(fe.CollectionPath, scope, fe.Line);
                    if (coll == null) break;
                    if (coll is string || coll is not IEnumerable items)
                        throw new TemplateException(
                            $"'{fe.CollectionPath}' не является коллекцией (тип {coll.GetType().Name})", fe.Line);
                    foreach (object? item in items)
                        RenderNodes(fe.Body, scope.With(fe.ItemName, item), sb);
                    break;
            }
        }
    }

    private static object? Resolve(string path, Scope scope, int line)
    {
        string[] parts = path.Split('.');
        object? current;
        int start;

        if (scope.TryGetLocal(parts[0], out object? local))
        {
            current = local;
            start = 1;
        }
        else
        {
            current = scope.Model;
            start = 0;
        }

        for (int i = start; i < parts.Length; i++)
        {
            if (current == null)
                return null;

            Type type = current.GetType();
            PropertyInfo? prop = type.GetProperty(
                parts[i], BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null)
                throw new TemplateException(
                    $"свойство '{parts[i]}' не найдено в типе '{type.Name}' (выражение '{path}')", line);

            current = prop.GetValue(current);
        }

        return current;
    }

    private static bool IsTrue(object? value) => value switch
    {
        null => false,
        bool b => b,
        string s => s.Length > 0,
        IEnumerable e => e.GetEnumerator().MoveNext(),
        IConvertible c when value.GetType().IsPrimitive || value is decimal
            => Convert.ToDecimal(c, CultureInfo.InvariantCulture) != 0,
        _ => true
    };

    private static string ToText(object? value)
    {
        string s = value switch
        {
            null => "",
            IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? ""
        };
        return s;
    }
}
