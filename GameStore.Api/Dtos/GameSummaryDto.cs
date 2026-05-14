namespace GameStore.Api.Dtos;

// DTO is a contract betwwen client and server since it represents
// a shared agreement about how data will be transferred and used


public record GameSummaryDto(
    int Id, 
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);