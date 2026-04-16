using Microsoft.EntityFrameworkCore;
using UniBet.Data;
using UniBet.Interfaces.IRepositories;
using UniBet.Interfaces.IServices;
using UniBet.Repositories;
using UniBet.Services;
using UniBet.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Repositórios
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGameRepository, GameRepository>();

// Serviços
builder.Services.AddScoped<IUserService, UserService>();

// Use Cases
builder.Services.AddScoped<PlaceGameUseCase>();
builder.Services.AddScoped<CancelGameUseCase>();
builder.Services.AddScoped<ActivateGameUseCase>();
builder.Services.AddScoped<ListGamesUseCase>();
builder.Services.AddScoped<ChangeProfileUseCase>();
builder.Services.AddScoped<UpdatePasswordUseCase>();

string connectionString = builder.Configuration.GetConnectionString("Database")!;
builder.Services.AddDbContext<Context>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
