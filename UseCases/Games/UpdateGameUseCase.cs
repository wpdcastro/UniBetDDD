using UniBet.DTOs.Games;
using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;

namespace UniBet.UseCases.Games
{
    public class UpdateGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public UpdateGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(Guid gameId, UpdateGameDTO dto)
        {
            Game game = _gameRepository.FindById(gameId)
                ?? throw new Exception("Jogo não encontrado");

            game.Name = dto.Name ?? game.Name;
            game.Description = dto.Description ?? game.Description;
            game.ImageUrl = dto.ImageUrl ?? game.ImageUrl;

            _gameRepository.Update(game);
        }
    }
}
