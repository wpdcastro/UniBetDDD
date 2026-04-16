using UniBet.DTOs.Games;
using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;
using UniBet.ValueObjects;

namespace UniBet.UseCases.Games
{
    public class CreateGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public CreateGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(CreateGameDTO dto)
        {
            var game = new Game
            {
                Name = dto.Name ?? throw new Exception("Nome é obrigatório"),
                Description = dto.Description ?? throw new Exception("Descrição é obrigatória"),
                ImageUrl = dto.ImageUrl ?? string.Empty,
                ATeam = new Team(dto.ATeam),
                BTeam = new Team(dto.BTeam),
            };

            _gameRepository.Create(game);
        }
    }
}
