using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOs;

public record CreateGameDto(
    [Required][StringLength(50)] string Title,
    [Range(1, 50)] int GenreId,
    [Range(1, 100)] double Price,
    DateOnly ReleaseDate
);
