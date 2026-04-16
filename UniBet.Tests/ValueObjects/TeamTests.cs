using UniBet.ValueObjects;

namespace UniBet.Tests.ValueObjects
{
    public class TeamTests
    {
        [Fact]
        public void Team_ComNomeValido_DeveCriar()
        {
            var team = new Team("Flamengo");
            Assert.Equal("Flamengo", team.Value);
        }

        [Fact]
        public void Team_DeveFazerTrim()
        {
            var team = new Team("  Palmeiras  ");
            Assert.Equal("Palmeiras", team.Value);
        }

        [Fact]
        public void Team_Vazio_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentException>(() => new Team(""));
        }

        [Fact]
        public void Team_ApenasEspacos_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentException>(() => new Team("   "));
        }

        [Fact]
        public void Team_MesmoNome_DeveSerIgual()
        {
            var t1 = new Team("Flamengo");
            var t2 = new Team("Flamengo");
            Assert.Equal(t1, t2);
        }

        [Fact]
        public void Team_NomesDiferentes_NaoDeveSerIgual()
        {
            var t1 = new Team("Flamengo");
            var t2 = new Team("Palmeiras");
            Assert.NotEqual(t1, t2);
        }
    }
}
