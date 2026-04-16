using UniBet.ValueObjects;

namespace UniBet.Tests.ValueObjects
{
    public class EmailTests
    {
        [Fact]
        public void Email_ComFormatoValido_DeveCriar()
        {
            var email = new Email("user@email.com");
            Assert.Equal("user@email.com", email.Value);
        }

        [Fact]
        public void Email_DeveFazerTrim()
        {
            var email = new Email("  user@email.com  ");
            Assert.Equal("user@email.com", email.Value);
        }

        [Fact]
        public void Email_SemArroba_DeveLancarExcecao()
        {
            Assert.Throws<FormatException>(() => new Email("emailsemarroba.com"));
        }

        [Fact]
        public void Email_Vazio_DeveLancarExcecao()
        {
            Assert.Throws<FormatException>(() => new Email(""));
        }

        [Fact]
        public void Email_Nulo_DeveLancarExcecao()
        {
            Assert.Throws<FormatException>(() => new Email(null!));
        }
    }
}
