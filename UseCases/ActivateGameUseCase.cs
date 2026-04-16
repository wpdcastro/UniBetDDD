using UniBet.Entities;
using UniBet.Interfaces.IRepositories;

namespace UniBet.UseCases
{
    public class ActivateGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public ActivateGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(Guid gameId)
        {
            Game game = _gameRepository.FindById(gameId)
                ?? throw new Exception("Jogo não encontrado");

            game.Activate();

            _gameRepository.Update(game);
        }
    }
}
