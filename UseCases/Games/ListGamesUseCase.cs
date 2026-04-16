using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;

namespace UniBet.UseCases.Games
{
    public class ListGamesUseCase
    {
        private readonly IGameRepository _gameRepository;

        public ListGamesUseCase(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public List<Game> Run()
        {
            return _gameRepository.GetAll();
        }
    }
}
