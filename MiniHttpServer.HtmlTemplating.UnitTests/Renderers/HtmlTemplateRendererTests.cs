using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class HtmlTemplateRendererTests
{
    private readonly IHtmlTemplateRenderer _renderer = new HtmlTemplateRenderer();

    [TestMethod]
    public void Example_ValidCondition_Passes()
    {
        Assert.IsTrue(true);
    }

    [TestMethod]
    public void RenderFromString_ValidProperty_ReplacesPlaceholder()
    {
        string template = "<h1>${Name}</h1>";
        var model = new { Name = "Alex" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<h1>Alex</h1>", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
    {
        string template = "<h1>${Name}</h1><p>${Age}</p><p>${Email}</p>";
        var model = new { Name = "Alex", Age = 20, Email = "alex@example.com" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<h1>Alex</h1><p>20</p><p>alex@example.com</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
    {
        var model = new { Name = "Alex" };
        string result = _renderer.RenderFromString("", model);
        Assert.AreEqual(string.Empty, result);
    }

    [TestMethod]
    public void RenderFromString_TrueCondition_RendersIfBlock()
    {
        string template = "$if(IsActive)<p>активен</p>$endif";
        var model = new { IsActive = true };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<p>активен</p>", result);
    }

    [TestMethod]
    public void RenderFromString_Collection_RendersAllItems()
    {
        string template = "<ul>$foreach(var item in Items)<li>${item.Name}</li>$endfor</ul>";
        var model = new { Items = new[] { new { Name = "A" }, new { Name = "B" }, new { Name = "C" } } };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<ul><li>A</li><li>B</li><li>C</li></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_RepeatedProperty_ReplacesEveryOccurrence()
    {
        string template = "${Name} и ещё раз ${Name}";
        var model = new { Name = "Alex" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("Alex и ещё раз Alex", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ReplacesWithInnerValue()
    {
        string template = "<p>${User.Name}</p><p>${User.Email}</p>";
        var model = new { User = new { Name = "Alex", Email = "alex@example.com" } };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<p>Alex</p><p>alex@example.com</p>", result);
    }

    [TestMethod]
    public void RenderFromString_NullNestedObject_RendersEmptyString()
    {
        string template = "[${User.Name}]";
        var model = new { User = (object?)null };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("[]", result);
    }

    [TestMethod]
    public void RenderFromString_LowerCasePropertyName_ReplacesPlaceholder()
    {
        var model = new { Name = "Alex" };
        string result = _renderer.RenderFromString("${name}", model);
        Assert.AreEqual("Alex", result);
    }

    [TestMethod]
    public void RenderFromString_TextWithoutPlaceholders_ReturnsUnchanged()
    {
        string template = "<p>Просто текст</p>";
        string result = _renderer.RenderFromString(template, new { Name = "Alex" });
        Assert.AreEqual(template, result);
    }

    [TestMethod]
    public void RenderFromString_HtmlInValue_EncodesValue()
    {
        string template = "<p>${Bio}</p>";
        var model = new { Bio = "<b>Tom & Jerry</b>" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<p>&lt;b&gt;Tom &amp; Jerry&lt;/b&gt;</p>", result);
    }

    [TestMethod]
    public void RenderFromString_FalseCondition_SkipsIfBlock()
    {
        string template = "A$if(IsActive)<p>активен</p>$endif B";
        var model = new { IsActive = false };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("A B", result);
    }

    [TestMethod]
    [DataRow(true, "<b>on</b>")]
    [DataRow(false, "<b>off</b>")]
    public void RenderFromString_IfElse_RendersMatchingBranch(bool isActive, string expected)
    {
        string template = "$if(IsActive)<b>on</b>$else<b>off</b>$endif";
        var model = new { IsActive = isActive };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void RenderFromString_NegatedCondition_RendersWhenValueIsFalse()
    {
        string template = "$if(!IsActive)<p>неактивен</p>$endif";
        var model = new { IsActive = false };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<p>неактивен</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyStringCondition_IsFalse()
    {
        string template = "$if(Name)yes$else<i>no</i>$endif";
        var model = new { Name = "" };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<i>no</i>", result);
    }

    [TestMethod]
    [DataRow(true, true, "<i>AB</i>")]
    [DataRow(true, false, "<i>A</i>")]
    [DataRow(false, true, "<i>none</i>")]
    [DataRow(false, false, "<i>none</i>")]
    public void RenderFromString_NestedConditions_RendersCorrectBranch(bool a, bool b, string expected)
    {
        string template = "$if(A)$if(B)<i>AB</i>$else<i>A</i>$endif$else<i>none</i>$endif";
        var model = new { A = a, B = b };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void RenderFromString_EmptyCollection_ReturnsNoItems()
    {
        string template = "<ul>$foreach(var i in Items)<li>${i}</li>$endfor</ul>";
        var model = new { Items = new List<string>() };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<ul></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_NullCollection_ReturnsNoItems()
    {
        string template = "<ul>$foreach(var i in Items)<li>${i}</li>$endfor</ul>";
        var model = new { Items = (List<string>?)null };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<ul></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_NestedLoops_RendersInnerItemsForEachOuterItem()
    {
        string template =
            "$foreach(var g in Groups)<h2>${g.Name}</h2>$foreach(var i in g.Items)<li>${i}</li>$endfor$endfor";
        var model = new
        {
            Groups = new[]
            {
                new { Name = "G1", Items = new[] { "a", "b" } },
                new { Name = "G2", Items = new[] { "c" } }
            }
        };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<h2>G1</h2><li>a</li><li>b</li><h2>G2</h2><li>c</li>", result);
    }

    [TestMethod]
    public void RenderFromString_LoopVariableAndModelProperty_BothAreAvailableInsideLoop()
    {
        string template = "$foreach(var i in Items)${Prefix}${i};$endfor";
        var model = new { Prefix = "#", Items = new[] { "x", "y" } };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("#x;#y;", result);
    }

    [TestMethod]
    public void RenderFromString_IfInsideForeach_RendersStatusForEachUser()
    {
        string template =
            "$foreach(var u in Users)$if(u.IsActive)<li>${u.Name}+</li>$else<li>${u.Name}-</li>$endif$endfor";
        var model = new
        {
            Users = new[]
            {
                new { Name = "Alex", IsActive = true },
                new { Name = "Alsu", IsActive = false }
            }
        };
        string result = _renderer.RenderFromString(template, model);
        Assert.AreEqual("<li>Alex+</li><li>Alsu-</li>", result);
    }

    [TestMethod]
    public void RenderFromString_ForeachInsideIf_RendersLoopOnlyWhenConditionIsTrue()
    {
        string template = "$if(Show)$foreach(var i in Items)${i}$endfor$else-$endif";
        var shown = new { Show = true, Items = new[] { "1", "2" } };
        var hidden = new { Show = false, Items = new[] { "1", "2" } };
        string resultShown = _renderer.RenderFromString(template, shown);
        string resultHidden = _renderer.RenderFromString(template, hidden);
        Assert.AreEqual("12", resultShown);
        Assert.AreEqual("-", resultHidden);
    }

    [TestMethod]
    public void RenderFromString_NullModel_ThrowsArgumentNullException()
    {
        string template = "${Name}";
        Assert.ThrowsExactly<ArgumentNullException>(() => _renderer.RenderFromString(template, null!));
    }

    [TestMethod]
    public void RenderFromString_NullTemplate_ThrowsArgumentNullException()
    {
        var model = new { Name = "Alex" };
        Assert.ThrowsExactly<ArgumentNullException>(() => _renderer.RenderFromString(null!, model));
    }
}
