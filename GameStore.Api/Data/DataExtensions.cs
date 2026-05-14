using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;



public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("GameStore");

        // DbContext has a scoped service lifetime because
        // 1. It ensures that a new instance of DbContext is created per request
        // 2. DB connections are a limited and expensive resource. 
        // 3. DbContext is not thread-safe. Scoped avoids concurrency issues.
        // 4. makes it easier to manage transactions and ensure data consistency. 
        // 5. reusing same DbContext across multiple requests can lead to increased memory usage. 

        builder.Services.AddSqlite<GameStoreContext>(
        connString,
        optionsAction: options => options.UseSeeding((context, _) =>
        {

            if (!context.Set<Genre>().Any())
            {
                context.Set<Genre>().AddRange(
                    new Genre { Name = "Fighting" },
                    new Genre { Name = "Action-Adventure" },
                    new Genre { Name = "Platformer" },
                    new Genre { Name = "RPG" },
                    new Genre { Name = "Strategy" }
                );
                context.SaveChanges();
            }
        }
        )

        );
    }
}