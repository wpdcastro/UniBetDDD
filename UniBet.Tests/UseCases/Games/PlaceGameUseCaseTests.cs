using Moq;
using UniBet.DTOs.Games.Requests;
using UniBet.Entities.Games;
using UniBet.Entities.Users;
using UniBet.Interfaces.IRepositories.Games;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.UseCases.Games;
using UniBet.ValueObjects;

namespace UniBet.Tests.UseCases.Games
{
    public class PlaceGameUseCaseTests
    {
        private readonly Mock<IUserRepository> _userRepoMock = new();
        private readonly Mock<IGameRepository> _gameRepoMock = new();
        private readonly PlaceGameUseCase _useCase;

        public PlaceGameUseCaseTests()
        {
            _useCase = new PlaceGameUseCase(_userRepoMock.Object, _gameRepoMock.Object);
        }

        private User CriarUsuarioComSaldo(decimal saldo)
        {
            var user = new User { Email = new Email("user@test.com") };
            typeof(User).GetProperty(nameof(User.Balance))!.SetValue(user, saldo);
            return user;
        }

        private Game CriarJogoAtivo()
        {
            var game = new Game
            {
                ATeam = new Team("Flamengo"),
                BTeam = new Team("Palmeiras"),
            };
            game.Activate();
            return game;
        }

        [Fact]
        public void Run_DadosValidos_DeveDescontarSaldoERegistrarAposta()
        {
            var userId = Guid.NewGuid();
            var gameId = Guid.NewGuid();
            var user = CriarUsuarioComSaldo(500m);
            var game = CriarJogoAtivo();

            _userRepoMock.Setup(r => r.FindById(userId)).Returns(user);
            _gameRepoMock.Setup(r => r.FindById(gameId)).Returns(game);

            _useCase.Run(new PlaceGameRequest { UserId = userId, GameId = gameId, Amount = 150m, Team = "Flamengo" });

            Assert.Equal(350m, user.Balance);
            Assert.Single(game.Bets);
            _userRepoMock.Verify(r => r.Update(user), Times.Once);
            _gameRepoMock.Verify(r => r.Update(game), Times.Once);
        }

        [Fact]
        public void Run_UsuarioNaoEncontrado_DeveLancarExcecao()
        {
            _userRepoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((User?)null);

            Assert.Throws<Exception>(() =>
                _useCase.Run(new PlaceGameRequest { UserId = Guid.NewGuid(), GameId = Guid.NewGuid(), Amount = 100m, Team = "Flamengo" }));
        }

        [Fact]
        public void Run_JogoNaoEncontrado_DeveLancarExcecao()
        {
            var userId = Guid.NewGuid();
            _userRepoMock.Setup(r => r.FindById(userId)).Returns(CriarUsuarioComSaldo(500m));
            _gameRepoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((Game?)null);

            Assert.Throws<Exception>(() =>
                _useCase.Run(new PlaceGameRequest { UserId = userId, GameId = Guid.NewGuid(), Amount = 100m, Team = "Flamengo" }));
        }

        [Fact]
        public void Run_SaldoInsuficiente_DeveLancarExcecao()
        {
            var userId = Guid.NewGuid();
            var gameId = Guid.NewGuid();
            _userRepoMock.Setup(r => r.FindById(userId)).Returns(CriarUsuarioComSaldo(50m));
            _gameRepoMock.Setup(r => r.FindById(gameId)).Returns(CriarJogoAtivo());

            Assert.Throws<Exception>(() =>
                _useCase.Run(new PlaceGameRequest { UserId = userId, GameId = gameId, Amount = 200m, Team = "Flamengo" }));

            _userRepoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void Run_JogoPendente_DeveLancarExcecao()
        {
            var userId = Guid.NewGuid();
            var gameId = Guid.NewGuid();
            var gamePendente = new Game { ATeam = new Team("Flamengo"), BTeam = new Team("Palmeiras") };

            _userRepoMock.Setup(r => r.FindById(userId)).Returns(CriarUsuarioComSaldo(500m));
            _gameRepoMock.Setup(r => r.FindById(gameId)).Returns(gamePendente);

            Assert.Throws<InvalidOperationException>(() =>
                _useCase.Run(new PlaceGameRequest { UserId = userId, GameId = gameId, Amount = 100m, Team = "Flamengo" }));
        }
    }
}
