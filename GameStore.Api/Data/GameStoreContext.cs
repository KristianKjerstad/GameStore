using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;
using GenreModel = GameStore.Api.Genre.Genre;

namespace GameStore.Api.Data;


public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<GenreModel> Genres => Set<GenreModel>();


}