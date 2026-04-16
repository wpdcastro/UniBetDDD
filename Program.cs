using Microsoft.EntityFrameworkCore;
using UniBet.Data;
using UniBet.Interfaces.IRepositories.Games;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.Interfaces.IServices.Users;
using UniBet.Repositories.Games;
using UniBet.Repositories.Users;
using UniBet.Services.Users;
using UniBet.UseCases.Games;
using UniBet.UseCases.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositórios
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGameRepository, GameRepository>();

// Serviços
builder.Services.AddScoped<IUserService, UserService>();

// Use Cases — Usuários
builder.Services.AddScoped<ChangeProfileUseCase>();
builder.Services.AddScoped<UpdatePasswordUseCase>();

// Use Cases — Jogos
builder.Services.AddScoped<CreateGameUseCase>();
builder.Services.AddScoped<ListGamesUseCase>();
builder.Services.AddScoped<UpdateGameUseCase>();
builder.Services.AddScoped<DeleteGameUseCase>();
builder.Services.AddScoped<ActivateGameUseCase>();
builder.Services.AddScoped<CancelGameUseCase>();
builder.Services.AddScoped<FinishGameUseCase>();
builder.Services.AddScoped<PlaceGameUseCase>();

string connectionString = builder.Configuration.GetConnectionString("Database")!;
builder.Services.AddDbContext<Context>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed de dados para desenvolvimento
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<UniBet.Data.Context>();
    UniBet.Data.Seed.Run(context);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
