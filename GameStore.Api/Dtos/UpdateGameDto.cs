using System.ComponentModel.DataAnnotations;
namespace GameStore.Api.Dtos;


public record UpdateGameDto(
    [property: Required]
    [property: StringLength(50, MinimumLength = 1)]
    string Name,
    [property: Required]
    [property: StringLength(50, MinimumLength = 1)]
    string Genre,
    [property: Required]
    [property: Range(0, 999)]
    decimal Price,
    [property: Required]
    DateOnly ReleaseDate
);

