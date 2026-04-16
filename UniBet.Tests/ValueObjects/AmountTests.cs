using UniBet.ValueObjects;

namespace UniBet.Tests.ValueObjects
{
    public class AmountTests
    {
        [Fact]
        public void Amount_ComValorPositivo_DeveCriar()
        {
            var amount = new Amount(100m);
            Assert.Equal(100m, amount.Value);
        }

        [Fact]
        public void Amount_ComZero_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentException>(() => new Amount(0m));
        }

        [Fact]
        public void Amount_ComValorNegativo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentException>(() => new Amount(-50m));
        }
    }
}
