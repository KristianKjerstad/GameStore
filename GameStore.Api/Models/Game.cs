namespace GameStore.Api.Models;
using GameStore.Api.Genre;

public class Game
{
    public int Id { get; set;}
    public required string Name { get; set; } = string.Empty;
    public Genre? Genre { get; set; }
    public int GenreId { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
}