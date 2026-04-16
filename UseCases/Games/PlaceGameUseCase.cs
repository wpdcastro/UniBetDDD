using UniBet.DTOs.Games.Requests;
using UniBet.Entities.Games;
using UniBet.Entities.Users;
using UniBet.Interfaces.IRepositories.Games;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.ValueObjects;

namespace UniBet.UseCases.Games
{
    public class PlaceGameUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IGameRepository _gameRepository;

        public PlaceGameUseCase(IUserRepository userRepository, IGameRepository gameRepository)
        {
            _userRepository = userRepository;
            _gameRepository = gameRepository;
        }

        public void Run(PlaceGameRequest request)
        {
            User user = _userRepository.FindById(request.UserId)
                ?? throw new Exception("Usuário inválido");

            Game game = _gameRepository.FindById(request.GameId)
                ?? throw new Exception("Jogo inválido");

            var amount = new Amount(request.Amount);
            var team = new Team(request.Team);

            user.Withdraw(amount);
            game.Place(request.UserId, amount, team);

            _userRepository.Update(user);
            _gameRepository.Update(game);
        }
    }
}
