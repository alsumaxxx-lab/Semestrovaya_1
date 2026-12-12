using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

public class OpenController
{
    [Get] public void Public() { }
    [Get] [Authorize] public void Private() { }
}

[Authorize]
public class SecureController
{
    [Get] public void Any() { }
}
internal sealed class FakeSessionService : IUserSessionService
{
    private readonly Dictionary<string, int> _sessions = new();
    private int _counter;

    public string CreateSession(int userId)
    {
        string id = "session-" + ++_counter;
        _sessions[id] = userId;
        return id;
    }

    public int? GetUserId(string? sessionId) =>
        sessionId != null && _sessions.TryGetValue(sessionId, out int userId) ? userId : null;

    public void RemoveSession(string? sessionId)
    {
        if (sessionId != null) _sessions.Remove(sessionId);
    }
}

[TestClass]
public class AuthorizationCheckerTests
{
    private static MethodInfo Method(Type type, string name) => type.GetMethod(name)!;

    [TestMethod]
    public void RequiresAuthorization_MethodWithoutAttribute_ReturnsFalse()
    {
        bool result = AuthorizationChecker.RequiresAuthorization(typeof(OpenController), Method(typeof(OpenController), "Public"));
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void RequiresAuthorization_MethodWithAttribute_ReturnsTrue()
    {
        bool result = AuthorizationChecker.RequiresAuthorization(typeof(OpenController), Method(typeof(OpenController), "Private"));
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void RequiresAuthorization_ClassWithAttribute_ReturnsTrueForAllMethods()
    {
        bool result = AuthorizationChecker.RequiresAuthorization(typeof(SecureController), Method(typeof(SecureController), "Any"));
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsAuthorized_NoAttributeAndNoSession_ReturnsTrue()
    {
        var sessions = new FakeSessionService();
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(OpenController), Method(typeof(OpenController), "Public"), null);
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsAuthorized_ProtectedMethodWithValidSession_ReturnsTrue()
    {
        var sessions = new FakeSessionService();
        string sessionId = sessions.CreateSession(1);
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(OpenController), Method(typeof(OpenController), "Private"), sessionId);
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsAuthorized_ProtectedMethodWithoutCookie_ReturnsFalse()
    {
        var sessions = new FakeSessionService();
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(OpenController), Method(typeof(OpenController), "Private"), null);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsAuthorized_ProtectedMethodWithUnknownSession_ReturnsFalse()
    {
        var sessions = new FakeSessionService();
        sessions.CreateSession(1);
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(OpenController), Method(typeof(OpenController), "Private"), "unknown");
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsAuthorized_ProtectedMethodAfterLogout_ReturnsFalse()
    {
        var sessions = new FakeSessionService();
        string sessionId = sessions.CreateSession(1);
        sessions.RemoveSession(sessionId);
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(OpenController), Method(typeof(OpenController), "Private"), sessionId);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsAuthorized_ProtectedClassWithoutSession_ReturnsFalse()
    {
        var sessions = new FakeSessionService();
        bool result = AuthorizationChecker.IsAuthorized(sessions, typeof(SecureController), Method(typeof(SecureController), "Any"), null);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsAuthorized_NullSessionService_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            AuthorizationChecker.IsAuthorized(null!, typeof(OpenController), Method(typeof(OpenController), "Public"), null));
    }
}
