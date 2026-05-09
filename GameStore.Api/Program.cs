using GameStore.Api.Dtos;

const string GetGameEndpointName = "GetGame";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
    new (1, "Street Fighter II", "Fighting", 19.99M, new DateOnly(1992, 7,15)),
    new (2, "The Legend of Zelda: Ocarina of Time", "Action-Adventure", 29.99M, new DateOnly(1998, 11, 21)),
    new (3, "Super Mario 64", "Platformer", 24.99M, new DateOnly(1996, 6, 23))
];



app.MapGet("/games", () => games).WithName(GetGameEndpointName);
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id) );
app.MapPost("/games", (CreateGameDto newGame) =>
{
    GameDto game = new (
        games.Count + 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );
    games.Add(game);
    return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id}, game);
} );
app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
{

    var index = games.FindIndex(game => game.Id == id);
    if (index == -1)
    {
        return Results.NotFound();
    }
    games[index] = new GameDto(
        id,
        updatedGame.Name,
        updatedGame.Genre,
        updatedGame.Price,
        updatedGame.ReleaseDate
    );
    return Results.NoContent();
}
 );

 app.MapDelete("/games/{id}", (int id) =>

 {
     games.RemoveAll(game => game.Id == id);
     return Results.NoContent();
 }
 );


app.Run();
