using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniHttpServer.Database;
using MiniHttpServer.Models;

namespace MiniHttpServer.Services;

public sealed class GameCardRepository
{
    private static readonly object InitializationLock = new();
    private static bool _initialized;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static string DatabasePath => Path.Combine(
        AppContext.BaseDirectory, "Database", "challengers.db");

    private static DbContextOptions<ChallengersDbContext> CreateOptions()
    {
        var folder = Path.GetDirectoryName(DatabasePath)!;
        Directory.CreateDirectory(folder);
        return new DbContextOptionsBuilder<ChallengersDbContext>()
            .UseSqlite($"Data Source={DatabasePath}")
            .Options;
    }

    public static void Initialize()
    {
        lock (InitializationLock)
        {
            if (_initialized) return;

            using var db = new ChallengersDbContext(CreateOptions());
            db.Database.EnsureCreated();

            if (!db.GameCards.Any())
            {
                string legacyFile = Path.Combine(AppContext.BaseDirectory, "content", "cards.json");
                if (File.Exists(legacyFile))
                {
                    var cards = JsonSerializer.Deserialize<List<GameCard>>(
                        File.ReadAllText(legacyFile), JsonOptions) ?? [];
                    if (cards.Count > 0)
                    {
                        db.GameCards.AddRange(cards);
                        db.SaveChanges();
                    }
                }
            }

            _initialized = true;
        }
    }

    private static ChallengersDbContext OpenContext()
    {
        Initialize();
        return new ChallengersDbContext(CreateOptions());
    }

    public async Task<IReadOnlyList<GameCard>> GetAll()
    {
        await using var db = OpenContext();
        return await db.GameCards.AsNoTracking()
            .OrderBy(card => card.Name).ToListAsync();
    }

    public async Task<GameCard?> GetById(int id)
    {
        await using var db = OpenContext();
        return await db.GameCards.AsNoTracking()
            .FirstOrDefaultAsync(card => card.Id == id);
    }

    public async Task<IReadOnlyList<GameCard>> Search(string query, int limit = 12)
    {
        await using var db = OpenContext();
        string value = (query ?? string.Empty).Trim();
        var cards = await db.GameCards.AsNoTracking()
            .OrderBy(card => card.Name).ToListAsync();

        if (!string.IsNullOrWhiteSpace(value))
        {
            cards = cards.Where(card =>
                card.Name.Contains(value, StringComparison.OrdinalIgnoreCase) ||
                card.Description.Contains(value, StringComparison.OrdinalIgnoreCase) ||
                card.Set.Contains(value, StringComparison.OrdinalIgnoreCase) ||
                card.Category.Contains(value, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return cards.Take(limit).ToList();
    }

    public async Task<int> Add(GameCard item)
    {
        await using var db = OpenContext();
        item.Id = 0;
        db.GameCards.Add(item);
        await db.SaveChangesAsync();
        return item.Id;
    }

    public async Task<int> Update(int id, GameCard item)
    {
        await using var db = OpenContext();
        var existing = await db.GameCards.FirstOrDefaultAsync(card => card.Id == id);
        if (existing is null) return 0;

        existing.Name = item.Name;
        existing.Set = item.Set;
        existing.Level = item.Level;
        existing.Power = item.Power;
        existing.Rarity = item.Rarity;
        existing.Category = item.Category;
        existing.Description = item.Description;
        existing.Image = item.Image;
        await db.SaveChangesAsync();
        return 1;
    }

    public async Task<int> Delete(int id)
    {
        await using var db = OpenContext();
        var existing = await db.GameCards.FirstOrDefaultAsync(card => card.Id == id);
        if (existing is null) return 0;
        db.GameCards.Remove(existing);
        return await db.SaveChangesAsync();
    }
}
