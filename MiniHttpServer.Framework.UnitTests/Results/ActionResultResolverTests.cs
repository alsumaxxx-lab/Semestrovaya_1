using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class ActionResultResolverTests
{
    [TestMethod]
    public void Resolve_SyncResult_ReturnsSameResult()
    {
        IHttpResult expected = new HtmlResult("x");
        IHttpResult? result = ActionResultResolver.Resolve(expected);
        Assert.AreSame(expected, result);
    }

    [TestMethod]
    public void Resolve_TaskOfHttpResult_ReturnsAwaitedResult()
    {
        IHttpResult expected = new HtmlResult("x");
        Task<IHttpResult> task = Task.FromResult(expected);
        IHttpResult? result = ActionResultResolver.Resolve(task);
        Assert.AreSame(expected, result);
    }

    [TestMethod]
    public void Resolve_AsyncMethodWithDelay_WaitsForCompletion()
    {
        static async Task<IHttpResult> Action()
        {
            await Task.Delay(30);
            return new HtmlResult("late");
        }
        IHttpResult? result = ActionResultResolver.Resolve(Action());
        Assert.IsNotNull(result);
        Assert.AreEqual("late", result.Execute().BodyAsString);
    }

    [TestMethod]
    public void Resolve_TaskOfConcreteResultType_ReturnsResult()
    {
        Task<HtmlResult> task = Task.FromResult(new HtmlResult("x"));
        IHttpResult? result = ActionResultResolver.Resolve(task);
        Assert.IsInstanceOfType<HtmlResult>(result);
    }

    [TestMethod]
    public void Resolve_PlainTask_ReturnsNull()
    {
        IHttpResult? result = ActionResultResolver.Resolve(Task.CompletedTask);
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Resolve_Null_ReturnsNull()
    {
        Assert.IsNull(ActionResultResolver.Resolve(null));
    }

    [TestMethod]
    public void Resolve_NotAResult_ReturnsNull()
    {
        Assert.IsNull(ActionResultResolver.Resolve("string"));
    }

    [TestMethod]
    public void Resolve_FaultedTask_ThrowsOriginalException()
    {
        Task<IHttpResult> task = Task.FromException<IHttpResult>(new InvalidOperationException("boom"));
        var ex = Assert.ThrowsExactly<InvalidOperationException>(() => ActionResultResolver.Resolve(task));
        Assert.AreEqual("boom", ex.Message);
    }
}
