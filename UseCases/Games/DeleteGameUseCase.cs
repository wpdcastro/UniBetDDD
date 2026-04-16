using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;

namespace UniBet.UseCases.Games
{
    public class DeleteGameUseCase
    {
        private readonly IGameRepository _gameRepository;

        public DeleteGameUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Run(Guid gameId)
        {
            Game game = _gameRepository.FindById(gameId)
                ?? throw new Exception("Jogo não encontrado");

            _gameRepository.Delete(game);
        }
    }
}
