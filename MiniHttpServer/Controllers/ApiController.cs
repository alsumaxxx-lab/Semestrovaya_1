using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[HttpController("api/cards")]
public class ApiController : BaseController
{
    private GameCardRepository Cards => new();

    [Get("list")]
    public async Task<IHttpResult> List()
    {
        var cards = await Cards.GetAll();
        return Json(cards.Select(ToApiCard).ToArray());
    }

    [Get("search")]
    public async Task<IHttpResult> Search(string q = "")
    {
        var cards = await Cards.Search(q, 12);
        return Json(cards.Select(ToApiCard).ToArray());
    }

    [Get("details")]
    public async Task<IHttpResult> Details(int id)
    {
        var all = await Cards.GetAll();
        int index = all.ToList().FindIndex(c => c.Id == id);
        if (index < 0) return Html("Карта не найдена");
        var card = all[index];

        string name = WebUtility.HtmlEncode(card.Name);
        string description = WebUtility.HtmlEncode(card.Description).Replace("\r\n", "\n").Replace("\n", "<br>");
        string image = "/connection/" + WebUtility.HtmlEncode(card.Image);

        string rows =
            "<tr><th>Набор</th><td>" + WebUtility.HtmlEncode(card.Set) + "</td></tr>" +
            "<tr><th>Уровень</th><td>" + WebUtility.HtmlEncode(CardRules.LevelText(card.Level)) + "</td></tr>" +
            "<tr><th>Базовая сила</th><td>" + WebUtility.HtmlEncode(card.Power) + "</td></tr>";
        if (!string.IsNullOrWhiteSpace(card.Rarity))
            rows += "<tr><th>Редкость</th><td>" + WebUtility.HtmlEncode(card.Rarity) + "</td></tr>";

        string neighbours = "";
        if (all.Count > 1)
        {
            var prev = all[(index - 1 + all.Count) % all.Count];
            var next = all[(index + 1) % all.Count];
            neighbours = "<p class=\"pn\"><a class=\"btn alt\" href=\"/connection/" + CardPath(prev.Id) + "\">← " + WebUtility.HtmlEncode(prev.Name) +
                         "</a> <a class=\"btn\" href=\"/connection/" + CardPath(next.Id) + "\">" + WebUtility.HtmlEncode(next.Name) + " →</a></p>";
        }

        return Html($"""
            <!DOCTYPE html>
            <html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{name} — Challengers! Команда мечты</title><link rel="icon" href="/connection/img/logo.png"><link rel="stylesheet" href="/connection/css/style.css"></head>
            <body data-root="/connection/" class="">
            <header class="top"><a class="brand" href="/connection/index.html"><img src="/connection/img/logo.png" alt="Challengers! Команда мечты"></a>
            <input type="checkbox" id="nt" class="nt"><label for="nt" class="burger" aria-label="Меню"><span></span></label>
            <nav class="nav"><a href="/connection/index.html">Главная</a><a href="/connection/rules.html">Правила игры</a><a href="/connection/cards.html" class=on aria-current=page>Карты</a><a href="/connection/components.html">Игровые компоненты</a></nav>
            <form class="sb" action="/connection/cards.html" method="get" role="search"><input name="q" id="gs" type="search" placeholder="Поиск карты" aria-label="Поиск карты" autocomplete="off"><div class="dd" id="dd"></div></form>
            </header>
            <main class="wrap"><nav class="crumbs" aria-label="Путь"><a href="/connection/index.html">Главная</a> › <a href="/connection/cards.html">Карты</a> › {name}</nav>
            <article class="detail"><a href="{image}" class="zl"><img src="{image}" alt="{name}"></a><div><p><span class="tag" style="background:{CardRules.SetColor(card.Set)}">{WebUtility.HtmlEncode(card.Set)}</span> <span class="tag gr">Категория: {WebUtility.HtmlEncode(card.Category)}</span></p><h1>{name}</h1><h2>Эффект</h2><p class="eff">{description}</p><h2>Характеристики</h2><table class="ft">{rows}</table>{neighbours}</div></article></main>
            <footer class="foot admin-only-footer"><div class="wrap"><a href="/connection/admin/login">Вход для администратора</a></div></footer>
            <script src="/connection/js/app.js"></script></body></html>
            """);
    }

    private static string CardPath(int id)
    {
        return $"api/cards/details?id={id}";
    }

    private static object ToApiCard(MiniHttpServer.Models.GameCard card)
    {
        return new
        {
            id = card.Id,
            name = card.Name,
            set = card.Set,
            level = card.Level,
            power = card.Power,
            rarity = card.Rarity,
            category = card.Category,
            text = card.Description,
            image = card.Image,
            url = CardPath(card.Id)
        };
    }
}
