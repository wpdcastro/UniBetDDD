using UniBet.Entities.Games;
using UniBet.ValueObjects;

namespace UniBet.Tests.Entities
{
    public class GameTests
    {
        private Game CriarJogo() => new Game
        {
            Name = "Jogo Teste",
            Description = "Descrição",
            ImageUrl = "",
            ATeam = new Team("Flamengo"),
            BTeam = new Team("Palmeiras"),
        };

        // Activate
        [Fact]
        public void Activate_JogoPendente_DeveAtivar()
        {
            var game = CriarJogo();
            game.Activate();
            Assert.Equal(GameStatus.Active, game.Status);
        }

        [Fact]
        public void Activate_JogoJaAtivo_DeveLancarExcecao()
        {
            var game = CriarJogo();
            game.Activate();
            Assert.Throws<InvalidOperationException>(() => game.Activate());
        }

        [Fact]
        public void Activate_JogoCancelado_DeveLancarExcecao()
        {
            var game = CriarJogo();
            game.Cancel();
            Assert.Throws<InvalidOperationException>(() => game.Activate());
        }

        // Finish
        [Fact]
        public void Finish_JogoAtivo_DeveFinalizar()
        {
            var game = CriarJogo();
            game.Activate();
            game.Finish();
            Assert.Equal(GameStatus.Finished, game.Status);
        }

        [Fact]
        public void Finish_JogoPendente_DeveLancarExcecao()
        {
            var game = CriarJogo();
            Assert.Throws<InvalidOperationException>(() => game.Finish());
        }

        // Cancel
        [Fact]
        public void Cancel_JogoPendente_DeveCancelar()
        {
            var game = CriarJogo();
            game.Cancel();
            Assert.Equal(GameStatus.Cancelled, game.Status);
        }

        [Fact]
        public void Cancel_JogoAtivo_DeveCancelar()
        {
            var game = CriarJogo();
            game.Activate();
            game.Cancel();
            Assert.Equal(GameStatus.Cancelled, game.Status);
        }

        [Fact]
        public void Cancel_JogoFinalizado_DeveLancarExcecao()
        {
            var game = CriarJogo();
            game.Activate();
            game.Finish();
            Assert.Throws<InvalidOperationException>(() => game.Cancel());
        }

        // Place
        [Fact]
        public void Place_JogoAtivo_DeveAdicionarAposta()
        {
            var game = CriarJogo();
            game.Activate();
            var userId = Guid.NewGuid();

            game.Place(userId, new Amount(100m), new Team("Flamengo"));

            Assert.Single(game.Bets);
            Assert.Equal(userId, game.Bets.First().UserId);
            Assert.Equal(100m, game.Bets.First().AmountValue);
        }

        [Fact]
        public void Place_JogoInativo_DeveLancarExcecao()
        {
            var game = CriarJogo(); // Pending
            Assert.Throws<InvalidOperationException>(() =>
                game.Place(Guid.NewGuid(), new Amount(100m), new Team("Flamengo")));
        }

        [Fact]
        public void Place_TimeInvalido_DeveLancarExcecao()
        {
            var game = CriarJogo();
            game.Activate();
            Assert.Throws<Exception>(() =>
                game.Place(Guid.NewGuid(), new Amount(100m), new Team("Corinthians")));
        }

        [Fact]
        public void Place_MultiplaApostas_DeveManterlista()
        {
            var game = CriarJogo();
            game.Activate();

            game.Place(Guid.NewGuid(), new Amount(100m), new Team("Flamengo"));
            game.Place(Guid.NewGuid(), new Amount(200m), new Team("Palmeiras"));

            Assert.Equal(2, game.Bets.Count);
        }
    }
}
