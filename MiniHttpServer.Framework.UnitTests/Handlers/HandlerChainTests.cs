using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
public class HandlerChainTests
{
    private sealed class RecordingHandler : Handler
    {
        private readonly string _name;
        private readonly bool _passOn;
        private readonly List<string> _log;

        public RecordingHandler(string name, bool passOn, List<string> log) : base("/")
        {
            _name = name;
            _passOn = passOn;
            _log = log;
        }

        public override void HandleRequest(HttpListenerContext context)
        {
            _log.Add(_name);
            if (_passOn) PassToSuccessor(context);
        }

        protected override void HandleNotFound(HttpListenerContext context) => _log.Add(_name + ":404");
    }

    [TestMethod]
    public void HandleRequest_FirstHandlerPassesOn_SecondHandlerIsCalled()
    {
        var log = new List<string>();
        var first = new RecordingHandler("first", passOn: true, log);
        var second = new RecordingHandler("second", passOn: false, log);
        first.Successor = second;
        first.HandleRequest(null!);
        CollectionAssert.AreEqual(new[] { "first", "second" }, log);
    }

    [TestMethod]
    public void HandleRequest_FirstHandlerHandlesRequest_SecondHandlerIsNotCalled()
    {
        var log = new List<string>();
        var first = new RecordingHandler("first", passOn: false, log);
        var second = new RecordingHandler("second", passOn: false, log);
        first.Successor = second;
        first.HandleRequest(null!);
        CollectionAssert.AreEqual(new[] { "first" }, log);
    }

    [TestMethod]
    public void HandleRequest_NoSuccessor_CallsNotFoundHandler()
    {
        var log = new List<string>();
        var only = new RecordingHandler("only", passOn: true, log);
        only.HandleRequest(null!);
        CollectionAssert.AreEqual(new[] { "only", "only:404" }, log);
    }

    [TestMethod]
    public void HandleRequest_ThreeHandlers_RequestTravelsThroughWholeChain()
    {
        var log = new List<string>();
        var a = new RecordingHandler("a", true, log);
        var b = new RecordingHandler("b", true, log);
        var c = new RecordingHandler("c", true, log);
        a.Successor = b;
        b.Successor = c;
        a.HandleRequest(null!);
        CollectionAssert.AreEqual(new[] { "a", "b", "c", "c:404" }, log);
    }

    [TestMethod]
    [DataRow("/connection/user/profile", "/connection/", "user/profile")]
    [DataRow("/CONNECTION/user", "/connection/", "user")]
    [DataRow("/connection/Login%20Form/a.css", "/connection/", "Login Form/a.css")]
    [DataRow("/x/y", "/", "x/y")]
    [DataRow("/other/x", "/connection/", "other/x")]
    [DataRow("/connection/", "/connection/", "")]
    public void GetRelativePath_VariousPaths_RemovesPrefixAndDecodes(string absolutePath, string prefix, string expected)
    {
        string result = Handler.GetRelativePath(absolutePath, prefix);
        Assert.AreEqual(expected, result);
    }
}
