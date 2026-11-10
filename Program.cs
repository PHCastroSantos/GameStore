using GameStore.Data;
using GameStore.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("TESTE DO CONTEXTO:");

Console.WriteLine(typeof(GameStoreContext).AssemblyQualifiedName);

Console.WriteLine(
    typeof(DbContext).IsAssignableFrom(typeof(GameStoreContext))
);

Console.WriteLine(typeof(GameStoreContext).Assembly.Location);

builder.Services.AddValidation();

var connString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();

app.MapGamesEndpoints();

app.Run();