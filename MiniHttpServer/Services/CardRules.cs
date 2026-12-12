using System.Text.RegularExpressions;
using MiniHttpServer.Models;

namespace MiniHttpServer.Services;

public static class CardRules
{
    public static readonly string[] Sets =
    {
        "Город", "Дом с привидениями", "Замок", "Затонувший корабль",
        "Киностудия", "Космос", "Луна-парк", "Робот"
    };

    public static readonly string[] Levels = { "S", "A", "B", "C", "R", "SOLO" };

    public static readonly string[] Categories = { "Герои", "Робот", "Соло" };

    public static readonly string[] Rarities = { "Стартовая", "Обычная", "Редкая", "Промо" };

    private static readonly Dictionary<string, string> SetColors = new()
    {
        ["Город"] = "#5CC8F2",
        ["Дом с привидениями"] = "#FFA45B",
        ["Замок"] = "#8EA2FF",
        ["Затонувший корабль"] = "#C79BFF",
        ["Киностудия"] = "#6FD88F",
        ["Космос"] = "#FF7A92",
        ["Луна-парк"] = "#FFD23F",
        ["Робот"] = "#B7C0C7"
    };

    private static readonly Dictionary<string, string> LevelTexts = new()
    {
        ["A"] = "A (базовая сила 1–3)",
        ["B"] = "B (базовая сила 3–5)",
        ["C"] = "C (базовая сила 5–10)",
        ["R"] = "R — карта робота",
        ["S"] = "S — начальная карта",
        ["SOLO"] = "SOLO — соло-режим"
    };

    private static readonly Regex NamePattern =
        new(@"^[\p{L}\p{N}][\p{L}\p{N} .,!?:()'’—-]{0,99}$");

    private static readonly Regex PowerPattern = new(@"^(10|[1-9]|\?)$");

    public static string SetColor(string? set) =>
        set != null && SetColors.TryGetValue(set, out string? color) ? color : "#9AA4B2";

    public static string LevelText(string? level) =>
        level != null && LevelTexts.TryGetValue(level, out string? text) ? text : level ?? "";

    public static string? Validate(GameCard card)
    {
        if (card.Name is null || !NamePattern.IsMatch(card.Name))
            return "Название: до 100 символов; начните с буквы или цифры, дальше можно буквы, цифры, пробел и знаки . , ! ? : ( ) ' — -";

        if (!Sets.Contains(card.Set))
            return "Набор: выберите значение из списка.";

        if (!Levels.Contains(card.Level))
            return "Уровень: выберите значение из списка.";

        if (card.Power is null || !PowerPattern.IsMatch(card.Power))
            return "Базовая сила: только цифры от 1 до 10 или знак «?».";

        if (!string.IsNullOrEmpty(card.Rarity) && !Rarities.Contains(card.Rarity))
            return "Редкость: выберите значение из списка или оставьте пустой.";

        if (!Categories.Contains(card.Category))
            return "Категория: выберите значение из списка.";

        if (string.IsNullOrWhiteSpace(card.Description) || card.Description.Length > 1500)
            return "Эффект карты: обязательное поле, до 1500 символов.";

        return null;
    }
}
