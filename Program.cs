using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using GameStore.Api.Models;

// const string CreateGameEndpointName = "CreateGame";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.AddGameStoreDb();

var app = builder.Build();

app.MigrateDb();

app.MapGameEndpoints();
app.MapGenreEndpoints();

app.Run();
