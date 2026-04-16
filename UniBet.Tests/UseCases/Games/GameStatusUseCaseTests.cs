using Moq;
using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;
using UniBet.UseCases.Games;
using UniBet.ValueObjects;

namespace UniBet.Tests.UseCases.Games
{
    public class GameStatusUseCaseTests
    {
        private readonly Mock<IGameRepository> _repoMock = new();

        private Game CriarJogo() => new Game
        {
            ATeam = new Team("Flamengo"),
            BTeam = new Team("Palmeiras"),
        };

        // ActivateGameUseCase
        [Fact]
        public void Activate_JogoExistente_DeveAtivarEPersistir()
        {
            var gameId = Guid.NewGuid();
            var game = CriarJogo();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(game);

            new ActivateGameUseCase(_repoMock.Object).Run(gameId);

            Assert.Equal(GameStatus.Active, game.Status);
            _repoMock.Verify(r => r.Update(game), Times.Once);
        }

        [Fact]
        public void Activate_JogoNaoEncontrado_DeveLancarExcecao()
        {
            _repoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((Game?)null);

            Assert.Throws<KeyNotFoundException>(() =>
                new ActivateGameUseCase(_repoMock.Object).Run(Guid.NewGuid()));
        }

        // CancelGameUseCase
        [Fact]
        public void Cancel_JogoExistente_DeveCancelarEPersistir()
        {
            var gameId = Guid.NewGuid();
            var game = CriarJogo();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(game);

            new CancelGameUseCase(_repoMock.Object).Run(gameId);

            Assert.Equal(GameStatus.Cancelled, game.Status);
            _repoMock.Verify(r => r.Update(game), Times.Once);
        }

        [Fact]
        public void Cancel_JogoFinalizado_DeveLancarExcecao()
        {
            var gameId = Guid.NewGuid();
            var game = CriarJogo();
            game.Activate();
            game.Finish();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(game);

            Assert.Throws<InvalidOperationException>(() =>
                new CancelGameUseCase(_repoMock.Object).Run(gameId));

            _repoMock.Verify(r => r.Update(It.IsAny<Game>()), Times.Never);
        }

        // FinishGameUseCase
        [Fact]
        public void Finish_JogoAtivo_DeveFinalizarEPersistir()
        {
            var gameId = Guid.NewGuid();
            var game = CriarJogo();
            game.Activate();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(game);

            new FinishGameUseCase(_repoMock.Object).Run(gameId);

            Assert.Equal(GameStatus.Finished, game.Status);
            _repoMock.Verify(r => r.Update(game), Times.Once);
        }

        [Fact]
        public void Finish_JogoPendente_DeveLancarExcecao()
        {
            var gameId = Guid.NewGuid();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(CriarJogo());

            Assert.Throws<InvalidOperationException>(() =>
                new FinishGameUseCase(_repoMock.Object).Run(gameId));
        }

        // DeleteGameUseCase
        [Fact]
        public void Delete_JogoExistente_DeveExecutarSoftDelete()
        {
            var gameId = Guid.NewGuid();
            var game = CriarJogo();
            _repoMock.Setup(r => r.FindById(gameId)).Returns(game);

            new DeleteGameUseCase(_repoMock.Object).Run(gameId);

            _repoMock.Verify(r => r.Delete(game), Times.Once);
        }

        [Fact]
        public void Delete_JogoNaoEncontrado_DeveLancarExcecao()
        {
            _repoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((Game?)null);

            Assert.Throws<Exception>(() =>
                new DeleteGameUseCase(_repoMock.Object).Run(Guid.NewGuid()));
        }
    }
}
