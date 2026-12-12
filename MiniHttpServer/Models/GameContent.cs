namespace MiniHttpServer.Models;
public class GameCard
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Set { get; set; } = "";
    public string Level { get; set; } = "";
    public string Power { get; set; } = "";
    public string Rarity { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
}
