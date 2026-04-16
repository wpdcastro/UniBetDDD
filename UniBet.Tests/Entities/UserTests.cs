using UniBet.Entities.Users;
using UniBet.ValueObjects;

namespace UniBet.Tests.Entities
{
    public class UserTests
    {
        private User CriarUsuario(decimal saldo = 500m)
        {
            var user = new User
            {
                FirstName = "Teste",
                LastName = "Usuario",
                Email = new Email("teste@email.com"),
                BirthDate = new DateTime(1990, 1, 1),
            };
            // Define saldo via reflection para isolar o teste de Withdraw
            typeof(User)
                .GetProperty(nameof(User.Balance))!
                .SetValue(user, saldo);
            return user;
        }

        // UpdatePassword
        [Fact]
        public void UpdatePassword_SenhaValida_DeveAtualizar()
        {
            var user = CriarUsuario();
            var resultado = user.UpdatePassword("Nova*Senha1");
            Assert.Equal("Nova*Senha1", resultado);
        }

        [Fact]
        public void UpdatePassword_SemAsterisco_DeveLancarExcecao()
        {
            var user = CriarUsuario();
            var ex = Assert.Throws<ArgumentException>(() => user.UpdatePassword("SenhaSemAsterisco"));
            Assert.Contains("*", ex.Message);
        }

        [Fact]
        public void UpdatePassword_SemMaiuscula_DeveLancarExcecao()
        {
            var user = CriarUsuario();
            var ex = Assert.Throws<ArgumentException>(() => user.UpdatePassword("senha*minuscula"));
            Assert.Contains("maiúscula", ex.Message);
        }

        [Fact]
        public void UpdatePassword_Vazia_DeveLancarExcecao()
        {
            var user = CriarUsuario();
            Assert.Throws<ArgumentException>(() => user.UpdatePassword(""));
        }

        [Fact]
        public void Deposit_ValorPositivo_DeveAumentarSaldo()
        {
            var user = CriarUsuario(saldo: 300m);
            user.Deposit(new Amount(200m));
            Assert.Equal(500m, user.Balance);
        }

        // Withdraw
        [Fact]
        public void Withdraw_ValorMenorQueSaldo_DeveDescontarSaldo()
        {
            var user = CriarUsuario(saldo: 500m);
            user.Withdraw(new Amount(200m));
            Assert.Equal(300m, user.Balance);
        }

        [Fact]
        public void Withdraw_ValorExatoDoSaldo_DeveZerarSaldo()
        {
            var user = CriarUsuario(saldo: 500m);
            user.Withdraw(new Amount(500m));
            Assert.Equal(0m, user.Balance);
        }

        [Fact]
        public void Withdraw_ValorMaiorQueSaldo_DeveLancarExcecao()
        {
            var user = CriarUsuario(saldo: 100m);
            var ex = Assert.Throws<Exception>(() => user.Withdraw(new Amount(200m)));
            Assert.Contains("insuficiente", ex.Message);
        }

        // ChangeProfile
        [Fact]
        public void ChangeProfile_DadosValidos_DeveAtualizar()
        {
            var user = CriarUsuario();
            user.ChangeProfile("Novo", "Nome", new Email("novo@email.com"));
            Assert.Equal("Novo", user.FirstName);
            Assert.Equal("Nome", user.LastName);
            Assert.Equal("novo@email.com", user.EmailValue);
        }
    }
}
