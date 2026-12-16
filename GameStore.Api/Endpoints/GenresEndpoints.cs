using GameStore.DTOs;
using Microsoft.EntityFrameworkCore;
using GameStore.Data;

namespace GameStore.Endpoints;
    public static class GenresEndpoints
    {
        public static void MapGenresEndpoints (this WebApplication app)
        {
            var group = app.MapGroup("/genres");
            // GET /genres
            group.MapGet("/", async (GameStoreContext dbContext)=> 
                await dbContext.Genres
                    .Select(genre => new GenreDto(genre.Id, genre.Name))
                    .AsNoTracking()
                    .ToListAsync()
            );
        }
    }