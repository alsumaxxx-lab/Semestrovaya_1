using Microsoft.EntityFrameworkCore;
using MiniHttpServer.Models;

namespace MiniHttpServer.Database;

public sealed class ChallengersDbContext(DbContextOptions<ChallengersDbContext> options)
    : DbContext(options)
{
    public DbSet<GameCard> GameCards => Set<GameCard>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var card = modelBuilder.Entity<GameCard>();
        card.ToTable("GameCards");
        card.HasKey(x => x.Id);
        card.Property(x => x.Id).ValueGeneratedOnAdd();
        card.Property(x => x.Name).HasMaxLength(100).IsRequired();
        card.Property(x => x.Set).HasMaxLength(100).IsRequired();
        card.Property(x => x.Level).HasMaxLength(30).IsRequired();
        card.Property(x => x.Power).HasMaxLength(10).IsRequired();
        card.Property(x => x.Rarity).HasMaxLength(40).IsRequired();
        card.Property(x => x.Category).HasMaxLength(100).IsRequired();
        card.Property(x => x.Description).HasMaxLength(1500).IsRequired();
        card.Property(x => x.Image).HasMaxLength(150).IsRequired();
        card.HasIndex(x => x.Name);
        card.HasIndex(x => x.Set);
        card.HasIndex(x => x.Category);
    }
}
