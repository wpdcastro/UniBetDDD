using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;

namespace UniBet.UseCases.Games
{
    public class FinishGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public FinishGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(Guid gameId)
        {
            Game game = _gameRepository.FindById(gameId)
                ?? throw new KeyNotFoundException("Jogo não encontrado");

            game.Finish();

            _gameRepository.Update(game);
        }
    }
}
