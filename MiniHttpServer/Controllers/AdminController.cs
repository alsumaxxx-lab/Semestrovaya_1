using System.Net;
using System.Text.RegularExpressions;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.Services;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Controllers;

[HttpController("admin")]
public class AdminController : BaseController
{
    private GameCardRepository Cards => new();

    [Get("login")]
    public IHttpResult LoginPage() => Page("Admin/Login.html", new { Error = "" });

    [Post("login")]
    public IHttpResult Login(string login, string password)
    {
        string adminLogin = Environment.GetEnvironmentVariable("ADMIN_LOGIN") ?? "admin";
        string adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "admin123";
        if (login != adminLogin || password != adminPassword)
            return Page("Admin/Login.html", new { Error = "Неверный логин или пароль" });

        string session = SessionService.CreateSession(1);
        Context.Response.SetCookie(new Cookie(AuthenticationDefaults.SessionCookieName, session, "/")
        { HttpOnly = true, Secure = Context.Request.IsSecureConnection, Expires = DateTime.UtcNow.Add(UserSessionService.DefaultLifetime) });
        return Html("<meta charset='utf-8'><p>Вход выполнен.</p><script>location.href='/connection/admin/cards';</script>");
    }

    [Get("dashboard")]
    [Authorize]
    public Task<IHttpResult> Dashboard() => CardsPage();

    [Get("cards")]
    [Authorize]
    public async Task<IHttpResult> CardsPage()
    {
        return Page("Admin/Cards.html", new { Cards = await Cards.GetAll() });
    }

    [Get("card/new")]
    [Authorize]
    public IHttpResult NewCardPage()
    {
        return Page("Admin/CardForm.html", FormModel(new GameCard(), "Новая карта", "Добавить карту", 0));
    }

    [Get("card/edit")]
    [Authorize]
    public async Task<IHttpResult> EditCardPage(int id)
    {
        var item = (await Cards.GetAll()).FirstOrDefault(x => x.Id == id);
        if (item == null)
            return Html("<meta charset='utf-8'><p>Карта не найдена.</p><a href='/connection/admin/cards'>К списку карт</a>");

        return Page("Admin/CardForm.html", FormModel(item, "Редактирование карты", "Сохранить изменения", id));
    }

    [Post("logout")]
    [Authorize]
    public IHttpResult Logout()
    {
        string? id = Context.Request.Cookies[AuthenticationDefaults.SessionCookieName]?.Value;
        SessionService.RemoveSession(id);
        Context.Response.SetCookie(new Cookie(AuthenticationDefaults.SessionCookieName, "", "/") { Expires = DateTime.UtcNow.AddDays(-1), HttpOnly = true });
        return Html("<meta charset='utf-8'><script>location.href='/connection/admin/login';</script>");
    }

    [Post("card/save")]
    [Authorize]
    public async Task<IHttpResult> SaveCard(
        int id, string name, string set, string level, string power, string rarity,
        string category, string description, string image,
        string imageData = "", string imageFileName = "")
    {
        var item = new GameCard
        {
            Name = (name ?? "").Trim(),
            Set = (set ?? "").Trim(),
            Level = (level ?? "").Trim(),
            Power = (power ?? "").Trim(),
            Rarity = (rarity ?? "").Trim(),
            Category = (category ?? "").Trim(),
            Description = (description ?? "").Trim()
        };

        string? error = CardRules.Validate(item);
        if (error != null)
            return Html(WebUtility.HtmlEncode(error) + " <a href='javascript:history.back()'>Назад к форме</a>", 400);

        string imagePath = image?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(imageData))
        {
            try
            {
                string extension = Path.GetExtension(imageFileName).ToLowerInvariant();
                if (extension is not (".png" or ".jpg" or ".jpeg" or ".webp" or ".gif"))
                    return Html("Можно загружать только PNG, JPG, WEBP или GIF. <a href='/connection/admin/cards'>Назад</a>", 400);

                byte[] bytes = Convert.FromBase64String(imageData);
                if (bytes.Length == 0 || bytes.Length > 3 * 1024 * 1024)
                    return Html("Размер изображения должен быть не больше 3 МБ. <a href='/connection/admin/cards'>Назад</a>", 400);

                string uploadFolder = Path.Combine(AppContext.BaseDirectory, "static", "img", "uploads");
                Directory.CreateDirectory(uploadFolder);
                string fileName = Guid.NewGuid().ToString("N") + extension;
                await File.WriteAllBytesAsync(Path.Combine(uploadFolder, fileName), bytes);
                imagePath = "img/uploads/" + fileName;
            }
            catch
            {
                return Html("Не удалось загрузить изображение. Попробуйте другой файл. <a href='/connection/admin/cards'>Назад</a>", 400);
            }
        }

        if (string.IsNullOrWhiteSpace(imagePath) || !ValidImage(imagePath))
            return Html("Выберите изображение или укажите корректный путь. <a href='/connection/admin/cards'>Назад</a>", 400);

        item.Image = imagePath;

        if (id > 0) await Cards.Update(id, item);
        else await Cards.Add(item);

        return Html("<meta charset='utf-8'><script>location.href='/connection/admin/cards';</script>");
    }

    [Post("card/delete")] [Authorize]
    public async Task<IHttpResult> DeleteCard(int id)
    {
        await Cards.Delete(id);
        return Html("<meta charset='utf-8'><script>location.href='/connection/admin/cards';</script>");
    }
    private static object FormModel(GameCard item, string pageTitle, string buttonText, int formId) => new
    {
        Item = item,
        PageTitle = pageTitle,
        ButtonText = buttonText,
        FormId = formId,
        Sets = CardRules.Sets,
        Levels = CardRules.Levels,
        Categories = CardRules.Categories,
        Rarities = CardRules.Rarities
    };
    private static bool ValidImage(string value) => string.IsNullOrWhiteSpace(value) ||
        Regex.IsMatch(value, @"^img/(?:[A-Za-z0-9._-]{1,100}|uploads/[A-Za-z0-9._-]{1,100})$");
}
