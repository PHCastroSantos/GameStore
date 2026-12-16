using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOs;

public record UpdateGameDto(
    [Required][StringLength(50)] string Title,
    [Range(1, 50)][StringLength(20)] int GenreId,
    [Range(1, 300)] double Price,
    DateOnly ReleaseDate
);
