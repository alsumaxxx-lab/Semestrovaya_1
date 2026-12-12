using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.UnitTests.Services.Authentication;

[TestClass]
public class UserSessionServiceTests
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    private readonly ManualTimeProvider _time = new();
    private readonly UserSessionService _service;

    public UserSessionServiceTests()
    {
        _service = new UserSessionService(Lifetime, _time);
    }

    [TestMethod]
    public void CreateSession_ValidUser_ReturnsNonEmptySessionId()
    {
        string sessionId = _service.CreateSession(1);
        Assert.IsFalse(string.IsNullOrWhiteSpace(sessionId));
        Assert.AreEqual(32, sessionId.Length); // Guid в формате "N"
    }

    [TestMethod]
    public void CreateSession_ManyCalls_ReturnsUniqueIds()
    {
        var ids = Enumerable.Range(0, 1000).Select(_ => _service.CreateSession(1)).ToList();
        Assert.AreEqual(1000, ids.Distinct().Count());
    }

    [TestMethod]
    public void CreateSession_ParallelCalls_ReturnsUniqueIds()
    {
        var ids = new System.Collections.Concurrent.ConcurrentBag<string>();
        Parallel.For(0, 1000, _ => ids.Add(_service.CreateSession(1)));
        Assert.AreEqual(1000, ids.Distinct().Count());
    }

    [TestMethod]
    public void GetUserId_ActiveSession_ReturnsUserId()
    {
        string sessionId = _service.CreateSession(42);
        int? userId = _service.GetUserId(sessionId);
        Assert.AreEqual(42, userId);
    }

    [TestMethod]
    public void GetUserId_TwoUsers_SessionsAreIndependent()
    {
        string first = _service.CreateSession(1);
        string second = _service.CreateSession(2);
        Assert.AreEqual(1, _service.GetUserId(first));
        Assert.AreEqual(2, _service.GetUserId(second));
    }

    [TestMethod]
    public void GetUserId_SameUserTwoSessions_BothAreValid()
    {
        string first = _service.CreateSession(7);
        string second = _service.CreateSession(7);
        Assert.AreNotEqual(first, second);
        Assert.AreEqual(7, _service.GetUserId(first));
        Assert.AreEqual(7, _service.GetUserId(second));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void GetUserId_EmptySessionId_ReturnsNull(string sessionId)
    {
        int? userId = _service.GetUserId(sessionId);
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void GetUserId_NullSessionId_ReturnsNull()
    {
        int? userId = _service.GetUserId(null);
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void GetUserId_UnknownSessionId_ReturnsNull()
    {
        _service.CreateSession(1);
        int? userId = _service.GetUserId("not-existing-session");
        Assert.IsNull(userId);
    }

    [TestMethod]
    public void GetUserId_BeforeExpiration_ReturnsUserId()
    {
        string sessionId = _service.CreateSession(1);
        _time.Advance(Lifetime - TimeSpan.FromSeconds(1));
        Assert.AreEqual(1, _service.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_AfterExpiration_ReturnsNull()
    {
        string sessionId = _service.CreateSession(1);
        _time.Advance(Lifetime + TimeSpan.FromSeconds(1));
        Assert.IsNull(_service.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_ExactlyAtExpiration_ReturnsNull()
    {
        string sessionId = _service.CreateSession(1);
        _time.Advance(Lifetime);
        Assert.IsNull(_service.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_ExpiredSessionChecked_StaysInvalid()
    {
        string sessionId = _service.CreateSession(1);
        _time.Advance(Lifetime + TimeSpan.FromMinutes(1));
        _service.GetUserId(sessionId); // истёкший сеанс удаляется при проверке
        _time.Advance(TimeSpan.FromMinutes(-10));
        Assert.IsNull(_service.GetUserId(sessionId));
    }

    [TestMethod]
    public void RemoveSession_ActiveSession_MakesItInvalid()
    {
        string sessionId = _service.CreateSession(1);
        _service.RemoveSession(sessionId);
        Assert.IsNull(_service.GetUserId(sessionId));
    }

    [TestMethod]
    public void RemoveSession_OneOfTwoSessions_KeepsOther()
    {
        string first = _service.CreateSession(1);
        string second = _service.CreateSession(2);
        _service.RemoveSession(first);
        Assert.IsNull(_service.GetUserId(first));
        Assert.AreEqual(2, _service.GetUserId(second));
    }

    [TestMethod]
    public void RemoveSession_UnknownOrEmptyId_DoesNotThrow()
    {
        _service.RemoveSession("unknown");
        _service.RemoveSession(null);
        _service.RemoveSession("");
        _service.RemoveSession("   ");
    }

    [TestMethod]
    public void Constructor_NonPositiveLifetime_Throws()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new UserSessionService(TimeSpan.Zero, TimeProvider.System));
    }

    [TestMethod]
    public void Constructor_Default_CreatesWorkingService()
    {
        var service = new UserSessionService();
        string sessionId = service.CreateSession(5);
        Assert.AreEqual(5, service.GetUserId(sessionId));
    }
}
