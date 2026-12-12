using System.Collections.Specialized;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class ParameterBinderTests
{
    public enum Mode { Fast, Slow }
    public void Target(int id, string name, bool active, int? optional, decimal price = 5m, Mode mode = Mode.Fast) { }

    private static ParameterInfo[] Parameters() =>
        typeof(ParameterBinderTests).GetMethod(nameof(Target))!.GetParameters();

    private static NameValueCollection Values(params (string Key, string Value)[] items)
    {
        var c = new NameValueCollection();
        foreach (var (key, value) in items) c.Add(key, value);
        return c;
    }

    [TestMethod]
    public void Bind_QueryValues_ConvertsToParameterTypes()
    {
        var query = Values(("id", "5"), ("name", "Alex"), ("active", "true"), ("optional", "7"), ("price", "12.5"), ("mode", "slow"));
        object?[] args = ParameterBinder.Bind(Parameters(), query, new NameValueCollection());
        Assert.AreEqual(5, args[0]);
        Assert.AreEqual("Alex", args[1]);
        Assert.AreEqual(true, args[2]);
        Assert.AreEqual(7, args[3]);
        Assert.AreEqual(12.5m, args[4]);
        Assert.AreEqual(Mode.Slow, args[5]);
    }

    [TestMethod]
    public void Bind_ValueInBodyAndQuery_BodyWins()
    {
        var query = Values(("name", "fromQuery"));
        var form = Values(("name", "fromBody"));
        object?[] args = ParameterBinder.Bind(Parameters(), query, form);
        Assert.AreEqual("fromBody", args[1]);
    }

    [TestMethod]
    public void Bind_MissingValues_UsesNullDefaultsAndDeclaredDefaults()
    {
        object?[] args = ParameterBinder.Bind(Parameters(), new NameValueCollection(), new NameValueCollection());
        Assert.AreEqual(0, args[0]);          // int -> default
        Assert.IsNull(args[1]);               // string -> null
        Assert.AreEqual(false, args[2]);      // bool -> default
        Assert.IsNull(args[3]);               // int? -> null
        Assert.AreEqual(5m, args[4]);         // значение по умолчанию из сигнатуры
    }

    [TestMethod]
    [DataRow("abc")]
    [DataRow("")]
    [DataRow("99999999999")]
    [DataRow("1.5")]
    public void Bind_InvalidInteger_ThrowsParameterBindingException(string badValue)
    {
        var query = Values(("id", badValue));
        var ex = Assert.ThrowsExactly<ParameterBindingException>(
            () => ParameterBinder.Bind(Parameters(), query, new NameValueCollection()));
        Assert.AreEqual("id", ex.ParameterName);
    }

    [TestMethod]
    public void Bind_InvalidBool_ThrowsParameterBindingException()
    {
        var query = Values(("active", "maybe"));
        Assert.ThrowsExactly<ParameterBindingException>(
            () => ParameterBinder.Bind(Parameters(), query, new NameValueCollection()));
    }

    [TestMethod]
    public void Bind_UnknownEnumValue_ThrowsParameterBindingException()
    {
        var query = Values(("mode", "turbo"));
        Assert.ThrowsExactly<ParameterBindingException>(
            () => ParameterBinder.Bind(Parameters(), query, new NameValueCollection()));
    }

    [TestMethod]
    public void ParseBody_FormEncodedBody_DecodesValues()
    {
        string body = "login=alsu&password=a%26b+c";
        NameValueCollection form = ParameterBinder.ParseBody(body);
        Assert.AreEqual("alsu", form["login"]);
        Assert.AreEqual("a&b c", form["password"]);
    }

    [TestMethod]
    public void ParseBody_EmptyBody_ReturnsEmptyCollection()
    {
        NameValueCollection form = ParameterBinder.ParseBody("");
        Assert.AreEqual(0, form.Count);
    }

    [TestMethod]
    public void ParseBody_NullBody_ReturnsEmptyCollection()
    {
        NameValueCollection form = ParameterBinder.ParseBody(null);
        Assert.AreEqual(0, form.Count);
    }
}
