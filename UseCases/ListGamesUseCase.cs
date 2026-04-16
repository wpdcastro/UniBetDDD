using UniBet.Entities;
using UniBet.Interfaces.IRepositories;

namespace UniBet.UseCases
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
