using UniBet.Entities;
using UniBet.Interfaces.IRepositories;

namespace UniBet.UseCases
{
    public class CancelGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public CancelGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(Guid gameId)
        {
            Game game = _gameRepository.FindById(gameId)
                ?? throw new Exception("Jogo não encontrado");

            game.Cancel();

            _gameRepository.Update(game);
        }
    }
}
